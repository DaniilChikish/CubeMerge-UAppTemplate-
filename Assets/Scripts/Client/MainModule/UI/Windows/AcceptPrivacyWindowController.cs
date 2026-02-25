using UApp.Client.Configs;
using UApp.Client.UI.Windows;
using UApp.Core.Locits;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Core.UI.Windows.Controllers
{
    internal class AcceptPrivacyWindowController : MessageWindowController
    {
        public static string Prefab = "AcceptPrivacyWindow";

        [SerializeField] private Button _termOfUseButton;
        [SerializeField] private Button _privacyButton;
        private GameConfig _mainConfig;

        [Inject]
        public void Inject(IMainConfig mainConfig)
        {
            _mainConfig = (GameConfig)mainConfig;
        }
        public override void Initialize()
        {
            base.Initialize();

            _termOfUseButton.onClick.RemoveAllListeners();
            _termOfUseButton.onClick.AddListener(OnTermButtonClick);

            _privacyButton.onClick.RemoveAllListeners();
            _privacyButton.onClick.AddListener(OnPrivacyButtonClick);
        }

        private void OnTermButtonClick()
        {
            Application.OpenURL(_mainConfig.TermsOfUseURL);
        }
        private void OnPrivacyButtonClick()
        {
            Application.OpenURL(_mainConfig.PrivacyPolicyURL);
        }
    }
}
