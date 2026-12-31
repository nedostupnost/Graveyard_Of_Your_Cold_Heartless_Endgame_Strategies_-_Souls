using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class KingMoveGeneratorTests
    {
        [Test]
        public void CenterKing_OnEmptyBoard_GeneratesEightMoves()
        {
            var board = new Board();
            var e4 = new Square(4, 3);
            board.SetPiece(e4, new Piece(PieceType.King, PieceColor.White));

            List<Move> moves = KingMoveGenerator.GeneratePseudoLegalMoves(board, e4);

            Assert.AreEqual(8, moves.Count);
            Assert.IsTrue(moves.All(m => m.From == e4 && !m.IsPromotion));
        }

        [Test]
        public void CornerKing_GeneratesThreeMoves()
        {
            var board = new Board();
            var a1 = new Square(0, 0);
            board.SetPiece(a1, new Piece(PieceType.King, PieceColor.Black));

            List<Move> moves = KingMoveGenerator.GeneratePseudoLegalMoves(board, a1);

            Square[] expected =
            {
                new Square(0, 1),
                new Square(1, 0),
                new Square(1, 1)
            };

            CollectionAssert.AreEquivalent(expected, moves.Select(m => m.To).ToArray());
        }

        [Test]
        public void FriendlyBlocks_EnemyCanBeCaptured()
        {
            var board = new Board();
            var e4 = new Square(4, 3);
            board.SetPiece(e4, new Piece(PieceType.King, PieceColor.White));
            board.SetPiece(new Square(4, 4), new Piece(PieceType.Pawn, PieceColor.White));
            board.SetPiece(new Square(5, 4), new Piece(PieceType.Pawn, PieceColor.Black));

            List<Move> moves = KingMoveGenerator.GeneratePseudoLegalMoves(board, e4);

            Assert.IsFalse(moves.Any(m => m.To == new Square(4, 4)));
            Assert.IsTrue(moves.Any(m => m.To == new Square(5, 4)));
            Assert.AreEqual(7, moves.Count);
        }

        [Test]
        public void InvalidInputs_ThrowExpectedExceptions()
        {
            var board = new Board();
            Assert.Throws<ArgumentNullException>(() =>
                KingMoveGenerator.GeneratePseudoLegalMoves(null!, new Square(0, 0)));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                KingMoveGenerator.GeneratePseudoLegalMoves(board, new Square(-1, 0)));
        }
    }
}