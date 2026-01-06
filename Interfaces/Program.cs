using Interfaces.Model;

namespace Interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Numbers numbers = new Numbers();
            numbers.Display();
            numbers.Demo();
            numbers.GetValue();
            Console.ReadKey();
        }
    }
}
