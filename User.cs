public class User<TID> where TID: struct
{
    public TID UserId { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public string DeliveryAddress { get; set; }

    public Guid DuluxCustomerId { get; set; }//唯一unique identifier 来区别某一个唯一的属性 //16位的字符
}


//class 是一个蓝图 template