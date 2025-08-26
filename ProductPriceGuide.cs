public class ProductPriceGuide
{
    public Dictionary<int, decimal> StockCostPriceList { get; set; }
    public int SerialNumber { get; set; }//产品编号
    public decimal Price { get; set; }//成本价

    // 返回 nullable，找不到返回 null
    public decimal? GetCostPriceNullable(int productId)
    {
        if (StockCostPriceList != null && StockCostPriceList.TryGetValue(productId, out var price))
        {
            return price;
        }
        return null;
    }

    // 返回价格，找不到返回0
    public (bool Found, decimal Price) GetCostPriceTuple(int productId)
    {
        if (StockCostPriceList != null && StockCostPriceList.TryGetValue(productId, out var price))
        {
            return (true, price);
        }
        return (false, 0m);
    }
}