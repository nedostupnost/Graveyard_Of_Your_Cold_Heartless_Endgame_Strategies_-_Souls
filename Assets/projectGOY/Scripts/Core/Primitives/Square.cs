using System;

namespace Chess.Core
{
    public readonly struct Square : IEquatable<Square>
    {
        public int File { get; }
        public int Rank { get; }

        public Square(int file, int rank)
        {
            File = file;
            Rank = rank;
        }

        public bool IsValid()
        {
            return File >= 0 && File < 8 && Rank >= 0 && Rank < 8;
        }

        public bool Equals(Square other)
        {
            return File == other.File && Rank == other.Rank;
        }

        public override string ToString()
        {
            return $"{(char)('a' + File)}{Rank + 1}";
        }

        public override bool Equals(object obj)
        {
            return obj is Square other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(File, Rank);
        }

        public static bool operator ==(Square left, Square right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Square left, Square right)
        {
            return !left.Equals(right);
        }

        public Square Offset(int deltaFile, int deltaRank)
        {
            return new Square(File + deltaFile, Rank + deltaRank);
        }
    }
}
