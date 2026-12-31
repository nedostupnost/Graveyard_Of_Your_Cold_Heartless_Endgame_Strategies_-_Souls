using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class KnightMoveGeneratorTests
    {
        [Test]
        public void CenterKnight_OnEmptyBoard_GeneratesEightMoves()
        {
            var board = new Board();
            var e4 = new Square(4, 3);
            board.SetPiece(e4, new Piece(PieceType.Knight, PieceColor.White));

            List<Move> moves = KnightMoveGenerator.GeneratePseudoLegalMoves(board, e4);

            Assert.AreEqual(8, moves.Count);
            Assert.IsTrue(moves.All(m => m.From == e4 && !m.IsPromotion));

            Square[] expectedTargets =
            {
                new Square(2, 2),
                new Square(2, 4),
                new Square(3, 1),
                new Square(3, 5),
                new Square(5, 1),
                new Square(5, 5),
                new Square(6, 2),
                new Square(6, 4)
            };

            CollectionAssert.AreEquivalent(expectedTargets, moves.Select(m => m.To).ToArray());
        }

        [Test]
        public void CornerKnight_OnEmptyBoard_GeneratesTwoMoves()
        {
            var board = new Board();
            var a1 = new Square(0, 0);
            board.SetPiece(a1, new Piece(PieceType.Knight, PieceColor.Black));

            List<Move> moves = KnightMoveGenerator.GeneratePseudoLegalMoves(board, a1);

            Square[] expectedTargets =
            {
                new Square(1, 2),
                new Square(2, 1)
            };

            CollectionAssert.AreEquivalent(expectedTargets, moves.Select(m => m.To).ToArray());
        }

        [Test]
        public void FriendlyPiecesBlock_EnemyPiecesCanBeCaptured()
        {
            var board = new Board();
            var e4 = new Square(4, 3);
            var f6 = new Square(5, 5);
            var d6 = new Square(3, 5);

            board.SetPiece(e4, new Piece(PieceType.Knight, PieceColor.White));
            board.SetPiece(f6, new Piece(PieceType.Pawn, PieceColor.White));
            board.SetPiece(d6, new Piece(PieceType.Rook, PieceColor.Black));

            List<Move> moves = KnightMoveGenerator.GeneratePseudoLegalMoves(board, e4);

            Assert.IsFalse(moves.Any(m => m.To == f6));
            Assert.IsTrue(moves.Any(m => m.To == d6));
            Assert.AreEqual(7, moves.Count);
        }

        [Test]
        public void EmptyOrNonKnightSquare_ReturnsEmptyList()
        {
            var board = new Board();
            var e4 = new Square(4, 3);
            var a1 = new Square(0, 0);
            board.SetPiece(a1, new Piece(PieceType.Rook, PieceColor.White));

            Assert.IsEmpty(KnightMoveGenerator.GeneratePseudoLegalMoves(board, e4));
            Assert.IsEmpty(KnightMoveGenerator.GeneratePseudoLegalMoves(board, a1));
        }

        [Test]
        public void InvalidInputs_ThrowExpectedExceptions()
        {
            var board = new Board();
            var valid = new Square(0, 0);
            var invalid = new Square(-1, 0);

            Assert.Throws<ArgumentNullException>(() =>
                KnightMoveGenerator.GeneratePseudoLegalMoves(null!, valid));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                KnightMoveGenerator.GeneratePseudoLegalMoves(board, invalid));
        }
    }
}