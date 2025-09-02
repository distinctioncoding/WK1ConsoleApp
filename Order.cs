public class Order
{
    public List<PaintProduct> PaintProducts { get; set; }

    public Order()
    {
        PaintProducts = new List<PaintProduct> { };//避免null exception
    }

    public User<int> User { get; set; } //relationship , 关联 // 约束

    public void AddProduct(PaintProduct paintProduct)
    {
        PaintProducts.Add(paintProduct);
    }

    public void AddProducts(IEnumerable<PaintProduct> paintProducts)// List<T> 肯定是实现了IEnumerable<T>的， 
    //可以被IEnumerable替代， 代码的灵活性和可扩展性， 这个方法签名可以最大化接受灵活的数据类型， 
    {
        PaintProducts.AddRange(paintProducts);

        List<PaintProduct> productsList = paintProducts.ToList();
    }

   //动物收容所
    public void AddAnimal(Animal animal) //猫进不来了
    {

    }

    public void RemoveProduct(PaintProduct paintProduct)
    {
        PaintProducts.Remove(paintProduct);
    }

    public bool ContainsProduct(PaintProduct paintProduct)
    {
        return PaintProducts.Contains(paintProduct);
    }

    public PaintProduct FindProductByName(string productName)
    {
        Func<PaintProduct, bool> func = paintProduct => paintProduct.ProductName == productName;

        PaintProduct product = PaintProducts.FirstOrDefault(func);

        if (product == null)
        {
            throw new Exception("product not found");
        }

        return product;
    }




}

public class Animal
{

}

public class Dog : Animal
{

}

public class Cat : Animal
{
    
}