using System.Drawing;
using System.Threading;

namespace Chess.Core
{
    public static class PieceColorExtensions
    {
        public static PieceColor Opposite(this PieceColor color)
        {
            return color == PieceColor.White ? PieceColor.Black : PieceColor.White;
        }

        public static int PawnDirection(this PieceColor color)
        {
            return color == PieceColor.White ? 1 : -1;
        }
    }
}
