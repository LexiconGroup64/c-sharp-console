namespace _4_Inheritance;

public static class ModernizedExtensions
{
    extension(string text)
    {
        public string FullConversion() => text.ToUpper();

        public string HumbleConversion() => text.ToLower();
    }
}