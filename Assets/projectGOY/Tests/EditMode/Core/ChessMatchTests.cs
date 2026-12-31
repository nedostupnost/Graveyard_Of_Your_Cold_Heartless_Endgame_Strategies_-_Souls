using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class ChessMatchTests
    {
        [Test]
        public void DefaultMatch_StartsWithWhiteInProgress_AndSwitchesTurnOnLegalMove()
        {
            var match = new ChessMatch();

            Assert.AreEqual(PieceColor.White, match.SideToMove);
            Assert.AreEqual(MatchStatus.InProgress, match.Status);
            Assert.AreEqual(0, match.MoveHistory.Count);

            var e2e4 = new Move(new Square(4, 1), new Square(4, 3));
            Assert.IsTrue(match.TryMakeMove(e2e4));

            Assert.AreEqual(PieceColor.Black, match.SideToMove);
            Assert.AreEqual(1, match.MoveHistory.Count);
            Assert.IsNull(match.BoardView.GetPiece(new Square(4, 1)));
            Assert.AreEqual(PieceType.Pawn, match.BoardView.GetPiece(new Square(4, 3))?.Type);
        }

        [Test]
        public void TryMakeMove_RejectsWrongColorAndIllegalMoves()
        {
            var match = new ChessMatch();

            Assert.IsFalse(match.TryMakeMove(new Move(new Square(4, 6), new Square(4, 4))));
            Assert.IsFalse(match.TryMakeMove(new Move(new Square(4, 1), new Square(4, 4))));
            Assert.AreEqual(PieceColor.White, match.SideToMove);
            Assert.AreEqual(0, match.MoveHistory.Count);
        }

        [Test]
        public void PromotionMove_ReplacesPawnWithSelectedPiece()
        {
            var board = new Board();
            board.SetPiece(new Square(4, 0), new Piece(PieceType.King, PieceColor.White));
            board.SetPiece(new Square(0, 7), new Piece(PieceType.King, PieceColor.Black));
            board.SetPiece(new Square(4, 6), new Piece(PieceType.Pawn, PieceColor.White));

            var match = new ChessMatch(board, PieceColor.White);
            var promo = new Move(new Square(4, 6), new Square(4, 7), PieceType.Queen);

            Assert.IsTrue(match.TryMakeMove(promo));
            Piece? promoted = match.BoardView.GetPiece(new Square(4, 7));
            Assert.IsTrue(promoted.HasValue);
            Assert.AreEqual(PieceType.Queen, promoted.Value.Type);
            Assert.AreEqual(PieceColor.White, promoted.Value.Color);
        }

        [Test]
        public void Checkmate_EndsMatchAndBlocksFurtherMoves()
        {
            var board = new Board();
            board.SetPiece(new Square(7, 0), new Piece(PieceType.King, PieceColor.White));
            board.SetPiece(new Square(6, 1), new Piece(PieceType.Pawn, PieceColor.White));
            board.SetPiece(new Square(7, 1), new Piece(PieceType.Pawn, PieceColor.White));
            board.SetPiece(new Square(0, 1), new Piece(PieceType.Rook, PieceColor.Black));

            var match = new ChessMatch(board, PieceColor.Black);
            Assert.IsTrue(match.TryMakeMove(new Move(new Square(0, 1), new Square(0, 0))));

            Assert.AreEqual(MatchStatus.Checkmate, match.Status);
            Assert.IsFalse(match.TryMakeMove(new Move(new Square(7, 0), new Square(6, 0))));
        }
    }
}