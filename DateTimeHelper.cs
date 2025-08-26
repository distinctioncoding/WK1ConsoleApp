public static class DateTimeHelper//静态类
{
    public static int GetDaysBetweenDates(this DateTime startDate, DateTime endDate)
    //这个method属于这个class本身，不属于这个类实例化instance出来的
    {
        int days = (endDate - startDate).Days;
        return days;
    }


}