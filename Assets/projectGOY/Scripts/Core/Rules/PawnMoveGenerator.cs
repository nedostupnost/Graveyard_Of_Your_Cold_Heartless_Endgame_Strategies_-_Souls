using System;
using System.Collections.Generic;

namespace Chess.Core
{
    public static class PawnMoveGenerator
    {
        private static readonly PieceType[] PromotionPieces =
        {
            PieceType.Queen,
            PieceType.Rook,
            PieceType.Bishop,
            PieceType.Knight
        };

        public static List<Move> GeneratePseudoLegalMoves(IBoardView board, Square origin)
        {
            if (board is null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (!board.Contains(origin))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(origin),
                    $"Square {origin} is outside the board bounds."
                );
            }

            var moves = new List<Move>(8);

            Piece? originPiece = board.GetPiece(origin);
            if (!originPiece.HasValue || originPiece.Value.Type != PieceType.Pawn)
            {
                return moves;
            }

            PieceColor color = originPiece.Value.Color;
            int dir = color.PawnDirection();
            int startRank = color == PieceColor.White ? 1 : 6;
            int promotionRank = color == PieceColor.White ? 7 : 0;

            Square oneStep = origin.Offset(0, dir);
            if (board.Contains(oneStep) && !board.GetPiece(oneStep).HasValue)
            {
                AddMoveOrPromotions(origin, oneStep, promotionRank, moves);

                if (origin.Rank == startRank)
                {
                    Square twoSteps = origin.Offset(0, dir * 2);
                    if (board.Contains(twoSteps) && !board.GetPiece(twoSteps).HasValue)
                    {
                        moves.Add(new Move(origin, twoSteps));
                    }
                }
            }

            int[] captureFiles = { -1, 1 };
            for (int i = 0; i < captureFiles.Length; i++)
            {
                Square captureTarget = origin.Offset(captureFiles[i], dir);
                if (!board.Contains(captureTarget))
                {
                    continue;
                }

                Piece? occupant = board.GetPiece(captureTarget);
                if (occupant.HasValue && occupant.Value.Color != color)
                {
                    AddMoveOrPromotions(origin, captureTarget, promotionRank, moves);
                }
            }

            return moves;
        }

        private static void AddMoveOrPromotions(
            Square from,
            Square to,
            int promotionRank,
            List<Move> moves)
        {
            if (to.Rank != promotionRank)
            {
                moves.Add(new Move(from, to));
                return;
            }

            for (int i = 0; i < PromotionPieces.Length; i++)
            {
                moves.Add(new Move(from, to, PromotionPieces[i]));
            }
        }
    }
}