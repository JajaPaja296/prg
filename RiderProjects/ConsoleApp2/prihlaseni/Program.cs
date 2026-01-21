using System;

namespace Prihlaseni
{
    class Program
    {
       
        private const string SpravneHeslo = "JetBrainsRider2024";

        static void Main(string[] args)
        {
            Console.WriteLine("--- Přihlášení k Systému ---");
            Console.Write("Zadejte heslo: ");
            
            string zadaneHeslo = Console.ReadLine();
            
            if (zadaneHeslo == SpravneHeslo)
            {
                Console.WriteLine("Přístup povolen");
            }
            else
            {
                Console.WriteLine("Přístup zamítnut");
            }
        }
    }
}