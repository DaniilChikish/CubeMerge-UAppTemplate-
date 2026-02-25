namespace UApp.Core.Main.Interfaces
{
    public interface IAuthenticationManager : IAsyncBootable
    {
        int UserID { get; }
        string UserHash { get; }
        bool IsAuthenticated { get; }
        bool IsNewUser { get; }
    }
}
