namespace UnityEngine.UI
{
    /// <summary>
    /// Елемент который будет в скролле
    /// </summary>
    public abstract class BaseLoopScrollItem : MonoBehaviour
    {
        /// <summary>
        /// Данные которые нужно отобразить на елементе
        /// </summary>
        /// <param name="data"></param>
        public virtual void ProvideData(object data)
        {
            
        }

        public virtual void ReceiveFromPool() { }

        /// <summary>
        /// Елемент вернули в пулл скролла
        /// </summary>
        public virtual void Release()
        {
            
        }

        public override string ToString()
        {
            return $"[Name: {gameObject.name}]";
        }
    }
}