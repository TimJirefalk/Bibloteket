using Bibliotek;
using Xunit;

namespace Library.Tests;

public class MainMenuTests
{
    private static string RunMenu(params string[] inputs)
    {
        var input = new StringReader(string.Join(Environment.NewLine, inputs));
        var output = new StringWriter();
        new MainMenu(input, output).Run();
        return output.ToString();
    }

    [Fact]
    public void MainMenuDisplaysOptions()
    {
        var output = RunMenu("5");

        Assert.Contains("BIBLIOTEKET", output);
        Assert.Contains("Huvudmeny", output);
        Assert.Contains("1. Visa boklista", output);
        Assert.Contains("2. Sök efter bok", output);
        Assert.Contains("3. Låna bok", output);
        Assert.Contains("4. Återlämna bok", output);
        Assert.Contains("5. Avsluta", output);
    }

    [Theory]
    [InlineData("1", "Visa boklista")]
    [InlineData("2", "Sök efter bok")]
    [InlineData("3", "Låna bok")]
    [InlineData("4", "Återlämna bok")]
    public void SelectingOption_ShowsCorrectFunctionName(string choice, string expectedTitle)
    {
        var output = RunMenu(choice, "", "5");

        Assert.Contains($"=== {expectedTitle} ===", output);
    }

    [Fact]
    public void BackToMainMenu()
    {
        var output = RunMenu("2", "", "5");

        var count = (output.Length - output.Replace("Huvudmeny", "").Length) / "Huvudmeny".Length;
        Assert.Equal(2, count);
    }
}