using Hierarchy.Model;

namespace Hierarchy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal a = new Cat();
            Console.WriteLine(a.Cry());
            a.Fly();
            a.Walk();

            Console.WriteLine();

            Animal b = new Crow();
            Console.WriteLine(b.Cry());
            b.Fly();
            b.Walk();

            Console.ReadKey();
        }
    }
}
