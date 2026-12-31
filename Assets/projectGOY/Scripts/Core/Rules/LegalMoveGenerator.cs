using System;
using System.Collections.Generic;

namespace Chess.Core
{
    public static class LegalMoveGenerator
    {
        public static List<Move> GenerateMoves(Board board, Square origin)
        {
            if (board is null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (!board.Contains(origin))
            {
                throw new ArgumentOutOfRangeException(nameof(origin),
                    $"Square {origin} is outside the board bounds."
                );
            }

            Piece? originPiece = board.GetPiece(origin);
            if (!originPiece.HasValue)
            {
                return new List<Move>(0);
            }

            PieceColor moverColor = originPiece.Value.Color;
            List<Move> pseudoMoves = PseudoLegalMoveGenerator.GenerateMoves(board, origin);
            var legalMoves = new List<Move>(pseudoMoves.Count);

            for (int i = 0; i < pseudoMoves.Count; i++)
            {
                Move move = pseudoMoves[i];
                if (IsMoveLegal(board, move, moverColor))
                {
                    legalMoves.Add(move);
                }
            }

            return legalMoves;
        }

        public static List<Move> GenerateMovesForColor(Board board, PieceColor color)
        {
            if (board is null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            var allLegal = new List<Move>(64);

            for (int file = 0; file < Board.Size; file++)
            {
                for (int rank = 0; rank < Board.Size; rank++)
                {
                    var square = new Square(file, rank);
                    Piece? piece = board.GetPiece(square);
                    if (!piece.HasValue || piece.Value.Color != color)
                    {
                        continue;
                    }

                    allLegal.AddRange(GenerateMoves(board, square));
                }
            }

            return allLegal;
        }

        public static bool IsCheckmate(Board board, PieceColor color)
        {
            return AttackDetector.IsInCheck(board, color)
                && GenerateMovesForColor(board, color).Count == 0;
        }

        public static bool IsStalemate(Board board, PieceColor color)
        {
            return !AttackDetector.IsInCheck(board, color)
                && GenerateMovesForColor(board, color).Count == 0;
        }

        private static bool IsMoveLegal(Board board, Move move, PieceColor moverColor)
        {
            Board simulated = board.Clone();

            Piece? movingPiece = simulated.GetPiece(move.From);
            if (!movingPiece.HasValue)
            {
                return false;
            }

            if (!simulated.MovePiece(move.From, move.To))
            {
                return false;
            }

            if (move.IsPromotion && move.Promotion.HasValue)
            {
                simulated.SetPiece(move.To, new Piece(move.Promotion.Value, moverColor));
            }

            return !AttackDetector.IsInCheck(simulated, moverColor);
        }
    }
}