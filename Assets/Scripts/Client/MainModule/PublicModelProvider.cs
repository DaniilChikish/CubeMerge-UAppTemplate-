using UApp.Core.Providers;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using Zenject;

namespace UApp.Client.DataModels.Providers
{
    public class PublicModelProvider : BasePublicModelProvider
    {
        protected override List<Type> Dependencies => new List<Type>(base.Dependencies) { typeof(IAuthenticationManager)};
        public PublicModelProvider(DiContainer diContainer, IMainConfig mainConfig, IAssetService assetService) : base(diContainer, mainConfig, assetService)
        {
        }
    }
}
