using IMammal.Model;

namespace IMammal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IMammals m = new Human();
            Console.Write("Enter a Human Name: ");
            string name =Console.ReadLine();
            Console.WriteLine("Body Temperature: " + m.GetBodyTemp(name));

            Console.ReadKey();
        }
    }
}
