using System;
using System.Collections.Generic;
using System.Text;

namespace LaivuMusis
{
    public enum CellState
    {
        Unknown,  // Nežinoma (priešininko lenta)
        Empty,    // Tuščia
        Ship,     // Laivas
        Hit,      // Pataikyta į laivą
        Miss,     // Nepataikyta (tuščia)
        RadarShip // Radaru aptiktas laivas
    }

    public enum ShotResult
    {
        Miss,  // Nepataikyta
        Hit,   // Pataikyta į laivą
        Sunk   // Laivas nuskandintas
    }

    public class Board
    {
        private readonly int _size;
        private readonly CellState[,] _cells;
        private readonly Dictionary<Position, Ship> _shipPositions;

        public Board(int size)
        {
            _size = size;
            _cells = new CellState[size, size];
            _shipPositions = new Dictionary<Position, Ship>();
            
            // Inicializuojame visas ląsteles kaip tuščias
            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    _cells[row, col] = CellState.Empty;
                }
            }
        }

        // Konstruktorius priešininko lentai
        public Board(int size, bool isOpponent)
        {
            _size = size;
            _cells = new CellState[size, size];
            _shipPositions = new Dictionary<Position, Ship>();
            
            // Jei tai priešininko lenta, inicializuojame visas ląsteles kaip nežinomas
            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    _cells[row, col] = isOpponent ? CellState.Unknown : CellState.Empty;
                }
            }
        }

        public bool IsWithinBounds(Position position)
        {
            return position.Row >= 0 && position.Row < _size &&
                   position.Column >= 0 && position.Column < _size;
        }

        public bool IsWithinBounds(Ship ship)
        {
            foreach (Position position in ship.GetPositions())
            {
                if (!IsWithinBounds(position))
                {
                    return false;
                }
            }
            
            return true;
        }

        public bool IsValidPlacement(Ship ship)
        {
            // Patikriname, ar laivas neišlystų iš lentos
            if (!IsWithinBounds(ship))
            {
                return false;
            }
            
            // Patikriname, ar laivas nekerta kitų laivų ir išlaiko atstumą
            foreach (Position position in ship.GetPositions())
            {
                if (_cells[position.Row, position.Column] == CellState.Ship)
                {
                    return false;
                }
                
                // Patikriname, ar laivas išlaiko atstumą nuo kitų laivų
                for (int row = position.Row - 1; row <= position.Row + 1; row++)
                {
                    for (int col = position.Column - 1; col <= position.Column + 1; col++)
                    {
                        Position surroundingPos = new Position(row, col);
                        
                        if (IsWithinBounds(surroundingPos) && 
                            _cells[surroundingPos.Row, surroundingPos.Column] == CellState.Ship &&
                            !ship.ContainsPosition(surroundingPos))
                        {
                            return false;
                        }
                    }
                }
            }
            
            return true;
        }

        public void PlaceShip(Ship ship)
        {
            foreach (Position position in ship.GetPositions())
            {
                _cells[position.Row, position.Column] = CellState.Ship;
                _shipPositions[position] = ship;
            }
        }

        public ShotResult TakeShot(Position position)
        {
            if (!IsWithinBounds(position))
            {
                throw new ArgumentOutOfRangeException(nameof(position), "Pozicija už lentos ribų!");
            }
            
            CellState currentState = _cells[position.Row, position.Column];
            
            if (currentState == CellState.Hit || currentState == CellState.Miss)
            {
                throw new InvalidOperationException("Jau šovėte į šią poziciją!");
            }
            
            if (currentState == CellState.Ship)
            {
                // Pataikyta į laivą
                _cells[position.Row, position.Column] = CellState.Hit;
                
                // Patikriname, ar laivas nuskandintas
                Ship hitShip = _shipPositions[position];
                hitShip.Hit(position);
                
                if (hitShip.IsSunk)
                {
                    return ShotResult.Sunk;
                }
                
                return ShotResult.Hit;
            }
            else
            {
                // Nepataikyta
                _cells[position.Row, position.Column] = CellState.Miss;
                return ShotResult.Miss;
            }
        }

        public void SetCellState(Position position, CellState state)
        {
            if (IsWithinBounds(position))
            {
                _cells[position.Row, position.Column] = state;
            }
        }

        public CellState GetCellState(Position position)
        {
            if (IsWithinBounds(position))
            {
                return _cells[position.Row, position.Column];
            }
            
            throw new ArgumentOutOfRangeException(nameof(position), "Pozicija už lentos ribų!");
        }

        public Ship GetShipAt(Position position)
        {
            if (_shipPositions.TryGetValue(position, out Ship ship))
            {
                return ship;
            }
            
            return null;
        }

        public List<Position> GetSurroundingPositions(Ship ship)
        {
            List<Position> surroundingPositions = new List<Position>();
            
            foreach (Position shipPosition in ship.GetPositions())
            {
                for (int row = shipPosition.Row - 1; row <= shipPosition.Row + 1; row++)
                {
                    for (int col = shipPosition.Column - 1; col <= shipPosition.Column + 1; col++)
                    {
                        Position pos = new Position(row, col);
                        
                        if (IsWithinBounds(pos) && !ship.ContainsPosition(pos) && !surroundingPositions.Contains(pos))
                        {
                            surroundingPositions.Add(pos);
                        }
                    }
                }
            }
            
            return surroundingPositions;
        }

        public void Print(bool showShips)
        {
            // Spausdiname stulpelių vardus
            Console.Write("    ");
            for (int col = 0; col < _size; col++)
            {
                char colName = (char)('A' + col);
                Console.Write($"{colName}   ");
            }
            Console.WriteLine();
            
            // Spausdiname lentą
            for (int row = 0; row < _size; row++)
            {
                // Spausdiname eilutės numerį
                Console.Write($"{row + 1,2}  ");
                
                for (int col = 0; col < _size; col++)
                {
                    CellState state = _cells[row, col];
                    string symbol;
                    
                    switch (state)
                    {
                        case CellState.Empty:
                            symbol = " ";
                            break;
                        case CellState.Ship:
                            symbol = showShips ? "#" : " ";
                            break;
                        case CellState.Hit:
                            symbol = "X";
                            break;
                        case CellState.Miss:
                            symbol = "O";
                            break;
                        case CellState.Unknown:
                            symbol = " ";
                            break;
                        case CellState.RadarShip:
                            symbol = "?";
                            break;
                        default:
                            symbol = " ";
                            break;
                    }
                    
                    Console.Write($"[{symbol}] ");
                }
                
                Console.WriteLine();
            }
        }
    }
} 