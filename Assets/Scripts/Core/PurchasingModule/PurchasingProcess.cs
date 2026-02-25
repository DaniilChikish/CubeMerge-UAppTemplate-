using CodeStage.AntiCheat.Storage;
using System;
using UnityEngine.Purchasing;

namespace UApp.Core.Purchasing
{
    /// <summary>
    /// ����� ��� �������� ����������� �������� ������� �� ������ ����������.
    /// �������������� ��������� ���� ��������� � ������ ��� �������� ������� � ��������� ��� ��������.
    /// </summary>
    public class PurchasingProcess
    {
        public string ProductID { get; private set; }
        public string IapToken { get; private set; }
        private PurchasingStatus _status;
        public PurchasingStatus Status
        {
            get { return _status; }
            set
            {
                _status = value;
                SaveProcess();
            }
        }
        [NonSerialized]
        public Product Product;
        public bool Loaded { get; private set; }

        /// <summary>
        /// чистая цена продукта в долларах, требуется для сегментации пользователей по платежам
        /// </summary>
        public readonly float RawPrice;
        
        public PurchasingProcess()
        {
            if (ObscuredPrefs.HasKey(PrefsKeys.PurchasingProcessStatus.ToString()))
            {
                ProductID = ObscuredPrefs.GetString(PrefsKeys.PurchasingProcessProductID.ToString(), string.Empty);
                IapToken = ObscuredPrefs.GetString(PrefsKeys.PurchasingProcessIapToken.ToString(), string.Empty);
                _status = (PurchasingStatus) ObscuredPrefs.GetInt(PrefsKeys.PurchasingProcessStatus.ToString(), 0);
                Loaded = true;
            }
        }

        public PurchasingProcess(string productId, string iapToken)
        {
            ProductID = productId;
            IapToken = iapToken;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="productId">айди продукта</param>
        /// <param name="iapToken">токен продукта</param>
        /// <param name="rawPrice"> чистая цена продукта в долларах, требуется для сегментации пользователей по платежам</param>
        public PurchasingProcess(string productId, string iapToken, float rawPrice)
        {
            ProductID = productId;
            IapToken = iapToken;
            RawPrice = rawPrice;
        }

        private void SaveProcess()
        {
            ObscuredPrefs.SetString(PrefsKeys.PurchasingProcessProductID.ToString(), ProductID);
            ObscuredPrefs.SetString(PrefsKeys.PurchasingProcessIapToken.ToString(), IapToken);
            ObscuredPrefs.SetInt(PrefsKeys.PurchasingProcessStatus.ToString(), (int)Status);
            ObscuredPrefs.Save();
        }

        private enum PrefsKeys
        {
            PurchasingProcessProductID,
            PurchasingProcessIapToken,
            PurchasingProcessStatus
        }
    }

}
