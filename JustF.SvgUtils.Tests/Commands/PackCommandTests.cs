using JustF.SvgUtils.Commands;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Testing;

namespace JustF.SvgUtils.Tests.Commands;

[TestClass]
public class PackCommandTests
{
    private const string PackSvgOutputFile = "./TestOutput/pack.svg";
    private const string PackHtmlOutputFile = "./TestOutput/output.html";
    
    [TestInitialize]
    public void Initialize()
    {
        if(!Directory.Exists("./TestOutput")) Directory.CreateDirectory("./TestOutput");
        
        if(File.Exists(PackSvgOutputFile)) File.Delete(PackSvgOutputFile);
        if(File.Exists(PackHtmlOutputFile)) File.Delete(PackHtmlOutputFile);
    }
    
    [TestMethod]
    public void Test_RegularPacking()
    {
        var app = GetApp();

        var result = app.Run("pack", "-i", "./Resources", "-o", PackSvgOutputFile);

        Assert.AreEqual(0, result.ExitCode);
        
        AssertFilesEqual("./ExpectedOutput/test-pack-regular.svg", PackSvgOutputFile);
    }
    
    [TestMethod]
    public void Test_FillReplace()
    {
        var app = GetApp();

        var result = app.Run("pack", "--fill", "#abc", "-i", "./Resources", "-o", PackSvgOutputFile);

        Assert.AreEqual(0, result.ExitCode);
        
        AssertFilesEqual("./ExpectedOutput/test-pack-fill-replace.svg", PackSvgOutputFile);
    }
    
    [TestMethod]
    public void Test_StrokeReplace()
    {
        var app = GetApp();

        var result = app.Run("pack", "--stroke", "#abc", "-i", "./Resources", "-o", PackSvgOutputFile);

        Assert.AreEqual(0, result.ExitCode);
        
        AssertFilesEqual("./ExpectedOutput/test-pack-stroke-replace.svg", PackSvgOutputFile);
    }
    
    [TestMethod]
    public void Test_IncludedHtmlFile()
    {
        var app = GetApp();

        var result = app.Run("pack", "--stroke", "currentColor", "--fill", "rgb(from currentColor r g b / .5)", "-i", "./Resources", "-o", PackSvgOutputFile, "--html-test-output", PackHtmlOutputFile);

        Assert.AreEqual(0, result.ExitCode);
        
        AssertFilesEqual("./ExpectedOutput/test-pack-html.html", PackHtmlOutputFile);
    }

    private CommandAppTester GetApp()
    {        
        var app = new CommandAppTester();

        app.Configure(config =>
        {
            config.PropagateExceptions();

            config.AddCommand<PackCommand>("pack")
                .WithDescription("Pack assets into a file");
        });

        return app;
    }

    private void AssertFilesEqual(string expected, string compare)
    {
        if (!File.Exists(expected))
        {
            Assert.Fail($"Expected result file '{expected}' did not exist.");
        }
        
        if (!File.Exists(compare))
        {
            Assert.Fail($"Compare file '{compare}' does not exist.");
        }
        
        string expectedFileContents = File.ReadAllText(expected).ReplaceLineEndings();
        string compareFileContents = File.ReadAllText(compare).ReplaceLineEndings();
        
        Assert.AreEqual(expectedFileContents, compareFileContents, $"File '{expected}' and '{compare}' are not equal in contents.");
    }
}