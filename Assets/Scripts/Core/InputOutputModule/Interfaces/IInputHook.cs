using static UApp.Core.InputOutput.InputControllerBase;

namespace UApp.Core.InputOutput.Interfaces
{
    /// <summary>
    /// Интерфейс хука инпута. Используется для внедрения проверок или изменения инпута
    /// </summary>
    public interface IInputHook
    {
        /// <summary>
        /// Проверка инпута в заданном состоянии. 
        /// </summary>
        /// <param name="state">Состояние инпута</param>
        /// <param name="input">Объект, с которым взаимодействует инпут.</param>
        /// <returns></returns>
        bool IsValid(BaseState state, IInputHandler input);

        /// <summary>
        /// Ключ идентификации, который нужен, что бы отличать между собою хууки.
        /// </summary>
        string HashCodeKey { get; }
    }
}