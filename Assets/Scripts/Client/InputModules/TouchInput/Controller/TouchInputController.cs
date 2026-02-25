using UApp.Core.InputOutput;
using UnityEngine;

namespace UApp.Client.PlayerInput.TouchInput
{
	/// <summary>
	/// Контроллер реалицющий <see cref="InputControllerBase"/> и отвечающий за пользовательский ввод мобильных устройствах. 
	/// 
	/// Важная особенность всех состояний, предполагается что переход в состояние может осуществляться только внутри
	/// конструктора этого состояния. Если есть необходимость перейти в новое состояние, достатосно создать экземпляр этого состояния
	/// </summary>
	public partial class TouchInputController : InputControllerBase
	{
		protected override bool IsActual => !Application.isEditor;

		protected override void GoToStartState()
		{
			new WaitState(this);
		}
	}
}
