using System;

namespace Chess.Core
{
    public static class AttackDetector
    {
        private static readonly (int df, int dr)[] KnightOffsets =
        {
            (-2, -1), (-2, 1), (-1, -2), (-1, 2),
            (1, -2),  (1, 2),  (2, -1),  (2, 1)
        };

        private static readonly (int df, int dr)[] KingOffsets =
        {
            (-1, -1), (-1, 0), (-1, 1),
            (0, -1),           (0, 1),
            (1, -1),  (1, 0),  (1, 1)
        };

        private static readonly (int df, int dr)[] OrthogonalDirs =
        {
            (-1, 0), (1, 0), (0, -1), (0, 1)
        };

        private static readonly (int df, int dr)[] DiagonalDirs =
        {
            (-1, -1), (-1, 1), (1, -1), (1, 1)
        };

        public static bool IsSquareAttacked(IBoardView board, Square target, PieceColor byColor)
        {
            if (board is null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (!board.Contains(target))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(target),
                    $"Square {target} is outside the board bounds."
                );
            }

            int pawnRank = target.Rank - byColor.PawnDirection();
            int[] pawnFiles = { target.File - 1, target.File + 1 };
            for (int i = 0; i < pawnFiles.Length; i++)
            {
                var pawnSquare = new Square(pawnFiles[i], pawnRank);
                if (!board.Contains(pawnSquare))
                {
                    continue;
                }

                Piece? piece = board.GetPiece(pawnSquare);
                if (piece.HasValue && piece.Value.Color == byColor && piece.Value.Type == PieceType.Pawn)
                {
                    return true;
                }
            }

            for (int i = 0; i < KnightOffsets.Length; i++)
            {
                (int df, int dr) = KnightOffsets[i];
                Square s = target.Offset(df, dr);
                if (!board.Contains(s))
                {
                    continue;
                }

                Piece? piece = board.GetPiece(s);
                if (piece.HasValue && piece.Value.Color == byColor && piece.Value.Type == PieceType.Knight)
                {
                    return true;
                }
            }

            for (int i = 0; i < KingOffsets.Length; i++)
            {
                (int df, int dr) = KingOffsets[i];
                Square s = target.Offset(df, dr);
                if (!board.Contains(s))
                {
                    continue;
                }

                Piece? piece = board.GetPiece(s);
                if (piece.HasValue && piece.Value.Color == byColor && piece.Value.Type == PieceType.King)
                {
                    return true;
                }
            }

            if (IsAttackedByRay(board, target, byColor, OrthogonalDirs, PieceType.Rook))
            {
                return true;
            }

            if (IsAttackedByRay(board, target, byColor, DiagonalDirs, PieceType.Bishop))
            {
                return true;
            }

            return false;
        }

        public static bool IsInCheck(IBoardView board, PieceColor kingColor)
        {
            if (board is null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            for (int file = 0; file < board.Size; file++)
            {
                for (int rank = 0; rank < board.Size; rank++)
                {
                    var square = new Square(file, rank);
                    Piece? piece = board.GetPiece(square);
                    if (piece.HasValue && piece.Value.Color == kingColor && piece.Value.Type == PieceType.King)
                    {
                        return IsSquareAttacked(board, square, kingColor.Opposite());
                    }
                }
            }

            return false;
        }

        private static bool IsAttackedByRay(
            IBoardView board,
            Square target,
            PieceColor byColor,
            (int df, int dr)[] directions,
            PieceType straightPiece)
        {
            for (int i = 0; i < directions.Length; i++)
            {
                (int df, int dr) = directions[i];
                Square current = target;

                while (true)
                {
                    current = current.Offset(df, dr);
                    if (!board.Contains(current))
                    {
                        break;
                    }

                    Piece? occupant = board.GetPiece(current);
                    if (!occupant.HasValue)
                    {
                        continue;
                    }

                    if (occupant.Value.Color == byColor &&
                        (occupant.Value.Type == straightPiece || occupant.Value.Type == PieceType.Queen))
                    {
                        return true;
                    }
                    
                    break;
                }
            }

            return false;
        }
    }
}