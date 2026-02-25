using Cysharp.Threading.Tasks;
using UApp.Client.Models.Private.Schemes;
using UApp.Core.DataModels.Private;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UApp.Client.Models.Private
{
    /// <summary>
    /// Приватна модель, котра хранить в собі данні про 
    /// маніпуляції гравця із оффреами банка, акцій, TrailPass та інше
    /// </summary>
    public class PurchasePrivateModel : BaseRuntimeModel<PurchasesScheme>
    {
        public enum OfferTypes
        {
            BankOffer,
            ActionOffer,
            UnlimitedOffer
        }

        public override string DataName => "purchase";

        private ITimeManager _timeManager;

        public PurchasePrivateModel(ITimeManager timeManager)
        {
            _timeManager = timeManager;
        }

        #region offers
        /// <summary>
        /// В приватній моделі данних є вказаний Key оффера?
        /// </summary>
        public bool HasOffer(string productId)
        {
            return Data.PurchasesList.Find(x => x.Id == productId) != null;
        }

        public List<IPurchaseScheme> GetAllOffers()
        {
            return Data.PurchasesList;
        }

        /// <summary>
        /// Отримати данні оффера із приватної моделі
        /// </summary>
        public IPurchaseScheme GetPurchase(string productId)
        {
            return Data.PurchasesList.Find(x => x.Id == productId);
        }

        /// <summary>
        /// Збільшити та зберегти каунтер покупок вказаного офферу
        /// </summary>
        public void IncreaseBuyOffer(string productId)
        {
            IPurchaseScheme offerData;

            if (HasOffer(productId))
            {
                offerData = GetPurchase(productId);
            }
            else
            {
                offerData = new PurchaseScheme(productId);
                Data.PurchasesList.Add(offerData);
            }

            offerData.IncreaseBuy(_timeManager.CurrentTime, 1);
            Data.AddDirtyKey("PurchasesList");
        }

        public void SavePurchasedOffer(IPurchaseScheme scheme)
        {
            if (Data.PurchasesList.All(x => x.Id != scheme.Id))
                Data.PurchasesList.Add(scheme);

            scheme.IncreaseBuy(_timeManager.CurrentTime, 1);
            Data.AddDirtyKey("PurchasesList");
        }

        public async UniTask<bool> DeletePurchasedOffer(IPurchaseScheme scheme)
        {
            if (Data.PurchasesList.FirstOrDefault(x => x.Id == scheme.Id) == null)
                return false;

            Data.PurchasesList.Remove(scheme);

            scheme.IncreaseBuy(_timeManager.CurrentTime, 1);
            Data.AddDirtyKey("PurchasesList");

            return true;
        }

        /// <summary>
        /// Гравець робив покупки в грі?
        /// </summary>
        public bool IsPlayerDonate()
        {
            return Data.PurchasesList.Count > 0;
        }

        /// <summary>
        /// Отримати час, останньої купівлі гравця
        /// </summary>
        public long GetLastBuyTime()
        {
            if (Data.PurchasesList.Count <= 0)
                return 0;

            // Сортувати список по часу купівлі офферу
            // Тобно на початку списку буде оффер, котрий купили останнім
            Data.PurchasesList.Sort((x, y) => x.LastBuyTime.CompareTo(y.LastBuyTime));

            return Data.PurchasesList[0].LastBuyTime;
        }

        #endregion

        #region TrailPass
        /// <summary>
        /// Гравець придбав квиток для поточного TrailPass?
        /// </summary>
        [Obsolete]
        public bool IsTrailPassPurchased(int eventId)
        {
            return Data.PurchasedTrailPasses.Contains(eventId);
        }
        #endregion
    }
}