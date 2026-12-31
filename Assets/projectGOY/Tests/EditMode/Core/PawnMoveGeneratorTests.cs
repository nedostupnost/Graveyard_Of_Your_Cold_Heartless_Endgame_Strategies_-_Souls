using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class PawnMoveGeneratorTests
    {
        [Test]
        public void WhitePawn_OnStartingRank_CanMoveOneOrTwoSquares()
        {
            var board = new Board();
            var e2 = new Square(4, 1);
            board.SetPiece(e2, new Piece(PieceType.Pawn, PieceColor.White));

            List<Move> moves = PawnMoveGenerator.GeneratePseudoLegalMoves(board, e2);

            Square[] expected = { new Square(4, 2), new Square(4, 3) };
            CollectionAssert.AreEquivalent(expected, moves.Select(m => m.To).ToArray());
        }

        [Test]
        public void WhitePawn_BlockedAhead_CannotMoveOrDoubleStep()
        {
            var board = new Board();
            var e2 = new Square(4, 1);
            board.SetPiece(e2, new Piece(PieceType.Pawn, PieceColor.White));
            board.SetPiece(new Square(4, 2), new Piece(PieceType.Pawn, PieceColor.Black));

            List<Move> moves = PawnMoveGenerator.GeneratePseudoLegalMoves(board, e2);

            Assert.IsEmpty(moves);
        }

        [Test]
        public void Pawn_CapturesOnlyEnemiesDiagonally()
        {
            var board = new Board();
            var d4 = new Square(3, 3);
            board.SetPiece(d4, new Piece(PieceType.Pawn, PieceColor.White));
            board.SetPiece(new Square(2, 4), new Piece(PieceType.Pawn, PieceColor.Black));
            board.SetPiece(new Square(4, 4), new Piece(PieceType.Pawn, PieceColor.White));

            List<Move> moves = PawnMoveGenerator.GeneratePseudoLegalMoves(board, d4);

            Assert.IsTrue(moves.Any(m => m.To == new Square(3, 4)));
            Assert.IsTrue(moves.Any(m => m.To == new Square(2, 4)));
            Assert.IsFalse(moves.Any(m => m.To == new Square(4, 4)));
            Assert.AreEqual(2, moves.Count);
        }

        [Test]
        public void WhitePawn_OnSeventhRank_GeneratesFourPromotions()
        {
            var board = new Board();
            var e7 = new Square(4, 6);
            board.SetPiece(e7, new Piece(PieceType.Pawn, PieceColor.White));

            List<Move> moves = PawnMoveGenerator.GeneratePseudoLegalMoves(board, e7);

            Assert.AreEqual(4, moves.Count);
            Assert.IsTrue(moves.All(m => m.From == e7 && m.To == new Square(4, 7) && m.IsPromotion));
        }

        [Test]
        public void BlackPawn_MovesDownward_AndPromotesOnRankZero()
        {
            var board = new Board();
            var a2 = new Square(0, 1);
            board.SetPiece(a2, new Piece(PieceType.Pawn, PieceColor.Black));

            List<Move> moves = PawnMoveGenerator.GeneratePseudoLegalMoves(board, a2);

            Assert.AreEqual(4, moves.Count);
            Assert.IsTrue(moves.All(m => m.To == new Square(0, 0) && m.IsPromotion));
        }

        [Test]
        public void InvalidInputs_ThrowExpectedExceptions()
        {
            var board = new Board();
            Assert.Throws<ArgumentNullException>(() =>
                PawnMoveGenerator.GeneratePseudoLegalMoves(null!, new Square(0, 0)));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                PawnMoveGenerator.GeneratePseudoLegalMoves(board, new Square(0, 8)));
        }
    }
}