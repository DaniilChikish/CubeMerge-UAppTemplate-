using Utility;

namespace UApp.Core.Managers.Command
{
    /// <summary>
    /// интерфейс регистратора команд, его должны реализовывать все регистраторы вне простанства имен движка (Enixan.Engine)
    /// </summary>
    public interface ICommandsRegister
    {
        ComponentRegisterEntry GetEntry(string key);
    }
}