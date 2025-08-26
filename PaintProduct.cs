using System;

public class PaintProduct
{
    public const string PREFIX = "PRODUCT_";

    public readonly DateTime CreateTime;

    public string ProductName { get; set; } //properties 属性 //默认情况下 如果没有访问修饰符， 
    // 那么会被自动assign 给private, 也就是说除了这个类内部代码， 外部无法访问这个字段
    public decimal ProductPrice { get; set; }
    public string Description { get; set; }

    public PaintProduct(string productName, decimal productPrice, string description) //构造函数 是没有返回值
    {
        ProductName = productName;
        ProductPrice = productPrice;
        Description = description;
        CreateTime = DateTime.Now;
    } //初始化里面的属性

    public PaintProduct()
    {

    }

    public void DisplayProductInfo()
    {
        System.Console.WriteLine($"Product Name: {ProductName}, Price is {ProductPrice}");
    }

    public decimal GetMaxDiscount(int rate)
    {
        return ProductPrice * rate;
    }

    public virtual decimal GetMaxDiscount(int rate, bool isOverridable) //method overloading
    {
        if (!isOverridable)
        {
            if (rate < 20)
            {
                return rate * ProductPrice;
            }

            throw new Exception();
        }

        return rate * ProductPrice;
    }

    public bool isExpired(PaintProduct product, DateTime productDate)
    {
        //bool isExpired = (datetime.now - productDate).days > 720 ;
        DateTime currentDate = DateTime.Now;
        int days = DateTimeHelper.GetDaysBetweenDates(productDate, currentDate);

        if (days >= 720)
        {
            return true;
        }
        return false;
            
    }
}