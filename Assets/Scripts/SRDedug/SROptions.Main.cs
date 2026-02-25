using System.ComponentModel;
using UApp.Client.Configs;
using UApp.Core.Main;
using UApp.Core.MainModule.Invoker;
using UnityEngine;
using Zenject;

public partial class SROptions
{
    protected DiContainer DI => DebugOptionsProxy.Instance.DiContainer;

    [Category("Loger")]
    public LogLevel LogLevel
    {
        get => DebugOptionsProxy.Instance.LogLevel;
        set => DebugOptionsProxy.Instance.LogLevel = value;
    }
    [Category("Loger")]
    public void PrintBootStatus()
    {
        DI.Resolve<BootInvoker>().PrintCurrentBootStatus();
    }
    [Category("Admin")]
    public bool ShowIds
    {
        get => DebugOptionsProxy.Instance.ShowIds;
        set => DebugOptionsProxy.Instance.ShowIds = value;
    }
    [Category("Admin")]
    public bool ShowLocaleKey
    {
        get => DebugOptionsProxy.Instance.ShowLocaleKey;
        set => DebugOptionsProxy.Instance.ShowLocaleKey = value;
    }
    [Category("Admin")]
    public bool ExtendedLogHTTP
    {
        get => DebugOptionsProxy.Instance.ExtendedLogHTTP;
        set => DebugOptionsProxy.Instance.ExtendedLogHTTP = value;
    }
    [Category("Admin")]
    public bool ExtendedLogEvents
    {
        get => DebugOptionsProxy.Instance.ExtendedLogEvents;
        set => DebugOptionsProxy.Instance.ExtendedLogEvents = value;
    }
    [Category("Admin")]
    public bool ExtendedLogAnalytics
    {
        get => DebugOptionsProxy.Instance.ExtendedLogAnalytics;
        set => DebugOptionsProxy.Instance.ExtendedLogAnalytics = value;
    }
    [Category("ADS")]
    public bool BypassRewardedAD
    {
        get => DebugOptionsProxy.Instance.BypassRewardedAD;
        set => DebugOptionsProxy.Instance.bypassRewardedAD = value;
    }

    [Category("Admin Console")]
    public string ConsoleCommand { get; set; }
    
    [Category("Admin Console")]
    public void SendCommand()
    {
        Debug.Log("Console commands disabled");
    }
}