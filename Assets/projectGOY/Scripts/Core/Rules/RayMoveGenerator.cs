using System.Collections.Generic;

namespace Chess.Core
{
    internal static class RayMoveGenerator
    {
        public static void CollectRays
        (
            IBoardView board,
            Square origin,
            PieceColor pieceColor,
            (int DeltaFile, int DeltaRank)[] directions,
            List<Move> moves
        )
        {
            for (int i = 0; i < directions.Length; i++)
            {
                (int df, int dr) = directions[i];
                Square current = origin;

                while(true)
                {
                    current = current.Offset(df, dr);
                    if (!board.Contains(current))
                    {
                        break;
                    }

                    Piece? occupant = board.GetPiece(current);
                    if (!occupant.HasValue)
                    {
                        moves.Add(new Move(origin, current));
                        continue;
                    }

                    if (occupant.Value.Color != pieceColor)
                    {
                        moves.Add(new Move(origin, current));
                    }

                    break;
                }
            }
        }
    }
}