using UApp.Client.DataModels.Public.Scheme;
using UnityEngine;

namespace UApp.Editor.Containers
{
    [CreateAssetMenu(fileName = "currencys", menuName = "ScriptableObjects/Tables/CurrencysPublicSchemeContainer")]
    internal class CurrencysPublicSchemeContainer : PublicDictionarySchemeParseContainer<CurrencysPublicScheme, string, CurrencyPublicItem>
    {
    }
}
