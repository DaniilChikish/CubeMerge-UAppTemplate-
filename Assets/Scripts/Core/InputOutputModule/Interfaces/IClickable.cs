namespace UApp.Core.InputOutput.Interfaces
{
	/// <summary>
	/// Интерфейс для компонентов которые хотят получать вызовы о клике из InputController
	/// </summary>
	public interface IClickable : IInputHandler
	{
		public void OnClick();
	}
}
