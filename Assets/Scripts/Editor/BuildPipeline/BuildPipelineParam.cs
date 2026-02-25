using NaughtyAttributes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build;
using UnityEngine;

public class BuildPipelineParam : ScriptableObject
{
    [SerializeField] private ConstrainedBuildTarget _buildTarget;
    [ValidateInput("ValidateCompiler", "Invalid Compiler for selected platform")]
    [SerializeField] private ScriptingImplementation _compiler;
    [SerializeField, ShowIf("IsAndroid")] bool _buildAddBundle;

    [SerializeField] private List<string> _scenes;
    [SerializeField] private BuildOptions _buildOptions;
    [SerializeField] private List<string> _defineSymbols;
    [SerializeField] private bool _buildAddressables = true;
    [SerializeField, ReadOnly] private string _buildPath;

    [SerializeField, ReadOnly] private int _majorUpdate;
    [SerializeField] private bool _incrementMajorUpdate;
    [SerializeField, ReadOnly] private int _sprintNumder;
    [SerializeField] private bool _incrementSprintNumder;
    [SerializeField, ReadOnly] private int _hotfixNumber;
    [SerializeField] private bool _incrementHotfixNumber;
    [SerializeField, ReadOnly] private int _buildNumber;
    [SerializeField] private bool _incrementBuildNember;

    [SerializeField, ReadOnly] private int _bundleCode;
    [SerializeField] private bool _incrementBundleCode;
    [ShowNativeProperty]
    private string CurrentVersion => Application.version;
    private void OnValidate()
    {
        var list = Application.version.Split('.');
        int.TryParse(list[0], out _majorUpdate);
        int.TryParse(list[1], out _sprintNumder);
        int.TryParse(list[2], out _hotfixNumber);
        int.TryParse(list[3], out _buildNumber);

        switch (_buildTarget)
        {
            case ConstrainedBuildTarget.Android:
                {
                    _bundleCode = PlayerSettings.Android.bundleVersionCode;
                    break;
                }
            case ConstrainedBuildTarget.IOS:
                {
                    int.TryParse(PlayerSettings.iOS.buildNumber, out _bundleCode);
                    break;
                }
            case ConstrainedBuildTarget.Windows:
                {
                    _bundleCode = 0;
                    break;
                }
        }
        UpdatePath();
    }
    private bool ValidateCompiler(ScriptingImplementation value)
    {
        return value != ScriptingImplementation.WinRTDotNET;
    }
    private bool IsAndroid => _buildTarget == ConstrainedBuildTarget.Android;
    private bool IsWindows => _buildTarget == ConstrainedBuildTarget.Windows;
    private void UpdatePath()
    {
        _buildPath = IsWindows ? StandalonePath() : MobilePath();
    }

    private string MobilePath() =>
        $"Builds/{PlayerSettings.applicationIdentifier}" +
        $"_{this.name}_{(Contains(_buildOptions, BuildOptions.Development) ? "dev" : "build")}({_bundleCode})_{_compiler}" +
        $"_{DateTime.Now.Day}_{DateTime.Now.ToString("MMM", CultureInfo.InvariantCulture)}" +
        $"{(IsAndroid ? (_buildAddBundle ? ".aab" : ".apk") : "")}";
    private string StandalonePath() =>
        $"Builds/{this.name}_{(Contains(_buildOptions, BuildOptions.Development) ? "dev" : "build")}({_buildNumber})" +
        $"_{DateTime.Now.Day}_{DateTime.Now.ToString("MMM", CultureInfo.InvariantCulture)}" +
        $"/{PlayerSettings.applicationIdentifier}.exe";

    private void BuildAddressables()
    {
        AddressableAssetSettings.CleanPlayerContent(AddressableAssetSettingsDefaultObject.Settings.ActivePlayerDataBuilder);
        AddressableAssetSettings.BuildPlayerContent();
        Debug.Log("Addressables build completed!");
    }

    private void BuildPlayerWindows()
    {
        if (_defineSymbols.Count > 0)
            PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.Standalone, ConcatDefines());
        PlayerSettings.SetScriptingBackend(ConstrainedToNamed(_buildTarget), _compiler);
        // Define your build settings
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = _scenes.ToArray(); // Add scenes you want to include in the build
        buildPlayerOptions.locationPathName = _buildPath; // Define the output path for the build
        buildPlayerOptions.target = BuildTarget.StandaloneWindows; // Define the build target platform
        buildPlayerOptions.options = _buildOptions; // Define any build options you want to use
        // Run the build
        BuildPipeline.BuildPlayer(buildPlayerOptions);
        Debug.Log("Player StandaloneWindows build completed!");
    }



    private void BuildPlayerAndroid()
    {
        if (_defineSymbols.Count > 0)
            PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.Android, ConcatDefines());
        PlayerSettings.SetScriptingBackend(ConstrainedToNamed(_buildTarget), _compiler);
        EditorUserBuildSettings.buildAppBundle = _buildAddBundle;
        // Define your build settings
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = _scenes.ToArray(); // Add scenes you want to include in the build
        buildPlayerOptions.locationPathName = _buildPath; // Define the output path for the build
        buildPlayerOptions.target = BuildTarget.Android; // Define the build target platform
        buildPlayerOptions.options = _buildOptions; // Define any build options you want to use
        // Run the build
        BuildPipeline.BuildPlayer(buildPlayerOptions);
        Debug.Log("Player Android build completed!");
    }
    private string ConcatDefines()
    {
        var str = new StringBuilder(_defineSymbols[0]);
        for (int i = 0; i < _defineSymbols.Count; i++)
        {
            str.Append(";");
            str.Append(_defineSymbols[i]);
        }
        return str.ToString();
    }
    [Button]
    private void FillCurrentScenes()
    {
        _scenes = new List<string>(EditorBuildSettings.scenes.Where(x => x.enabled).Select(x => x.path));
    }
    [Button]
    private void FillCurrentDefines()
    {
        _defineSymbols = new List<string>(PlayerSettings.GetScriptingDefineSymbols(ConstrainedToNamed(_buildTarget)).Split(';'));
    }

    private NamedBuildTarget ConstrainedToNamed(ConstrainedBuildTarget buildTarget)
    {
        switch (buildTarget)
        {
            case ConstrainedBuildTarget.Android:
                return NamedBuildTarget.Android;
            case ConstrainedBuildTarget.IOS:
                return NamedBuildTarget.iOS;
            case ConstrainedBuildTarget.Windows:
            default:
                return NamedBuildTarget.Standalone;
        }
    }

    [Button]
    private void Build()
    {
        SetVersion();
        UpdatePath();

        if (_buildAddressables)
        {
            // Build Addressables
            BuildAddressables();
        }
        // Build Player
        switch (_buildTarget)
        {
            case ConstrainedBuildTarget.Android:
                {
                    BuildPlayerAndroid();
                    break;
                }
            case ConstrainedBuildTarget.IOS:
                {
                    if (Application.platform != RuntimePlatform.OSXEditor)
                        EditorUtility.DisplayDialog("Not Alloved", "IOS build available only on Mac", "Ok");
                    break;
                }
            case ConstrainedBuildTarget.Windows:
                {
                    BuildPlayerWindows();
                    break;
                }
        }
    }

    private void SetVersion()
    {
        if (_incrementBuildNember)
        {
            _buildNumber++;
        }
        if (_incrementHotfixNumber)
        {
            _hotfixNumber++;
            _buildNumber = 0;
            _incrementHotfixNumber = false;
        }
        if (_incrementSprintNumder)
        {
            _sprintNumder++;
            _hotfixNumber = 0;
            _buildNumber = 0;
            _incrementSprintNumder = false;
        }
        if (_incrementMajorUpdate)
        {
            _majorUpdate++;
            _sprintNumder = 0;
            _hotfixNumber = 0;
            _buildNumber = 0;
            _incrementMajorUpdate = false;
        }

        PlayerSettings.bundleVersion = $"{_majorUpdate}.{_sprintNumder}.{_hotfixNumber}.{_buildNumber}";
        if (_incrementBundleCode)
        {
            _bundleCode++;
            switch (_buildTarget)
            {
                case ConstrainedBuildTarget.Android:
                    {
                        PlayerSettings.Android.bundleVersionCode = _bundleCode;
                        break;
                    }
                case ConstrainedBuildTarget.IOS:
                    {
                        PlayerSettings.iOS.buildNumber = _bundleCode.ToString();
                        break;
                    }
                case ConstrainedBuildTarget.Windows:
                default:
                    break;
            }
        }
    }

    private bool Contains(BuildOptions value, BuildOptions flag) => (value & flag) == flag;
    private enum ConstrainedBuildTarget { Windows, Android, IOS }
}
