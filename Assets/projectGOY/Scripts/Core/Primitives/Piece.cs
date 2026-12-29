using System;

namespace Chess.Core
{
    public readonly struct Piece : IEquatable<Piece>
    {
        public PieceType Type { get; }
        public PieceColor Color { get; }

        public Piece(PieceType type, PieceColor color)
        {
            Type = type;
            Color = color;
        }

        public bool Equals(Piece other)
        {
            return Type == other.Type && Color == other.Color;
        }

        public override bool Equals(object obj)
        {
            return obj is Piece other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Type, Color);
        }

        public static bool operator ==(Piece left, Piece right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Piece left, Piece right)
        {
            return !left.Equals(right);
        }
    }
}
