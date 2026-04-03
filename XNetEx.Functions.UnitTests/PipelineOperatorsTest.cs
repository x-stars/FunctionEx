namespace XNetEx.Functions;

[TestClass]
public sealed class PipelineOperatorsTest
{
    [TestMethod]
    public void Apply_Int32String_GetParsedResult()
    {
        Assert.AreEqual(123, "123".Apply(int.Parse));
    }

    [TestMethod]
    public void Apply_TwoInt32Value_GetEqualityResult()
    {
        Assert.AreEqual(false, (1, 2).Apply(Equals<int>));
    }
}
