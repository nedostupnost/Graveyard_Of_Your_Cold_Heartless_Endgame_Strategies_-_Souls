using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class AttackDetectorTests
    {
        [Test]
        public void PawnAttack_DetectsDiagonalThreat_NotForward()
        {
            var board = new Board();
            var target = new Square(4, 3); // e4
            board.SetPiece(new Square(3, 4), new Piece(PieceType.Pawn, PieceColor.Black)); // d5 бьёт e4

            Assert.IsTrue(AttackDetector.IsSquareAttacked(board, target, PieceColor.Black));

            board.Clear();
            board.SetPiece(new Square(4, 4), new Piece(PieceType.Pawn, PieceColor.Black)); // e5 НЕ бьёт e4
            Assert.IsFalse(AttackDetector.IsSquareAttacked(board, target, PieceColor.Black));
        }

        [Test]
        public void RayAttack_BlockedByInterveningPiece()
        {
            var board = new Board();
            var kingSquare = new Square(4, 0); // e1
            board.SetPiece(kingSquare, new Piece(PieceType.King, PieceColor.White));
            board.SetPiece(new Square(4, 7), new Piece(PieceType.Rook, PieceColor.Black)); // e8

            Assert.IsTrue(AttackDetector.IsInCheck(board, PieceColor.White));

            // Ставим щит на e4
            board.SetPiece(new Square(4, 3), new Piece(PieceType.Pawn, PieceColor.White));
            Assert.IsFalse(AttackDetector.IsInCheck(board, PieceColor.White));
        }

        [Test]
        public void KnightAttack_DetectsCheck()
        {
            var board = new Board();
            board.SetPiece(new Square(4, 0), new Piece(PieceType.King, PieceColor.White)); // e1
            board.SetPiece(new Square(3, 2), new Piece(PieceType.Knight, PieceColor.Black)); // d3

            Assert.IsTrue(AttackDetector.IsInCheck(board, PieceColor.White));
        }
    }
}