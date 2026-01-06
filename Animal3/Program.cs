using Animal3.Model;

namespace Animal3
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Animals cat = new Cat();
           cat.SaySomething();
           Animals dog = new Dog();
            dog.SaySomething();
            Console.ReadKey();
        }
    }
}
