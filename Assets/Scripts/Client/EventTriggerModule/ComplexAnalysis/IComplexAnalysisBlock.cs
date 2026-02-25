namespace UApp.Client.Controllers.Triggers.CSA.Interfaces
{
    /// <summary>
    /// Интерфейс блока комплексного анализа
    /// Блок комплексного анализа реализует алгоритм анализа игровой ситуации
    /// В результате работы алгоритма может быть послано одно или несколько специальных событий для срабатывания триггера
    /// Комплексный анализ игровой ситауции используется в тех случаях когда существует совокупность множества
    /// специфических условий которую нельзя задать и проанализировать стандартным условием триггера <see cref="TriggerCondition"/>
    /// </summary>
    interface IComplexAnalysisBlock
    {
        void Initialize(ComplexAnalysisManager complexAnalysisManager, int id, ComplexAnalysisBlockScheme scheme);
        void Run();
    }
}
