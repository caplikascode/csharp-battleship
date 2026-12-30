using System;
using System.Collections.Generic;

namespace LaivuMusis
{
    public class Player
    {
        public string Name { get; private set; }
        public Board OwnBoard { get; private set; }
        public Board OpponentBoard { get; private set; }
        public int RadarBombs { get; private set; }
        public int ExplosiveBombs { get; private set; }
        private List<Ship> _ships;

        public Player(string name, int boardSize, Dictionary<int, int> ships, int radarBombs, int explosiveBombs)
        {
            Name = name;
            OwnBoard = new Board(boardSize);
            OpponentBoard = new Board(boardSize, true); // Sukuriame priešininko lentą su Unknown būsena
            RadarBombs = radarBombs;
            ExplosiveBombs = explosiveBombs;
            _ships = new List<Ship>();
        }

        public bool TryPlaceShip(Ship ship)
        {
            // Patikriname, ar laivas neišlystų iš lentos
            if (!OwnBoard.IsWithinBounds(ship))
            {
                return false;
            }

            // Patikriname, ar laivas nesikerta su kitais laivais ir išlaiko atstumą
            if (!OwnBoard.IsValidPlacement(ship))
            {
                return false;
            }

            // Įdedame laivą į lentą
            OwnBoard.PlaceShip(ship);
            _ships.Add(ship);
            
            return true;
        }

        public void PrintOwnBoard()
        {
            Console.WriteLine($"--- {Name} lenta ---");
            OwnBoard.Print(true);
        }

        public void PrintOpponentBoard()
        {
            Console.WriteLine($"--- Priešininko lenta ---");
            OpponentBoard.Print(false);
        }

        public ShotResult Shoot(Position position, Board targetBoard)
        {
            // Patikriname, ar jau šovėme į šią poziciją
            if (OpponentBoard.GetCellState(position) != CellState.Unknown &&
                OpponentBoard.GetCellState(position) != CellState.RadarShip)
            {
                throw new InvalidOperationException("Jau šovėte į šią poziciją!");
            }

            // Gauname rezultatą iš tikslo lentos
            ShotResult result = targetBoard.TakeShot(position);
            
            // Atnaujiname savo priešininko lentos vaizdą
            switch (result)
            {
                case ShotResult.Miss:
                    OpponentBoard.SetCellState(position, CellState.Miss);
                    break;
                case ShotResult.Hit:
                    OpponentBoard.SetCellState(position, CellState.Hit);
                    break;
                case ShotResult.Sunk:
                    OpponentBoard.SetCellState(position, CellState.Hit);
                    
                    // Jei nuskandinome laivą, pažymime jo aplinkinius langelius kaip nepataikytus
                    Ship sunkShip = targetBoard.GetShipAt(position);
                    if (sunkShip != null)
                    {
                        foreach (Position shipPos in sunkShip.GetPositions())
                        {
                            OpponentBoard.SetCellState(shipPos, CellState.Hit);
                        }
                        
                        // Pažymime aplinkinius langelius kaip nepataikytus
                        foreach (Position surroundingPos in targetBoard.GetSurroundingPositions(sunkShip))
                        {
                            if (OpponentBoard.IsWithinBounds(surroundingPos) && 
                                (OpponentBoard.GetCellState(surroundingPos) == CellState.Unknown ||
                                 OpponentBoard.GetCellState(surroundingPos) == CellState.RadarShip))
                            {
                                OpponentBoard.SetCellState(surroundingPos, CellState.Miss);
                            }
                        }
                    }
                    break;
            }
            
            return result;
        }

        public bool AreAllShipsSunk()
        {
            foreach (Ship ship in _ships)
            {
                if (!ship.IsSunk)
                {
                    return false;
                }
            }
            
            return true;
        }

        public void UseRadar(Position position, Board targetBoard)
        {
            if (RadarBombs <= 0)
            {
                throw new InvalidOperationException("Nebeturite radarų!");
            }

            // Atskleidžiame atsitiktinį plotą aplink nurodytą poziciją
            Random random = new Random();
            int radarRadius = random.Next(1, 4); // Atsitiktinis spindulys nuo 1 iki 3
            
            for (int row = position.Row - radarRadius; row <= position.Row + radarRadius; row++)
            {
                for (int col = position.Column - radarRadius; col <= position.Column + radarRadius; col++)
                {
                    Position radarPos = new Position(row, col);
                    
                    if (targetBoard.IsWithinBounds(radarPos))
                    {
                        CellState targetState = targetBoard.GetCellState(radarPos);
                        CellState currentState = OpponentBoard.GetCellState(radarPos);
                        
                        // Jei jau atspėta pozicija, neužrašome per naują
                        if (currentState == CellState.Hit || currentState == CellState.Miss)
                        {
                            continue;
                        }
                        
                        if (targetState == CellState.Ship)
                        {
                            // Rodome, kad čia yra laivas, bet ne kaip "pataikyta"
                            OpponentBoard.SetCellState(radarPos, CellState.RadarShip);
                        }
                        else if (targetState == CellState.Empty)
                        {
                            // Rodome, kad čia nėra laivo
                            OpponentBoard.SetCellState(radarPos, CellState.Miss);
                        }
                    }
                }
            }
            
            RadarBombs--;
        }

        public bool UseExplosiveBomb(Position position, Board targetBoard)
        {
            if (ExplosiveBombs <= 0)
            {
                throw new InvalidOperationException("Nebeturite sprogstamųjų bangų!");
            }

            bool hitAnyShip = false;
            
            // Sprogstamoji banga veikia 3x3 plotą aplink pasirinktą poziciją
            for (int row = position.Row - 1; row <= position.Row + 1; row++)
            {
                for (int col = position.Column - 1; col <= position.Column + 1; col++)
                {
                    Position bombPos = new Position(row, col);
                    
                    if (targetBoard.IsWithinBounds(bombPos))
                    {
                        // Patikriname, ar jau šovėme į šią poziciją
                        CellState currentState = OpponentBoard.GetCellState(bombPos);
                        if (currentState == CellState.Unknown || currentState == CellState.RadarShip)
                        {
                            ShotResult result = targetBoard.TakeShot(bombPos);
                            
                            if (result == ShotResult.Hit || result == ShotResult.Sunk)
                            {
                                hitAnyShip = true;
                                OpponentBoard.SetCellState(bombPos, CellState.Hit);
                                
                                if (result == ShotResult.Sunk)
                                {
                                    // Jei nuskandinome laivą, pažymime jo aplinkinius langelius kaip nepataikytus
                                    Ship sunkShip = targetBoard.GetShipAt(bombPos);
                                    if (sunkShip != null)
                                    {
                                        foreach (Position shipPos in sunkShip.GetPositions())
                                        {
                                            OpponentBoard.SetCellState(shipPos, CellState.Hit);
                                        }
                                        
                                        // Pažymime aplinkinius langelius kaip nepataikytus
                                        foreach (Position surroundingPos in targetBoard.GetSurroundingPositions(sunkShip))
                                        {
                                            if (OpponentBoard.IsWithinBounds(surroundingPos) && 
                                                (OpponentBoard.GetCellState(surroundingPos) == CellState.Unknown ||
                                                 OpponentBoard.GetCellState(surroundingPos) == CellState.RadarShip))
                                            {
                                                OpponentBoard.SetCellState(surroundingPos, CellState.Miss);
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                OpponentBoard.SetCellState(bombPos, CellState.Miss);
                            }
                        }
                    }
                }
            }
            
            ExplosiveBombs--;
            return hitAnyShip;
        }
    }
} 