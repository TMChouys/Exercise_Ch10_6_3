namespace Exercise_Ch10_6_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 建立Customer物件
            Customer joe = new Customer("陳會安",
                                        "台北市", "桃園市");
            Console.WriteLine(joe.GetCustomerInfo());
            Console.Read();

        }
    }
}
