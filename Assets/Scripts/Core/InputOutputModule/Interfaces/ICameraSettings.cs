using UApp.Core.Main.Interfaces;

namespace UApp.Core.InputOutput.Interfaces
{
    public interface ICameraSettings : IUnityObject
    {
        float DefaultCameraSize { get; }
        float MaxCameraSize { get; }
        float MinCameraSize { get; }
        float TimeToSetZoom { get; }
        bool IsIntertiaMoveAvailable { get; }
        float MaxMoveSpeed { get; }
        float MoveByInertiaDeceleration { get; }
        float SpeedUpTimeOnMoveToObject { get; }
        float MaxSpeedOnMoveToObject { get; }
        float BorderDistance { get; }
        float MoveSpeed { get; }
        float MinElasticCameraSize { get; }
        float MaxElasticCameraSize { get; }
        float ZoomLerpMultiplier { get; }
        float OffsetMoveCameraOutBorderLeftX { get; }
        float OffsetMoveCameraOutBorderRightX { get; }
        float OffsetMoveCameraOutBorderDownY { get; }
        float OffsetMoveCameraOutBorderUpY { get; }
        float CameraMarginLeft { get; }
        float CameraMarginRight { get; }
        float CameraMarginDown { get; }
        float CameraMarginUp { get; }

        float GetTimeToMoveToPosition(float distance);
    }
}
