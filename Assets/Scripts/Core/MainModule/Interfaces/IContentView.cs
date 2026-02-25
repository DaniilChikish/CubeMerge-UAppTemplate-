namespace UApp.Core.Main.Interfaces
{
    /// <summary>
    /// Базовйы интерфейс для контент view (c текстом и имеджем)
    /// И дополнительно имеет модель контента для доопределения данной view
    /// </summary>
    public interface IContentView<IContentModel> : ISetText, ISetTexts, ISetSpriteImageable, IButtonable
    {

    }
}