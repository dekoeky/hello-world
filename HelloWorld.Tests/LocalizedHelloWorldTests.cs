using System.Diagnostics;
using System.Globalization;

namespace HelloWorld.Tests;

[TestClass]
public sealed class LocalizedHelloWorldTests
{
    [TestMethod]
    public void Constructor()
    {
        // Act
        var hw = new LocalizedHelloWorld();

        // Assert
        Assert.IsNotNull(hw);
    }

    [TestMethod]
    public void GetHelloWorld_Parameterless()
    {
        // Arrange
        var hw = new LocalizedHelloWorld();

        // Act
        var greeting = hw.GetHelloWorld();

        // Assert
        Debug.WriteLine(greeting);
        Assert.IsFalse(string.IsNullOrWhiteSpace(greeting));
    }

    [TestMethod]
    [DataRow("nl-BE")]
    [DataRow("en-US")]
    [DataRow("fr-FR")]
    public void GetHelloWorld_IetfLanguage(string language)
    {
        // Arrange
        var hw = new LocalizedHelloWorld();

        // Act
        var greeting = hw.GetHelloWorld(language);

        // Assert
        Debug.WriteLine(greeting);
        Assert.IsFalse(string.IsNullOrWhiteSpace(greeting));
    }

    [TestMethod]
    [DataRow("nl-BE")]
    [DataRow("en-US")]
    public void GetHelloWorld_CultureInfo(string language)
    {
        // Arrange
        var hw = new LocalizedHelloWorld();
        var culture = CultureInfo.GetCultureInfoByIetfLanguageTag(language);

        // Act
        var greeting = hw.GetHelloWorld(culture);

        // Assert
        Debug.WriteLine(greeting);
        Assert.IsFalse(string.IsNullOrWhiteSpace(greeting));
    }
}
