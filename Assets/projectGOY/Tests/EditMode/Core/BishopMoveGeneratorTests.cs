using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class BishopMoveGeneratorTests
    {
        [Test]
        public void CenterBishop_OnEmptyBoard_GeneratesThirteenMoves()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            board.SetPiece(d4, new Piece(PieceType.Bishop, PieceColor.White));

            List<Move> moves = BishopMoveGenerator.GeneratePseudoLegalMoves(board, d4);

            Assert.AreEqual(13, moves.Count);
            Assert.IsTrue(moves.All(m => m.From == d4 && !m.IsPromotion));
        }

        [Test]
        public void FriendlyPiece_BlocksDiagonalAndCannotBeCaptured()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            var f6 = new Square(5, 5);

            board.SetPiece(d4, new Piece(PieceType.Bishop, PieceColor.White));
            board.SetPiece(f6, new Piece(PieceType.Pawn, PieceColor.White));

            List<Move> moves = BishopMoveGenerator.GeneratePseudoLegalMoves(board, d4);

            Assert.IsTrue(moves.Any(m => m.To == new Square(4, 4)));
            Assert.IsFalse(moves.Any(m => m.To == f6));
            Assert.IsFalse(moves.Any(m => m.To == new Square(6, 6)));
            Assert.IsFalse(moves.Any(m => m.To == new Square(7, 7)));
            Assert.AreEqual(10, moves.Count);
        }

        [Test]
        public void EnemyPiece_CanBeCaptured_AndStopsDiagonal()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            var b2 = new Square(1, 1);

            board.SetPiece(d4, new Piece(PieceType.Bishop, PieceColor.White));
            board.SetPiece(b2, new Piece(PieceType.Knight, PieceColor.Black));

            List<Move> moves = BishopMoveGenerator.GeneratePseudoLegalMoves(board, d4);

            Assert.IsTrue(moves.Any(m => m.To == new Square(2, 2)));
            Assert.IsTrue(moves.Any(m => m.To == b2));
            Assert.IsFalse(moves.Any(m => m.To == new Square(0, 0)));
            Assert.AreEqual(12, moves.Count);
        }

        [Test]
        public void EmptyOrNonBishopSquare_ReturnsEmptyList()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            var a1 = new Square(0, 0);
            board.SetPiece(a1, new Piece(PieceType.Rook, PieceColor.White));

            Assert.IsEmpty(BishopMoveGenerator.GeneratePseudoLegalMoves(board, d4));
            Assert.IsEmpty(BishopMoveGenerator.GeneratePseudoLegalMoves(board, a1));
        }

        [Test]
        public void InvalidInputs_ThrowExpectedExceptions()
        {
            var board = new Board();
            var valid = new Square(0, 0);
            var invalid = new Square(-1, 0);

            Assert.Throws<ArgumentNullException>(() =>
                BishopMoveGenerator.GeneratePseudoLegalMoves(null!, valid));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                BishopMoveGenerator.GeneratePseudoLegalMoves(board, invalid));
        }
    }
}