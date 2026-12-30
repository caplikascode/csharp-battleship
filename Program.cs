using System;

namespace LaivuMusis
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Laivų Mūšis";

            Console.WriteLine("===== LAIVŲ MŪŠIS =====");
            
            // Inicijuojame žaidimą
            GameManager gameManager = new GameManager();
            gameManager.StartGame();

            Console.WriteLine("Žaidimas baigtas. Paspauskite bet kurį klavišą, kad uždarytumėte programą...");
            Console.ReadKey();
        }
    }
} 