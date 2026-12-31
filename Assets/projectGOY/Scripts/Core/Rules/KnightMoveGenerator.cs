using System;
using System.Collections.Generic;

namespace Chess.Core
{
    public static class KnightMoveGenerator
    {
        private static readonly(int DeltaFile, int DeltaRank)[] KnightOffsets =
        {
            (-2, -1), (-2, 1), (-1, -2), (-1, 2),
            (1, -2), (1, 2), (2, -1), (2, 1)
        };

        public static List<Move> GeneratePseudoLegalMoves(IBoardView board, Square origin)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (!board.Contains(origin))
            {
                throw new ArgumentOutOfRangeException(nameof(origin), $"Square {origin} is ouside the board bounds");
            }

            var moves = new List<Move>(KnightOffsets.Length);

            Piece? originPiece = board.GetPiece(origin);
            if (!originPiece.HasValue || originPiece.Value.Type != PieceType.Knight)
            {
                return moves;
            }

            PieceColor knightColor = originPiece.Value.Color;

            for (int i = 0; i < KnightOffsets.Length; i++)
            {
                (int df, int dr) = KnightOffsets[i];
                Square target = origin.Offset(df, dr);

                if (!board.Contains(target))
                {
                    continue;
                }

                Piece? occupant = board.GetPiece(target);
                if (!occupant.HasValue || occupant.Value.Color != knightColor)
                {
                    moves.Add(new Move(origin, target));
                }
            }

            return moves;
        }
    }
}