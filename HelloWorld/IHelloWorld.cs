using System.Globalization;

namespace HelloWorld;

public interface IHelloWorld
{
    string GetHelloWorld();
    string GetHelloWorld(string name);
    string GetHelloWorld(CultureInfo culture);
}
