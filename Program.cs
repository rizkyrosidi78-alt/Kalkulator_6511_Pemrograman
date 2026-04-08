// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

class Kalkulator
{
    static void Main(string[] args)
    {
        int a = 10;
        int b = 6;

        console.WriteLine("Hasil Penambahan: {0} + {1} = {2}", a, b, Penambahan(a, b));
        console.WriteLine("Hasil Penambahan: {0} - {1} = {2}", a, b, Pengurangan(a, b));

        console.WriteLine("\nTekan sembarang key untuk keluar");
        console.ReadKey();
    }

    static int Penambahan(int a, int b)
    {
        return a + b;
    }

    static int Pengurangan(int a, int b)
    {
        return a - b;
    }
}