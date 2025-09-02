public class PaintProductStock
{
    public int Id { get; set; }
    public int PaintProductId { get; set; }//must have
    public int Stock { get; set; }
    public string Branch { get; set; }
    public PaintProduct PaintProduct { get; set; }

    public PaintProductStock(int paintProductId, string branch)
    {
        Stock = 0;
        PaintProductId = paintProductId;
        Branch = branch;
    }

    public PaintProductStock(int paintProductId, string branch, int stock)
    {
        Stock = stock;
        PaintProductId = paintProductId;
        Branch = branch;
    }


}