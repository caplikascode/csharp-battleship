using System;

namespace LaivuMusis
{
    public class Position : IEquatable<Position>
    {
        public int Row { get; }
        public int Column { get; }

        public Position(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public static Position FromString(string coordinates)
        {
            if (string.IsNullOrEmpty(coordinates) || coordinates.Length < 2)
            {
                throw new FormatException("Neteisingas koordinačių formatas. Tinkamas formatas: A1, B5, t.t.");
            }

            // Pirmasis simbolis turėtų būti raidė (stulpelis)
            char columnChar = coordinates[0];
            if (!char.IsLetter(columnChar))
            {
                throw new FormatException("Pirmasis simbolis turėtų būti raidė, žyminti stulpelį.");
            }

            // Likę simboliai turėtų būti skaičius (eilutė)
            string rowString = coordinates.Substring(1);
            if (!int.TryParse(rowString, out int row) || row < 1)
            {
                throw new FormatException("Po raidės turėtų būti skaičius, žymintis eilutę.");
            }

            // Konvertuojame stulpelio raidę į indeksą (A -> 0, B -> 1, ...)
            int column = char.ToUpper(columnChar) - 'A';

            // Žaidimo lentoje eilutės ir stulpeliai prasideda nuo 1, bet mūsų masyve - nuo 0
            return new Position(row - 1, column);
        }

        public override string ToString()
        {
            // Konvertuojame atgal į žaidėjui suprantamą formatą (pvz., A1, B5, ...)
            char columnChar = (char)('A' + Column);
            return $"{columnChar}{Row + 1}";
        }

        public override bool Equals(object obj)
        {
            return obj is Position position && Equals(position);
        }

        public bool Equals(Position other)
        {
            return other != null && Row == other.Row && Column == other.Column;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Row, Column);
        }

        public static bool operator ==(Position left, Position right)
        {
            if (left is null)
            {
                return right is null;
            }

            return left.Equals(right);
        }

        public static bool operator !=(Position left, Position right)
        {
            return !(left == right);
        }
    }
} 