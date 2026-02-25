using UApp.Core.InputOutput;
using UnityEngine;

namespace UApp.Client.PlayerInput.MouseInput
{
	/// <summary>
	/// Контроллер реалицющий <see cref="InputControllerBase"/> и отвечающий за пользовательский ввод в редакторе Unity. 
	/// 
	/// Важная особенность всех состояний, предполагается что переход в состояние может осуществляться только внутри
	/// конструктора этого состояния. Если есть необходимость перейти в новое состояние, достаточно создать экземпляр этого состояния
	/// </summary>
	public partial class MouseInputController : InputControllerBase
	{
		protected bool IsZoomKeyDown => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

		protected override bool IsActual => Application.isEditor;

		protected override void GoToStartState()
		{
			new WaitState(this);
		}
	}
}