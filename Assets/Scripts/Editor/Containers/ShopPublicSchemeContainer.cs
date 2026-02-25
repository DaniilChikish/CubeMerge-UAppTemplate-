using UApp.Client.DataModels.Public.Schemes;
using UnityEngine;

namespace UApp.Editor.Containers
{
    [CreateAssetMenu(fileName = "shop", menuName = "ScriptableObjects/Tables/ShopSchemeContainer")]
    internal class ShopPublicSchemeContainer : PublicListSchemeParseContainer<ShopPublicScheme, ShopOffer>
    {
       
    }
}
