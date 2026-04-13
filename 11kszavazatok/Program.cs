using System.Threading.Channels;

namespace _11kszavazatok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Partys> partys = FileManager.ReadFile("partok.csv");
            
            while (true)
            {
                Console.WriteLine(String.Join('\n', partys));
                Vote(partys);
                Console.Clear();
            }
        }
        static void Vote(List<Partys>partys)
        {
            Console.WriteLine("Melyik pártra szeretne szavazni?");
            Console.WriteLine("---------------------------------------------------");
            string valasz = Console.ReadLine();
            Console.WriteLine("---------------------------------------------------");

            foreach (Partys p in partys)
            {
                if (p.Name == valasz.Trim())
                {
                    p.AddVotes(1);
                }
            }
            Console.WriteLine("Szavazat hozzáadva");
            Console.WriteLine("---------------------------------------------------");
        }

    }
   
}
