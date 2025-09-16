namespace Challenge4._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please input a number?");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Please input a second number?");
            int num2 = Convert.ToInt32(Console.ReadLine());
            if (num1 % 2 == 0 && num2 % 2 == 0)
            {
                Console.WriteLine(num1 * num2);
            }
            else if (num1 % 3 == 0 && num2 % 3 == 0)
            {
                Console.WriteLine(num1 * num2);
            }
            else
            {
                Console.WriteLine(num1 + num2);
            }
        }
    }
}
