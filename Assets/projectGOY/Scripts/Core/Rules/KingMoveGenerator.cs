using System;
using System.Collections.Generic;

namespace Chess.Core
{
    public static class KingMoveGenerator
    {
        private static readonly (int DeltaFile, int DeltaRank)[] KingOffsets =
        {
            (-1, -1), (-1, 0), (-1, 1),
            (0, -1), (0, 1), (1, -1),
            (1, 0), (1, 1)
        };

        public static List<Move> GeneratePseudoLegalMoves(IBoardView board, Square origin)
        {
            if (board is null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (!board.Contains(origin))
            {
                throw new ArgumentOutOfRangeException(nameof(origin),
                $"Square {origin} is outside the board bounds");
            }

            var moves = new List<Move>(KingOffsets.Length);

            Piece? originPiece = board.GetPiece(origin);
            if (!originPiece.HasValue || originPiece.Value.Type != PieceType.King)
            {
                return moves;
            }

            PieceColor kingColor = originPiece.Value.Color;

            for (int i = 0; i < KingOffsets.Length; i++)
            {
                (int df, int dr) = KingOffsets[i];
                Square target = origin.Offset(df, dr);

                if (!board.Contains(target))
                {
                    continue;
                }

                Piece? occupant = board.GetPiece(target);
                if (!occupant.HasValue || occupant.Value.Color != kingColor)
                {
                    moves.Add(new Move(origin, target));
                }
            }
            
            return moves;
        }
    }
}