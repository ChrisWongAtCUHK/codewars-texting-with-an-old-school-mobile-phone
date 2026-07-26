namespace Solution.Tests;

public class SolutionTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void FixedTest()
    {
        Assert.That(Kata.SendMessage("hey"), Is.EqualTo("4433999"));
        Assert.That(Kata.SendMessage("one two three"), Is.EqualTo("666 6633089666084477733 33"));
        Assert.That(Kata.SendMessage("Hello World!"), Is.EqualTo("#44#33555 5556660#9#66677755531111"));
        Assert.That(Kata.SendMessage("Def Con 1!"), Is.EqualTo("#3#33 3330#222#666 6601-1111"));
        Assert.That(Kata.SendMessage("A-z"), Is.EqualTo("#2**#9999"));
        Assert.That(Kata.SendMessage("1984"), Is.EqualTo("1-9-8-4-"));
        Assert.That(Kata.SendMessage("Big thanks for checking out my kata"), Is.EqualTo("#22#444 4084426655777703336667770222443322255444664066688 806999055282"));
        Assert.That(Kata.SendMessage("a2D3"), Is.EqualTo("2 2-#3 3-"));
        Assert.That(Kata.SendMessage(".,?! '-+=*#"), Is.EqualTo("1 11 111 11110* ** *** **** *-#-"));
    }
}
