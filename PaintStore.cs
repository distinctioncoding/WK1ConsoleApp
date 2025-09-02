public class PaintStore
{
    private static PaintStore _instance;
    public List<PaintProductStock> PaintProductStocks { get; set; }

    public static PaintStore GetInstance()
    {
        if (_instance == null)
        {
             _instance = new PaintStore();
        }       

        return _instance;
    }

    private PaintStore() //不能被外部实例化
    {
        PaintProductStocks = new List<PaintProductStock>();
    }

    public bool CheckIsInStock(string productName)
    {
        PaintProductStock paintProductStock = PaintProductStocks.FirstOrDefault(p => p.PaintProduct.ProductName == productName);

        // if (paintProductStock == null)
        // {
        //     throw new Exception($"Product: {productName} not found");
        // }

        return paintProductStock?.Stock > 0;
    }

    public int FindStockByProductName(string productName)
    {
        PaintProductStock paintStock = PaintProductStocks.FirstOrDefault(p => p.PaintProduct.ProductName == productName);
        // if (paintProductStock == null)
        // {
        //     throw new Exception($"Product: {productName} not found");
        // }

        // List<PaintProductStock> paintStock = PaintProductStocks.Where(p => p.PaintProduct.ProductName == productName).ToList();
        //Where 是一个中间操作， 并不会反回真正数据

        // var transformedPaintStock = PaintProductStocks.Select(p => p.PaintProductId);

        return paintStock?.Stock ?? 0;
    }
}