using UApp.Core.InputOutput.Interfaces;
using static UApp.Core.InputOutput.InputControllerBase;

namespace UApp.Core.InputOutput.Hooks
{
    /// <summary>
    /// Хук для блокировки клика по карте или юнитам, которые находятся на глобальной карте. 
    ///
    /// Как пользоватся:
    /// 
    /// Что бы заблокировать клики по карте и юнитам, то создайте сигнал:
    /// signalBus.Fire(new AddInputHookSignal
    /// {
    ///     Hook = new BlockTouchHook()            
    /// });
    ///
    /// Что бы разблокировать клик по карте и остальным юнитам, то создайте сигнал:
    /// signalBus.Fire(new RemoveInputHookSignal
    /// {
    ///     Hook = new BlockTouchHook()            
    /// });
    ///
    /// </summary>
    public class BlockTouchHook : IInputHook
    {
        public string HashCodeKey { get; }
        
        public BlockTouchHook()
        {
            HashCodeKey = "BlockTouchHook";
        }
        
        /// <summary>
        /// Проверка инпута в заданном состоянии.
        /// Не важно какой состояние, текущий фильтр запрещат кликать по всему
        /// </summary>
        public bool IsValid(BaseState state, IInputHandler input)
        {
            return false;
        }
    }
}