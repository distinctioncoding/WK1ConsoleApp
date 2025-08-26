public class User<TID> where TID : struct //class
{
    public TID UserId { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public string DliveryAddress { get; set; }

    public Guid DuluxCustomerID { get; set; }//唯一标识符 unque identifier 来区别某一个唯一属性；16位的字符

}