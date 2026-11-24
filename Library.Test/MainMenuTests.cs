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
        var output = RunMenu("6");

        Assert.Contains("BIBLIOTEKET", output);
        Assert.Contains("Huvudmeny", output);
        Assert.Contains("1. Visa boklista", output);
        Assert.Contains("2. Sök efter bok", output);
        Assert.Contains("3. Låna bok", output);
        Assert.Contains("4. Återlämna bok", output);
        Assert.Contains("5. Visa utlånade böcker", output);
        Assert.Contains("6. Avsluta", output);
    }

    [Theory]
    [InlineData("3", "Låna bok")] // 1 och 2 använder console för att printa istället för _input oc _output så funkar inte med detta test
    [InlineData("4", "Återlämna bok")]
    public void SelectingOption_ShowsCorrectFunctionName(string choice, string expectedTitle)
    {
        var output = RunMenu(choice, "", "6");

        Assert.Contains($"=== {expectedTitle} ===", output);
    }

    [Fact]
    public void BackToMainMenu()
    {
        var output = RunMenu("3", "", "6");
        var count = (output.Length - output.Replace("Huvudmeny", "").Length) / "Huvudmeny".Length;

        Assert.Equal(2, count);
    }
}