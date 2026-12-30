using System;
using System.Collections.Generic;

namespace LaivuMusis
{
    public class Rules
    {
        public int BoardSize { get; private set; }
        public Dictionary<int, int> Ships { get; private set; }
        public int RadarBombs { get; private set; }
        public int ExplosiveBombs { get; private set; }

        private const int MIN_BOARD_SIZE = 8;
        private const int MAX_BOARD_SIZE = 20;

        public Rules()
        {
            // Numatytieji nustatymai
            BoardSize = 10;
            Ships = new Dictionary<int, int>
            {
                { 4, 1 }, // 1 laivas, 4 langelių ilgio
                { 3, 2 }, // 2 laivai, 3 langelių ilgio
                { 2, 3 }, // 3 laivai, 2 langelių ilgio
                { 1, 4 }  // 4 laivai, 1 langelio ilgio
            };
            RadarBombs = 2;
            ExplosiveBombs = 2;
        }

        public void SetupRules()
        {
            Console.WriteLine("===== ŽAIDIMO TAISYKLIŲ NUSTATYMAS =====");
            SetBoardSize();
            SetShipCounts();
            SetBombCounts();

            // Patikriname, ar laivai tilps lentoje
            if (!ValidateShipsWillFit())
            {
                Console.WriteLine("Klaida: laivai netilps į lentą. Grįžtama į numatytuosius nustatymus.");
                ResetToDefaults();
            }
        }

        private void SetBoardSize()
        {
            bool validInput = false;
            
            while (!validInput)
            {
                Console.WriteLine($"Įveskite lentos dydį (nuo {MIN_BOARD_SIZE} iki {MAX_BOARD_SIZE}):");
                string input = Console.ReadLine();
                
                if (int.TryParse(input, out int size) && size >= MIN_BOARD_SIZE && size <= MAX_BOARD_SIZE)
                {
                    BoardSize = size;
                    validInput = true;
                }
                else
                {
                    Console.WriteLine($"Neteisingas įvesties formatas. Įveskite skaičių nuo {MIN_BOARD_SIZE} iki {MAX_BOARD_SIZE}.");
                }
            }
        }

        private void SetShipCounts()
        {
            // Nustatome laivų skaičių kiekvienam ilgiui
            Console.WriteLine("Nustatykite laivų skaičių:");
            
            foreach (var shipEntry in new Dictionary<int, int>(Ships))
            {
                int shipLength = shipEntry.Key;
                int defaultCount = shipEntry.Value;
                
                bool validInput = false;
                
                while (!validInput)
                {
                    Console.WriteLine($"Kiek {shipLength} ilgio laivų? (numatytasis: {defaultCount}):");
                    string input = Console.ReadLine();
                    
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        // Palikti numatytąją reikšmę
                        validInput = true;
                    }
                    else if (int.TryParse(input, out int count) && count >= 0)
                    {
                        Ships[shipLength] = count;
                        validInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Neteisingas įvesties formatas. Įveskite teigiamą skaičių arba palikite tuščią, kad naudotumėte numatytąją reikšmę.");
                    }
                }
            }
        }

        private void SetBombCounts()
        {
            // Nustatome radarų skaičių
            bool validInput = false;
            
            while (!validInput)
            {
                Console.WriteLine($"Kiek radarų? (numatytasis: {RadarBombs}):");
                string input = Console.ReadLine();
                
                if (string.IsNullOrWhiteSpace(input))
                {
                    // Palikti numatytąją reikšmę
                    validInput = true;
                }
                else if (int.TryParse(input, out int count) && count >= 0)
                {
                    RadarBombs = count;
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Neteisingas įvesties formatas. Įveskite teigiamą skaičių arba palikite tuščią, kad naudotumėte numatytąją reikšmę.");
                }
            }
            
            // Nustatome sprogstamųjų bangų skaičių
            validInput = false;
            
            while (!validInput)
            {
                Console.WriteLine($"Kiek sprogstamųjų bangų? (numatytasis: {ExplosiveBombs}):");
                string input = Console.ReadLine();
                
                if (string.IsNullOrWhiteSpace(input))
                {
                    // Palikti numatytąją reikšmę
                    validInput = true;
                }
                else if (int.TryParse(input, out int count) && count >= 0)
                {
                    ExplosiveBombs = count;
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Neteisingas įvesties formatas. Įveskite teigiamą skaičių arba palikite tuščią, kad naudotumėte numatytąją reikšmę.");
                }
            }
        }

        private bool ValidateShipsWillFit()
        {
            int totalShipCells = 0;
            
            foreach (var shipEntry in Ships)
            {
                int shipLength = shipEntry.Key;
                int shipCount = shipEntry.Value;
                
                totalShipCells += shipLength * shipCount;
            }
            
            // Įvertinant, kad kiekvienas laivas turi būti apsuptas bent vieno tuščio langelio,
            // vadinasi, kiekvienas laivas užima savo dydį + aplinkui esančius langelius
            // Konservatyvus vertinimas: laivas užima 3x tiek langelių, kiek yra jo ilgis
            int estimatedSpaceNeeded = totalShipCells * 3;
            
            // Patikrinti, ar visi laivai tilps į lentą
            int totalBoardCells = BoardSize * BoardSize;
            
            return estimatedSpaceNeeded <= totalBoardCells;
        }

        private void ResetToDefaults()
        {
            BoardSize = 10;
            Ships = new Dictionary<int, int>
            {
                { 4, 1 },
                { 3, 2 },
                { 2, 3 },
                { 1, 4 }
            };
            RadarBombs = 2;
            ExplosiveBombs = 2;
            
            Console.WriteLine("Taisyklės atstatytos į numatytąsias.");
            Console.WriteLine("Paspauskite bet kurį klavišą, kad tęstumėte...");
            Console.ReadKey();
        }
    }
} 