namespace CaseLab.Helpers;

public static class PriceHelper
{
    public static string Euro(decimal price)
    {
        return price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " €";
    }
}
