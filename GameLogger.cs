using System;
using System.IO;
using System.Text;

namespace LaivuMusis
{
    public class GameLogger
    {
        private readonly string _logFilePath;
        private readonly StringBuilder _logContent;

        public GameLogger()
        {
            // Sukuriame log failą su unikaliu pavadinimu
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            _logFilePath = $"zaidimo_log_{timestamp}.txt";
            _logContent = new StringBuilder();
            
            // Pridedame žaidimo pradžios antraštę
            _logContent.AppendLine("===== LAIVŲ MŪŠIO ŽAIDIMO ĮRAŠAS =====");
            _logContent.AppendLine($"Pradėta: {DateTime.Now}");
            _logContent.AppendLine();
        }

        public void LogGameStart(Player player1, Player player2, Rules rules)
        {
            _logContent.AppendLine("=== ŽAIDIMO PRADŽIA ===");
            _logContent.AppendLine($"Žaidėjai: {player1.Name} vs {player2.Name}");
            _logContent.AppendLine($"Lentos dydis: {rules.BoardSize}x{rules.BoardSize}");
            _logContent.AppendLine("Laivų skaičius:");
            
            foreach (var shipEntry in rules.Ships)
            {
                _logContent.AppendLine($"- {shipEntry.Key} ilgio laivai: {shipEntry.Value}");
            }
            
            _logContent.AppendLine($"Radarų skaičius: {rules.RadarBombs}");
            _logContent.AppendLine($"Sprogstamųjų bangų skaičius: {rules.ExplosiveBombs}");
            _logContent.AppendLine();
            
            // Išsaugome į failą
            SaveLog();
        }

        public void LogShipPlacement(string playerName, Ship ship)
        {
            _logContent.AppendLine($"Žaidėjas {playerName} išdėstė {ship.Length} ilgio laivą nuo {ship.StartPosition} " +
                                  $"kryptimi {(ship.Direction == ShipDirection.Horizontal ? "horizontaliai" : "vertikaliai")}");
            
            // Išsaugome į failą
            SaveLog();
        }

        public void LogShot(string playerName, string coordinates, ShotResult result)
        {
            string resultText = result switch
            {
                ShotResult.Hit => "pataikė į laivą",
                ShotResult.Miss => "nepataikė",
                ShotResult.Sunk => "nuskandino laivą",
                _ => "nežinomas rezultatas"
            };
            
            _logContent.AppendLine($"Žaidėjas {playerName} šovė į {coordinates} ir {resultText}");
            
            // Išsaugome į failą
            SaveLog();
        }

        public void LogRadarUse(string playerName, string coordinates)
        {
            _logContent.AppendLine($"Žaidėjas {playerName} panaudojo radarą pozicijoje {coordinates}");
            
            // Išsaugome į failą
            SaveLog();
        }

        public void LogExplosiveBombUse(string playerName, string coordinates, bool hit)
        {
            _logContent.AppendLine($"Žaidėjas {playerName} panaudojo sprogstamąją bangą pozicijoje {coordinates} " +
                                  $"ir {(hit ? "pataikė į laivą" : "nepataikė į laivą")}");
            
            // Išsaugome į failą
            SaveLog();
        }

        public void LogGameEnd(string winnerName)
        {
            _logContent.AppendLine("\n=== ŽAIDIMO PABAIGA ===");
            _logContent.AppendLine($"Laimėtojas: {winnerName}");
            _logContent.AppendLine($"Baigta: {DateTime.Now}");
            
            // Išsaugome į failą
            SaveLog();
        }

        private void SaveLog()
        {
            try
            {
                File.WriteAllText(_logFilePath, _logContent.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Klaida išsaugant žaidimo įrašą: {ex.Message}");
            }
        }
    }
} 