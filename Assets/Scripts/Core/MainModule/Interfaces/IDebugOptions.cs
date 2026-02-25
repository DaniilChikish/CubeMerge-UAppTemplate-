namespace UApp.Core.Main.Interfaces
{
    /// <summary>
    /// Wrapper for any debug instruments
    /// </summary>
    public interface IDebugOptions
    {
        bool ExtendedLogHTTP { get; }
        bool ShowLocaleKey { get; }
        bool ShowIds { get; }
        bool ExtendedLogEvents { get; }
        bool ExtendedLogAnalytics { get; }
        bool BypassRewardedAD { get; }
        bool OverrideServerTime { get; }
        int OverridedLocalTimezone { get; }
        double OverridedServerTime { get; }
        bool PullDataOnInit { get; }
        bool PullDataOnSignal { get; }
        bool PreventPushData { get; }
        bool OverrideUser {  get; }
        int OverridedUserId { get; }
        string OverridedUserPassword { get; }
    }
}
