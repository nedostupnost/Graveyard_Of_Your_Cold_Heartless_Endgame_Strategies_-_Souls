using System;
using System.Collections.Generic;

namespace Chess.Core
{
    public static class QueenMoveGenerator
    {
        private static readonly (int DeltaFile, int DeltaRank)[] AllDirections =
        {
            (-1, 0), (1, 0), (0, -1), (0, 1),
            (-1, -1), (-1, 1), (1, -1), (1, 1)
        };

        public static List<Move> GeneratePseudoLegalMoves(IBoardView board, Square origin)
        {
            if (board is null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (!board.Contains(origin))
            {
                throw new ArgumentOutOfRangeException(nameof(origin), $"Square {origin} is outside the board bounds");
            }

            var moves = new List<Move>(27);

            Piece? originPiece = board.GetPiece(origin);
            if (!originPiece.HasValue || originPiece.Value.Type != PieceType.Queen)
            {
                return moves;
            }

            RayMoveGenerator.CollectRays
            (
                board,
                origin,
                originPiece.Value.Color,
                AllDirections,
                moves
            );

            return moves;
        }
    }
}