using System.Collections.Generic;

namespace ConsoleApp3;

internal class Program
{
    private static Random _r = new Random();
    private static List<int> _list = new List<int>();
    static void Main(string[] args)
    {

        InitializeList(10);

        while (true) {
            int num = 0;
            try
            {
                num = WriteMenu();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }

            Console.WriteLine($"A {num}. számot választottad!");
            MenuSwitch(num);
            Console.ReadKey();
        }  
    }

    static void InitializeList(int num, int min=1, int max=10)
    {
        for (int i = 0; i < num; i++)
        {
            _list.Add(_r.Next(min, max+1));
        }
    }

    static void MenuSwitch(int num)
    {
        switch (num)
        {
            case 1: Console.WriteLine(String.Join(' ', _list)); break;
            case 2:
                Console.WriteLine("Add meg a számot amit hozzá szeretnél adni!");
                Console.Write("Szám: ");
                int number = CheckNum();
                _list.Add(number);
                break;
            case 3: Console.WriteLine(_list.Max()); break;
            case 4: Console.WriteLine(_list.Min()); break;
            case 5:
                Console.WriteLine("Add meg a számot amit ki akarsz törölni!");
                Console.Write("Szám: ");
                int numberToDelete = CheckNum();
                _list.Remove(numberToDelete);
                break;
            case 6: Console.WriteLine("Kilépés az alkalmazásból..."); Environment.Exit(0); break;
            default: Console.WriteLine("A számnak 1-6 között kell lennie!"); break;
        }
    }

    static int CheckNum()
    {
        int chosenNumber = 0;
        if (int.TryParse(Console.ReadLine(), out chosenNumber))
        {
            return chosenNumber;
        }
        else
        {
            Console.WriteLine("Hibás szám!");
            return default;
        }
    }

    static int WriteMenu()
    {
        Console.Clear();
        Console.WriteLine("[1] - Adatok listázása\n");
        Console.WriteLine("[2] - Adatok létrehozása\n");
        Console.WriteLine("[3] - Legnagyobb adat\n");
        Console.WriteLine("[4] - Legkisebb adat\n");
        Console.WriteLine("[5] - Adat törlése\n");
        Console.WriteLine("[6] - Kilépés");

        Console.Write("\nVálasz: ");

        int chosenNumber = CheckNum();

        if (chosenNumber < 1 || chosenNumber > 6)
        {
            throw new Exception("Helytelen szám!");
        }
        
        return chosenNumber;
    }
}