using Animals.Model;

namespace Animals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyAnimals a = new MyAnimals();
            Console.Write("Enter a Temperature: ");
            int body=int.Parse(Console.ReadLine());
            a.BodyTemp =body;
            Console.Write("Enter a Name: ");
            string name=Console.ReadLine();

            int temp=a.GetBodyTemp(name);

            Console.WriteLine("Body Temperature: " + temp);

            Console.ReadKey();
        }
    }
}
