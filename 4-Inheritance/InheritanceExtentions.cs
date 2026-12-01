namespace _4_Inheritance;

public static class InheritanceExtentions
{
    public static string SomeConversion(this string text)
    {
        return text.ToUpper();
    }

    public static int IncreaseTen(this int number)
    {
        return number + 10;
    }
}