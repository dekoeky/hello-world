using System.Globalization;
using System.Resources;

namespace HelloWorld;

public class LocalizedHelloWorld : IHelloWorld
{
    private const string Name = "HelloWorld";
    private readonly ResourceManager rm = HelloWorld.HelloWorldGreetings.ResourceManager;
    public string GetHelloWorld() => rm.GetString(Name);

    public string GetHelloWorld(string name) => rm.GetString(Name, CultureInfo.GetCultureInfoByIetfLanguageTag(name));

    public string GetHelloWorld(CultureInfo culture) => rm.GetString(Name, culture);
}
