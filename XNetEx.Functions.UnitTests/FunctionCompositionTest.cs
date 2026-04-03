namespace XNetEx.Functions;

[TestClass]
public sealed class FunctionCompositionTest
{
    [TestMethod]
    public void Compose_NotAndEquals_GetEqualityResult()
    {
        var not = Not;
        var equals = Equals<int>;
        var notEquals = not.Compose(equals);
        Assert.AreEqual(true, notEquals(1, 2));
    }

    [TestMethod]
    public void Then_Int32ParseAndToString_GetOriginalInput()
    {
        var parse = (Func<string, int>)int.Parse;
        var parseThenToString = parse.Then(ToString<int>);
        Assert.AreEqual("123", parseThenToString("123"));
    }
}
