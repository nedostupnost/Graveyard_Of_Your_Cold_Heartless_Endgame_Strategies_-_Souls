using System;

namespace Chess.Core
{
    public readonly struct Move : IEquatable<Move>
    {
        public Square From { get; }
        public Square To { get; }
        public PieceType? Promotion { get; }

        public bool IsPromotion => Promotion.HasValue;

        public Move(Square from, Square to, PieceType? promotion = null)
        {
            From = from;
            To = to;
            Promotion = promotion;
        }

        public bool Equals(Move other)
        {
            return From == other.From && To == other.To && Promotion == other.Promotion;
        }

        public override bool Equals(object obj)
        {
            return obj is Move other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(From, To, Promotion);
        }

        public override string ToString()
        {
            return Promotion.HasValue ? $"{From}{To}={Promotion.Value}" : $"{From}{To}";
        }

        public static bool operator ==(Move left, Move right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Move left, Move right)
        {
            return !left.Equals(right);
        }
    }
}
