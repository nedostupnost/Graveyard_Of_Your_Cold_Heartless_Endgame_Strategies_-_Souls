using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class LegalMoveGeneratorTests
    {
        [Test]
        public void PinnedRook_CanOnlyMoveAlongPinLine()
        {
            var board = new Board();
            var kingSq = new Square(4, 0);
            var rookSq = new Square(4, 3);
            var enemyRookSq = new Square(4, 7);

            board.SetPiece(kingSq, new Piece(PieceType.King, PieceColor.White));
            board.SetPiece(rookSq, new Piece(PieceType.Rook, PieceColor.White));
            board.SetPiece(enemyRookSq, new Piece(PieceType.Rook, PieceColor.Black));

            List<Move> moves = LegalMoveGenerator.GenerateMoves(board, rookSq);

            Assert.IsFalse(moves.Any(m => m.To == new Square(3, 3)));
            Assert.IsFalse(moves.Any(m => m.To == new Square(5, 3)));
            Assert.IsTrue(moves.Any(m => m.To == enemyRookSq));
        }

        [Test]
        public void King_CannotStepIntoAttackedSquare()
        {
            var board = new Board();
            var kingSq = new Square(4, 0);
            board.SetPiece(kingSq, new Piece(PieceType.King, PieceColor.White));
            board.SetPiece(new Square(3, 7), new Piece(PieceType.Rook, PieceColor.Black));

            List<Move> moves = LegalMoveGenerator.GenerateMoves(board, kingSq);

            Assert.IsFalse(moves.Any(m => m.To == new Square(3, 0)));
            Assert.IsFalse(moves.Any(m => m.To == new Square(3, 1)));
        }

        [Test]
        public void BackRankMate_DetectedAsCheckmate()
        {
            var board = new Board();
            board.SetPiece(new Square(7, 0), new Piece(PieceType.King, PieceColor.White));
            board.SetPiece(new Square(6, 1), new Piece(PieceType.Pawn, PieceColor.White));
            board.SetPiece(new Square(7, 1), new Piece(PieceType.Pawn, PieceColor.White));
            board.SetPiece(new Square(0, 0), new Piece(PieceType.Rook, PieceColor.Black));

            Assert.IsTrue(LegalMoveGenerator.IsCheckmate(board, PieceColor.White));
            Assert.IsFalse(LegalMoveGenerator.IsStalemate(board, PieceColor.White));
        }

        [Test]
        public void Stalemate_DetectedWithoutCheck()
        {
            var board = new Board();
            board.SetPiece(new Square(0, 0), new Piece(PieceType.King, PieceColor.White));
            board.SetPiece(new Square(1, 2), new Piece(PieceType.Queen, PieceColor.Black));
            board.SetPiece(new Square(2, 1), new Piece(PieceType.King, PieceColor.Black));

            Assert.IsFalse(AttackDetector.IsInCheck(board, PieceColor.White));
            Assert.IsTrue(LegalMoveGenerator.IsStalemate(board, PieceColor.White));
            Assert.IsFalse(LegalMoveGenerator.IsCheckmate(board, PieceColor.White));
        }
    }
}