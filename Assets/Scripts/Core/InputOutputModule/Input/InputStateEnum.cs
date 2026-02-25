using System;

namespace UApp.Core.InputOutput
{
	/// <summary>
	/// Перечисление состояний контроллера пользовательского ввода (MouseInputController и TouchInputController)
	/// </summary>
	public enum InputState
	{
		Wait,
		TouchDown,
		TouchHold,
		TouchFinish,
		DragStart,
		Drag,
		DragFinish,
		Zoom,
		UiTouch
	}

	/// <summary>
	/// Флаги режимов работы контроллера пользовательского ввода
	/// Что такое флаг: <see ref="https://docs.microsoft.com/en-us/dotnet/api/system.flagsattribute"/>
	/// </summary>
	[Flags]
	public enum InputGameState
	{
		None = 0,
		MapOverview = 1,
		Battle = 2
	}
}
