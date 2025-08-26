using System.Collections.Generic;
using System.Diagnostics;
using System.Timers;

public class Order
{
    public List<PaintProduct> paintProducts { get; set; }
    public User<int> user { get; set; }

    public Order()
    {
        user = new User<int>();
        paintProducts = new List<PaintProduct> { };//避免null exception
    }

    public void AddProduct(PaintProduct product)
    {
        paintProducts.Add(product);
    }

    public void AddProducts(IEnumerable<PaintProduct> products)//List<T>是实现了IEnumerable<T>接口的
    //可以被IEnumerable替代，代码的灵活性和可扩展性，这个方法签名可以最大化的接受灵活的数据类型
    {
        paintProducts.AddRange(products);
        List<PaintProduct> productList = paintProducts.ToList();//把IEnumerable转换成List
    }

    public void RemoveProduct(PaintProduct products)
    {
        paintProducts.Remove(products);
    }

    public bool CotainsProduct(PaintProduct products)
    {
        return paintProducts.Contains(products);

    }

    public PaintProduct FindProductByName(string productName)
    {
        return paintProducts.Find(p => p.ProductName == productName);

    }



}
