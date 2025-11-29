using System.ComponentModel.Design;

namespace _20._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the path to the file containing the grades:");
            string inputFile = "";
            while (string.IsNullOrEmpty(inputFile))
            {
                inputFile = Console.ReadLine();
                if (!File.Exists(inputFile))
                {
                    Console.WriteLine("File not found. Please enter a valid file path:");
                    inputFile = "";
                }
            }
            var file = new StreamReader(inputFile);
            int count = 0;
            float somma = 0;
            float voto = 0;

            while (!file.EndOfStream)
            {
                string line = file.ReadLine();
                if (!float.TryParse(line, out voto))
                {
                    Console.WriteLine($"voto errato {voto}\n");
                }
                else
                {
                    Console.WriteLine(voto);
                    somma += voto;
                    count++;
                }
            }
            file.Close();
            float media = somma / count;
            Console.WriteLine($"The average grade is: {media}");


            file = new StreamReader(inputFile);
            Console.WriteLine("voti sopra la media:");
            while (!file.EndOfStream)
            {
                string line = file.ReadLine();
                if (float.TryParse(line, out voto))
                {
                    if (voto > media)
                    {
                        Console.WriteLine(voto);
                    }
                }
                else
                {
                    Console.WriteLine($"voto errato {voto}\n");
                }
            }
            file.Close();
        }
    }
}
