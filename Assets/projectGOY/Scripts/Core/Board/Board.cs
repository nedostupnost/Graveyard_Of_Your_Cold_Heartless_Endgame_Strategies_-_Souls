using System;

namespace Chess.Core
{
    public sealed class Board : IBoardView
    {
        public const int Size = 8;

        int IBoardView.Size => Size;

        private readonly Piece?[,] _squares = new Piece?[Size, Size];

        private static void ValidateSquare(Square square, string paramName)
        {
            if (!square.IsValid())
            {
                throw new ArgumentOutOfRangeException(paramName,$"Square {square} is outside the board bounds.");
            }
        }

        public bool Contains(Square square)
        {
            return square.IsValid();
        }

        public Piece? GetPiece(Square square)
        {
            ValidateSquare(square, nameof(square));
            return _squares[square.File, square.Rank];
        }

        public void SetPiece(Square square, Piece? piece)
        {
            ValidateSquare(square, nameof(square));
            _squares[square.File, square.Rank] = piece;
        }

        public void Clear()
        {
            for (int file = 0; file < Size; file++)
            {
                for (int rank = 0; rank < Size; rank++)
                {
                    _squares[file, rank] = null;
                }
            }
        }

        public bool MovePiece(Square from, Square to)
        {
            ValidateSquare(from, nameof(from));
            ValidateSquare(to, nameof(to));
            
            Piece? piece = _squares[from.File, from.Rank];
            if (!piece.HasValue)
            {
                return false;
            }

            if (from == to)
            {
                return false;
            }

            _squares[to.File, to.Rank] = piece;
            _squares[from.File, from.Rank] = null;
            return true;
        }

        public Board Clone()
        {
            var copy = new Board();
            for (int file = 0; file < Size; file++)
            {
                for (int rank = 0; rank < Size; rank++)
                {
                    var square = new Square(file, rank);
                    Piece? piece = GetPiece(square);
                    if (piece.HasValue)
                    {
                        copy.SetPiece(square, piece.Value);
                    }
                }
            }

            return copy;
        }

    }
}
