using System;
using System.Collections.Generic;

namespace Chess.Core
{
    public static class RookMoveGenerator
    {
        private static readonly(int DeltaFile, int DeltaRank)[] RayDirections =
        {
            (-1, 0),
            (1, 0),
            (0, -1),
            (0, 1)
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

            var moves = new List<Move>(14);

            Piece? originPiece = board.GetPiece(origin);
            if (!originPiece.HasValue || originPiece.Value.Type != PieceType.Rook)
            {
                return moves;
            }

            PieceColor rookColor = originPiece.Value.Color;

            RayMoveGenerator.CollectRays
            (
                board,
                origin,
                rookColor,
                RayDirections,
                moves
            );

            return moves;
        }
    }
}