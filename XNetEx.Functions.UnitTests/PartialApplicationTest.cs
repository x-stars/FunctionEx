namespace XNetEx.Functions;

[TestClass]
public sealed class PartialApplicationTest
{
    [TestMethod]
    public void Invoke_ApplyEqualsLeft_GetEqualityResult()
    {
        var equals = Equals<int>;
        var equalToLeft0 = equals.Invoke(0);
        Assert.AreEqual(true, equalToLeft0(0));
    }
}
