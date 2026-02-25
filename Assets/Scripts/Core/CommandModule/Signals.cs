namespace UApp.Core.Managers.Command
{
    /// <summary>
    /// Зарегистрировать комманду на выполнение в <see cref="CommandManager"/>
    /// </summary>
    public class RegisterCommandSignal
    {
        public int Weight;
        public ICommand Command;

        public RegisterCommandSignal(ICommand command, int weight = 0)
        {
            Command = command;
            Weight = weight;
        }
    }
}
