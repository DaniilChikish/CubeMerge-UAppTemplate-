using System;
using System.Collections.Generic;
using UApp.Core.DataModels;
using UApp.Core.Main.Interfaces;
using Zenject;

namespace UApp.Client.DataModels.Providers
{
    public class RuntimeModelProvider : BaseRuntimeModelProvider
    {
        protected override List<Type> Dependencies => new List<Type>(base.Dependencies) { typeof(IAuthenticationManager) };
        protected IAuthenticationManager authenticationManager;

        public RuntimeModelProvider(DiContainer diContainer, IAuthenticationManager authenticationManager) : base(diContainer)
        {
            this.authenticationManager = authenticationManager;
        }

        protected override bool IsNewUser() => authenticationManager.IsNewUser;
    }
}
