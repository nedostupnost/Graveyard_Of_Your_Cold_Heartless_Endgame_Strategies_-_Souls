namespace Chess.Core
{
    public interface IBoardView
    {
        int Size { get; }
        bool Contains(Square square);
        Piece? GetPiece(Square square);
    }
}
