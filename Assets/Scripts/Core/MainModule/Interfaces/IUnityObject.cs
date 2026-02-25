namespace UApp.Core.Main.Interfaces
{
    public interface IUnityObject
    { 
        string name { get; }
        int GetInstanceID();
        int GetHashCode();
    }
}
