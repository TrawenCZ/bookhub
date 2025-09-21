namespace BusinessLayer.Utils;

internal static class GiftCardCodeGenerator
{
    public static string GenerateCode()
    {
        return Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();
    }
}
