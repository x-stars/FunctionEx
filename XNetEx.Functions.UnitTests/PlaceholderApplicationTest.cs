namespace XNetEx.Functions;

[TestClass]
public sealed class PlaceholderApplicationTest
{
    [TestMethod]
    public void Invoke_ApplyEqualsRight_GetEqualityResult()
    {
        var equals = Equals<int>;
        var equalToRight0 = equals.Invoke(__, 0);
        Assert.AreEqual(true, equalToRight0(0));
    }
}
