using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class RookMoveGeneratorTests
    {
        [Test]
        public void CenterRook_OnEmptyBoard_GeneratesFourteenMoves()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            board.SetPiece(d4, new Piece(PieceType.Rook, PieceColor.White));

            List<Move> moves = RookMoveGenerator.GeneratePseudoLegalMoves(board, d4);

            Assert.AreEqual(14, moves.Count);
            Assert.IsTrue(moves.All(m => m.From == d4 && !m.IsPromotion));
        }

        [Test]
        public void FriendlyPiece_BlocksRayAndCannotBeCaptured()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            var d6 = new Square(3, 5);

            board.SetPiece(d4, new Piece(PieceType.Rook, PieceColor.White));
            board.SetPiece(d6, new Piece(PieceType.Pawn, PieceColor.White));

            List<Move> moves = RookMoveGenerator.GeneratePseudoLegalMoves(board, d4);

            Assert.IsTrue(moves.Any(m => m.To == new Square(3, 4)));
            Assert.IsFalse(moves.Any(m => m.To == d6));
            Assert.IsFalse(moves.Any(m => m.To == new Square(3, 7)));
            Assert.AreEqual(11, moves.Count);
        }

        [Test]
        public void EnemyPiece_CanBeCaptured_AndStopsRay()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            var g4 = new Square(6, 3);

            board.SetPiece(d4, new Piece(PieceType.Rook, PieceColor.White));
            board.SetPiece(g4, new Piece(PieceType.Knight, PieceColor.Black));

            List<Move> moves = RookMoveGenerator.GeneratePseudoLegalMoves(board, d4);

            Assert.IsTrue(moves.Any(m => m.To == new Square(4, 3)));
            Assert.IsTrue(moves.Any(m => m.To == new Square(5, 3)));
            Assert.IsTrue(moves.Any(m => m.To == g4));
            Assert.IsFalse(moves.Any(m => m.To == new Square(7, 3)));
            Assert.AreEqual(13, moves.Count);
        }

        [Test]
        public void EmptyOrNonRookSquare_ReturnsEmptyList()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            var a1 = new Square(0, 0);
            board.SetPiece(a1, new Piece(PieceType.Knight, PieceColor.White));

            Assert.IsEmpty(RookMoveGenerator.GeneratePseudoLegalMoves(board, d4));
            Assert.IsEmpty(RookMoveGenerator.GeneratePseudoLegalMoves(board, a1));
        }

        [Test]
        public void InvalidInputs_ThrowExpectedExceptions()
        {
            var board = new Board();
            var valid = new Square(0, 0);
            var invalid = new Square(-1, 0);

            Assert.Throws<ArgumentNullException>(() =>
                RookMoveGenerator.GeneratePseudoLegalMoves(null!, valid));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                RookMoveGenerator.GeneratePseudoLegalMoves(board, invalid));
        }
    }
}