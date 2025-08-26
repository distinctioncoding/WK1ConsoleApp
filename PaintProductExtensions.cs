public static class PaintProductExtensions
{
    public static decimal ApplyVIPDiscount(this PaintProduct product, decimal VIPdiscountPercentage)
    {
        return product.ProductPrice * (1 - VIPdiscountPercentage / 100);
    }

    public static void GetTotalPrice(this List<PaintProduct> products)
    {
        decimal total = 0;
        foreach (var product in products)
        {
            total += product.ProductPrice;
        }
        Console.WriteLine($"Total Price: {total}");
    }
}