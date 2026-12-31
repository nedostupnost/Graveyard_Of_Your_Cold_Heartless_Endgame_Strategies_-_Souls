using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class QueenMoveGeneratorTests
    {
        [Test]
        public void CenterQueen_OnEmptyBoard_GeneratesTwentySevenMoves()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            board.SetPiece(d4, new Piece(PieceType.Queen, PieceColor.White));

            List<Move> moves = QueenMoveGenerator.GeneratePseudoLegalMoves(board, d4);

            Assert.AreEqual(27, moves.Count);
            Assert.IsTrue(moves.All(m => m.From == d4 && !m.IsPromotion));
        }

        [Test]
        public void FriendlyAndEnemyPieces_BlockAndAllowCaptureOnRays()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            var d6 = new Square(3, 5);
            var g4 = new Square(6, 3);

            board.SetPiece(d4, new Piece(PieceType.Queen, PieceColor.White));
            board.SetPiece(d6, new Piece(PieceType.Pawn, PieceColor.White));
            board.SetPiece(g4, new Piece(PieceType.Bishop, PieceColor.Black));

            List<Move> moves = QueenMoveGenerator.GeneratePseudoLegalMoves(board, d4);

            Assert.IsFalse(moves.Any(m => m.To == d6));
            Assert.IsFalse(moves.Any(m => m.To == new Square(3, 7)));
            Assert.IsTrue(moves.Any(m => m.To == g4));
            Assert.IsFalse(moves.Any(m => m.To == new Square(7, 3)));
            Assert.AreEqual(23, moves.Count);
        }

        [Test]
        public void EmptyOrNonQueenSquare_ReturnsEmptyList()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            var a1 = new Square(0, 0);
            board.SetPiece(a1, new Piece(PieceType.King, PieceColor.White));

            Assert.IsEmpty(QueenMoveGenerator.GeneratePseudoLegalMoves(board, d4));
            Assert.IsEmpty(QueenMoveGenerator.GeneratePseudoLegalMoves(board, a1));
        }

        [Test]
        public void InvalidInputs_ThrowExpectedExceptions()
        {
            var board = new Board();
            var valid = new Square(0, 0);
            var invalid = new Square(-1, 0);

            Assert.Throws<ArgumentNullException>(() =>
                QueenMoveGenerator.GeneratePseudoLegalMoves(null!, valid));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                QueenMoveGenerator.GeneratePseudoLegalMoves(board, invalid));
        }
    }
}