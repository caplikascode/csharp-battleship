using System;
using System.Collections.Generic;

namespace LaivuMusis
{
    public class GameManager
    {
        private Rules _rules;
        private GameLogger _logger;
        private Player _player1;
        private Player _player2;
        private Player _currentPlayer;
        private Player _opponentPlayer;
        private bool _gameOver;

        public GameManager()
        {
            _rules = new Rules();
            _logger = new GameLogger();
            _gameOver = false;
        }

        public void StartGame()
        {
            Console.Clear();
            
            // Nustatome žaidimo taisykles
            _rules.SetupRules();
            int boardSize = _rules.BoardSize;
            
            Console.Clear();
            Console.WriteLine($"Žaidimo lenta: {boardSize}x{boardSize}");
            Console.WriteLine("Laivų skaičius:");
            Console.WriteLine($"- 4 ilgio laivai: {_rules.Ships[4]}");
            Console.WriteLine($"- 3 ilgio laivai: {_rules.Ships[3]}");
            Console.WriteLine($"- 2 ilgio laivai: {_rules.Ships[2]}");
            Console.WriteLine($"- 1 ilgio laivai: {_rules.Ships[1]}");
            Console.WriteLine($"Bombų skaičius:");
            Console.WriteLine($"- Radarai: {_rules.RadarBombs}");
            Console.WriteLine($"- Sprogstamosios bangos: {_rules.ExplosiveBombs}");
            Console.WriteLine();
            
            // Sukuriame žaidėjus
            Console.WriteLine("Įveskite pirmojo žaidėjo vardą:");
            string player1Name = Console.ReadLine();
            _player1 = new Player(player1Name, boardSize, _rules.Ships, _rules.RadarBombs, _rules.ExplosiveBombs);
            
            Console.WriteLine("Įveskite antrojo žaidėjo vardą:");
            string player2Name = Console.ReadLine();
            _player2 = new Player(player2Name, boardSize, _rules.Ships, _rules.RadarBombs, _rules.ExplosiveBombs);
            
            // Žaidėjai išdėsto laivus
            SetupShips(_player1);
            Console.Clear();
            SetupShips(_player2);
            
            // Pradedame žaidimą
            _currentPlayer = _player1;
            _opponentPlayer = _player2;
            
            // Logguojame pradinę informaciją
            _logger.LogGameStart(_player1, _player2, _rules);
            
            // Žaidimo ciklas
            RunGameLoop();
        }

        private void SetupShips(Player player)
        {
            Console.Clear();
            Console.WriteLine($"{player.Name}, išdėstykite savo laivus.");
            Console.WriteLine("Galimos kryptys: H (horizontaliai) arba V (vertikaliai)");
            
            // Išdėstome laivus pagal taisykles
            foreach (var shipEntry in _rules.Ships)
            {
                int shipLength = shipEntry.Key;
                int shipCount = shipEntry.Value;
                
                for (int i = 0; i < shipCount; i++)
                {
                    bool shipPlaced = false;
                    
                    while (!shipPlaced)
                    {
                        Console.Clear();
                        player.PrintOwnBoard();
                        
                        Console.WriteLine($"Išdėstykite {shipLength} ilgio laivą (liko: {shipCount - i}):");
                        
                        Console.Write("Įveskite koordinates (pvz., A1): ");
                        string coordinates = Console.ReadLine().ToUpper();
                        
                        Console.Write("Įveskite kryptį (H - horizontaliai, V - vertikaliai): ");
                        string directionInput = Console.ReadLine().ToUpper();
                        ShipDirection direction = directionInput == "H" ? ShipDirection.Horizontal : ShipDirection.Vertical;
                        
                        try
                        {
                            Position position = Position.FromString(coordinates);
                            Ship ship = new Ship(shipLength, position, direction);
                            
                            if (player.TryPlaceShip(ship))
                            {
                                shipPlaced = true;
                                Console.WriteLine("Laivas sėkmingai išdėstytas!");
                                _logger.LogShipPlacement(player.Name, ship);
                            }
                            else
                            {
                                Console.WriteLine("Negalima išdėstyti laivo šioje pozicijoje. Bandykite dar kartą.");
                                Console.WriteLine("Paspauskite bet kurį klavišą, kad tęstumėte...");
                                Console.ReadKey();
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Neteisingas koordinačių formatas. Bandykite dar kartą.");
                            Console.WriteLine("Paspauskite bet kurį klavišą, kad tęstumėte...");
                            Console.ReadKey();
                        }
                    }
                }
            }
            
            Console.WriteLine($"{player.Name}, visi jūsų laivai išdėstyti!");
            Console.WriteLine("Paspauskite bet kurį klavišą, kad tęstumėte...");
            Console.ReadKey();
        }

        private void RunGameLoop()
        {
            while (!_gameOver)
            {
                Console.Clear();
                Console.WriteLine($"{_currentPlayer.Name} ėjimas");
                Console.WriteLine();
                
                _currentPlayer.PrintOpponentBoard();
                Console.WriteLine();
                _currentPlayer.PrintOwnBoard();
                
                Console.WriteLine();
                Console.WriteLine($"Radarai: {_currentPlayer.RadarBombs}, Sprogstamosios bangos: {_currentPlayer.ExplosiveBombs}");
                
                bool hitSuccess = MakeTurn();
                
                if (_opponentPlayer.AreAllShipsSunk())
                {
                    _gameOver = true;
                    Console.Clear();
                    Console.WriteLine($"Žaidimas baigtas! {_currentPlayer.Name} laimėjo!");
                    _logger.LogGameEnd(_currentPlayer.Name);
                    break;
                }
                
                if (!hitSuccess)
                {
                    // Keičiame žaidėjus tik jei nepataikėme
                    SwitchPlayers();
                }
                
                Console.WriteLine("Paspauskite bet kurį klavišą, kad tęstumėte...");
                Console.ReadKey();
            }
        }

        private bool MakeTurn()
        {
            Console.WriteLine("Pasirinkite veiksmą:");
            Console.WriteLine("1. Šauti");
            Console.WriteLine("2. Naudoti radarą");
            Console.WriteLine("3. Naudoti sprogstamąją bangą");
            
            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    return MakeShot();
                case "2":
                    return UseRadar();
                case "3":
                    return UseExplosiveBomb();
                default:
                    Console.WriteLine("Neteisingas pasirinkimas. Bandykite dar kartą.");
                    return MakeTurn();
            }
        }

        private bool MakeShot()
        {
            Console.Write("Įveskite koordinates šūviui (pvz., A1): ");
            string coordinates = Console.ReadLine().ToUpper();
            
            try
            {
                Position position = Position.FromString(coordinates);
                ShotResult result = _currentPlayer.Shoot(position, _opponentPlayer.OwnBoard);
                _logger.LogShot(_currentPlayer.Name, coordinates, result);
                
                if (result == ShotResult.Hit || result == ShotResult.Sunk)
                {
                    Console.WriteLine($"Pataikėte į priešo laivą! {(result == ShotResult.Sunk ? "Laivas nuskandintas!" : "")}");
                    return true; // Pataikėme, gauname dar vieną ėjimą
                }
                else
                {
                    Console.WriteLine("Nepataikėte!");
                    return false;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Neteisingas koordinačių formatas. Bandykite dar kartą.");
                return MakeShot();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                return MakeShot();
            }
        }

        private bool UseRadar()
        {
            if (_currentPlayer.RadarBombs <= 0)
            {
                Console.WriteLine("Nebeturite radarų!");
                return MakeTurn();
            }
            
            Console.Write("Įveskite koordinates radarui (pvz., A1): ");
            string coordinates = Console.ReadLine().ToUpper();
            
            try
            {
                Position position = Position.FromString(coordinates);
                _currentPlayer.UseRadar(position, _opponentPlayer.OwnBoard);
                _logger.LogRadarUse(_currentPlayer.Name, coordinates);
                
                Console.WriteLine("Radaras panaudotas sėkmingai!");
                return false; // Radaras neleidžia šauti dar kartą
            }
            catch (FormatException)
            {
                Console.WriteLine("Neteisingas koordinačių formatas. Bandykite dar kartą.");
                return UseRadar();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                return UseRadar();
            }
        }

        private bool UseExplosiveBomb()
        {
            if (_currentPlayer.ExplosiveBombs <= 0)
            {
                Console.WriteLine("Nebeturite sprogstamųjų bangų!");
                return MakeTurn();
            }
            
            Console.Write("Įveskite koordinates sprogstamajai bangai (pvz., A1): ");
            string coordinates = Console.ReadLine().ToUpper();
            
            try
            {
                Position position = Position.FromString(coordinates);
                bool hit = _currentPlayer.UseExplosiveBomb(position, _opponentPlayer.OwnBoard);
                _logger.LogExplosiveBombUse(_currentPlayer.Name, coordinates, hit);
                
                if (hit)
                {
                    Console.WriteLine("Sprogstamoji banga pataikė į priešo laivą!");
                    return true; // Pataikėme, gauname dar vieną ėjimą
                }
                else
                {
                    Console.WriteLine("Sprogstamoji banga nepataikė į priešo laivą.");
                    return false;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Neteisingas koordinačių formatas. Bandykite dar kartą.");
                return UseExplosiveBomb();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                return UseExplosiveBomb();
            }
        }

        private void SwitchPlayers()
        {
            if (_currentPlayer == _player1)
            {
                _currentPlayer = _player2;
                _opponentPlayer = _player1;
            }
            else
            {
                _currentPlayer = _player1;
                _opponentPlayer = _player2;
            }
        }
    }
} 