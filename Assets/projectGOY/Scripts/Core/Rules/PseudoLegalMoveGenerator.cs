using System;
using System.Collections.Generic;

namespace Chess.Core
{
    public static class PseudoLegalMoveGenerator
    {
        public static List<Move> GenerateMoves(IBoardView board, Square origin)
        {
            if (board is null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (!board.Contains(origin))
            {
                throw new ArgumentOutOfRangeException(nameof(origin), $"Square {origin} is outside the board bounds");
            }

            Piece? piece = board.GetPiece(origin);

            if (!piece.HasValue)
            {
                return new List<Move>(0);
            }

            return piece.Value.Type switch
            {
                PieceType.Knight => KnightMoveGenerator.GeneratePseudoLegalMoves(board, origin),
                PieceType.Rook => RookMoveGenerator.GeneratePseudoLegalMoves(board, origin),
                PieceType.Bishop => BishopMoveGenerator.GeneratePseudoLegalMoves(board, origin),
                PieceType.Queen => QueenMoveGenerator.GeneratePseudoLegalMoves(board, origin),
                PieceType.King => KingMoveGenerator.GeneratePseudoLegalMoves(board, origin),
                PieceType.Pawn => PawnMoveGenerator.GeneratePseudoLegalMoves(board, origin),
                _ => new List<Move>(0)
            };
        }

        public static List<Move> GenerateMovesForColor(IBoardView board, PieceColor color)
        {
            if (board is null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            var allMoves = new List<Move>(64);

            for (int file = 0; file < board.Size; file++)
            {
                for (int rank = 0; rank < board.Size; rank++)
                {
                    var square = new Square(file, rank);
                    Piece? piece = board.GetPiece(square);

                    if (!piece.HasValue || piece.Value.Color != color)
                    {
                        continue;
                    }

                    List<Move> pieceMoves = GenerateMoves(board, square);
                    allMoves.AddRange(pieceMoves);
                }
            }

            return allMoves;
        }
    }
}