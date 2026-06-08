using System;

class Program
{
    static void Main()
    {
        bool davomEt = true;

        while (davomEt)
        {
            Console.WriteLine("=== CALCULATOR ===");
            Console.WriteLine("1 - Qo'shish");
            Console.WriteLine("2 - Ayirish");
            Console.WriteLine("3 - Ko'paytirish");
            Console.WriteLine("4 - Bo'lish");
            Console.WriteLine("0 - Chiqish");

            Console.Write("Tanlov: ");
            int tanlov = Convert.ToInt32(Console.ReadLine());

            if (tanlov == 0)
            {
                Console.WriteLine("Dastur tugadi 👋");
                davomEt = false;
                continue;
            }

            Console.Write("1-son: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("2-son: ");
            double b = Convert.ToDouble(Console.ReadLine());

            switch (tanlov)
            {
                case 1:
                    Console.WriteLine("Natija: " + (a + b));
                    break;
                case 2:
                    Console.WriteLine("Natija: " + (a - b));
                    break;
                case 3:
                    Console.WriteLine("Natija: " + (a * b));
                    break;
                case 4:
                    Console.WriteLine("Natija: " + (a / b));
                    break;
            }
        }
    }
}