namespace UApp.Client.Controllers.Triggers
{
    public enum LogicFunction
    {
        //Только сравнение
        EQUAL,
        //Накапливание и сравнение
        CUMULATIVE,
        //сравнение операцией <=
        MOREOREQUAL
    }
}
