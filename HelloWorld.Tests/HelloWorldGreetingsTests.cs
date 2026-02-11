using System.Diagnostics;
using System.Globalization;

namespace HelloWorld.Tests;

[TestClass]
public sealed class HelloWorldGreetingsTests
{
    [TestMethod]
    [DataRow("nl-BE")]
    [DataRow("en-US")]
    [DataRow("fr-FR")]
    public void ResourceSetPresent(string language)
    {
        // Arrange
        var culture = CultureInfo.GetCultureInfoByIetfLanguageTag(language);

        // Act
        var resourceSet = HelloWorldGreetings.ResourceManager.GetResourceSet(culture, true, false);

        // Assert
        Assert.IsNotNull(resourceSet);
    }

    [TestMethod]
    [DataRow("nl-BE")]
    [DataRow("en-US")]
    [DataRow("fr-FR")]
    public void StringPresent(string language)
    {
        // Arrange
        var culture = CultureInfo.GetCultureInfoByIetfLanguageTag(language);
        var resourceSet = HelloWorldGreetings.ResourceManager.GetResourceSet(culture, true, false);

        // Act
        var greeting = resourceSet.GetString("HelloWorld");

        // Assert
        Debug.WriteLine(greeting);
        Assert.IsNotNull(resourceSet);
        Assert.IsFalse(string.IsNullOrWhiteSpace(greeting));
    }

    [TestMethod]
    [DataRow("nl-BE")]
    [DataRow("en-US")]
    [DataRow("fr-FR")]
    public void StringHasExclamationMark(string language)
    {
        // Arrange
        var culture = CultureInfo.GetCultureInfoByIetfLanguageTag(language);
        var resourceSet = HelloWorldGreetings.ResourceManager.GetResourceSet(culture, true, false);

        // Act
        var greeting = resourceSet.GetString("HelloWorld");

        // Assert
        Debug.WriteLine(greeting);
        Assert.IsNotNull(resourceSet);
        Assert.EndsWith("!", greeting);
    }
}