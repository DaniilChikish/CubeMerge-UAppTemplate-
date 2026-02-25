using UApp.Core.Main.Interfaces;

namespace UApp.Client.DataModels.Private
{
    public interface IPlayerModel : IRuntimeModel
    {
        public IAccountModelScheme Account { get; }
        public IPlayerProgressModelScheme Progress { get; }
        public IPlayerCustomisationModelScheme Customisation { get; }
        string CurrentLanguage {  get; }
        float SoundLevel { get; set; }
        float MusicLevel { get; set; }
     
    }

    public interface IAccountModelScheme
    {
        string PlayerName { get; set; }
        string AppVersion { get; set; }
        long LastVisit { get; set; }
        bool PersonalizedAds { get; set; }
    }
    public interface IPlayerProgressModelScheme
    {
        int Level { get; set; }
        int TutorialStep { get; set; }
        bool TutorialIsActive { get; set; }
        int Rating { get; set; }
        void SetFlag(string flag, bool value);
        bool GetFlag(string flag);
        void SetOrUpdateGlobalVariable(string name, string value);
        string GetGlobalVariable(string name);
        void SetPowerLevel(int power);
    }
    public interface IPlayerCustomisationModelScheme
    {
        string Avatar { get; }
        bool AvatarShow { get; }
    }
}
