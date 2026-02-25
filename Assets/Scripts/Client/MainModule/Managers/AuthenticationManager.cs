using CodeStage.AntiCheat.Storage;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI.Interfaces;
using UnityEngine;
using Utility;

namespace UApp.Client.Managers
{
    public class AuthenticationManager : BaseAsyncBootable, IAuthenticationManager
    {
        protected override List<Type> Dependencies => new List<Type>(base.Dependencies) { typeof(IWindowManager) };
       
        private bool _isNewUser = true;
        private IMainConfig _config;
        

        public bool IsAuthenticated { get; private set; }

        public bool IsNewUser => _isNewUser;

        public int UserID { get; private set; }
        public string UserHash => MathUtilities.DecimalTo32Base(UserID);

        public AuthenticationManager(IMainConfig config) : base()
        {
            _config = config;
        }
        public override async UniTask InitializeAsync()
        {
            UserID = ObscuredPrefs.GetInt("UserID", defaultValue: 0);
            if (UserID != 0)
            {
                _isNewUser = false;
            }
            else
            {
                UserID = Math.Abs(SystemInfo.deviceUniqueIdentifier.GetHashCode());
                ObscuredPrefs.SetInt("UserID", UserID);
            }
        }
    }
}