using System;

namespace UApp.Core.InputOutput
{
	[Flags]
	public enum CameraControlLayer
	{
		None = 0,
		Move = 1,
		Zoom = 2,
	}

	public static partial class FlagsHelper
	{
		public static bool Contains(this CameraControlLayer value, CameraControlLayer flag) => (value & flag) == flag;
	}
}
