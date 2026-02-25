namespace UApp.Core.InputOutput.Interfaces
{
	/// <summary>
	/// Интерфейс для компонентов которые хотят получать вызовы о касании к экрану (OnTouchDown) из InputController
	/// И вызывают callback в OnTouch
	/// </summary>
	public interface ITouchable : IInputHandler
	{
		public void OnTouchDown();
	}
}
