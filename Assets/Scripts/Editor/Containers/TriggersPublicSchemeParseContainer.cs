using UApp.Client.Controllers.Triggers;
using UnityEngine;

namespace UApp.Editor.Containers
{
    [CreateAssetMenu(fileName = "triggers", menuName = "ScriptableObjects/Tables/TriggersPublicSchemeContainer")]
    internal class TriggersPublicSchemeParseContainer : PublicDictionarySchemeParseContainer<TriggersPublicScheme, int, TriggerPublicScheme>
    {
    }
}
