namespace UApp.Core.InputOutput.Interfaces
{
    public interface IDragable : IInputHandler
    {
        void OnStartDrag();

        void OnDrag();

        void OnFinishDrag();
    }
}
