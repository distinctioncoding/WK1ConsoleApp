public static class DateTimeHelper //静态类 //这里把DateTimeHelper修饰成statis 
// 主要是为了防止它被new, 被实例化， 因为他的目的是保存静态成员
{
    public static int GetDaysBetweenDates(this DateTime startDate, DateTime endDate)
    //这个方法是属于这个类class本身自己的， 不属于这个类实例化出来的object/instance
    {
        int days = (endDate - startDate).Days;
        return days;
    }
}