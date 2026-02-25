using UApp.Core.DataModels.Public.Schemes;

namespace UApp.Core.Main.Interfaces
{
    public interface ISuperPublicScheme
    {
        T GetScheme<T>(string dataName) where T : IPublicScheme;
    }
}