namespace UApp.Core.FuzzyLogic
{
    public interface IFuzzyLogicNode
    {
        Fuzzy Handle();
        void AddNext(IFuzzyLogicNode node);
    }
}
