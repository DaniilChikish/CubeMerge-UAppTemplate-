using NaughtyAttributes;
using UnityEngine;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// базовый класс, для компонентов переводящих включающих чб режим для себя
    /// и всех вложенных компонентов TextField, BindLocale, Image
    /// </summary>
    [ExecuteAlways]
    public abstract class BaseGrayscaleComponent : MonoBehaviour
    {
        public abstract void ApplyGrayscale();
        public abstract void CancelGrayscale();

#if UNITY_EDITOR
        [Button]
        private void TestApplyGrayscale()
        {
            ApplyGrayscale();
        }

        [Button]
        private void TestCancelGrayscale()
        {
            CancelGrayscale();
        }
#endif

    }
}