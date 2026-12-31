using System.Collections.Generic;
using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class PseudoLegalMoveGeneratorTests
    {
        [Test]
        public void GenerateMoves_DispatchesAllPieceTypes()
        {
            var board = new Board();
            var knightSq = new Square(1, 0);
            board.SetPiece(knightSq, new Piece(PieceType.Knight, PieceColor.White));

            List<Move> moves = PseudoLegalMoveGenerator.GenerateMoves(board, knightSq);
            Assert.AreEqual(3, moves.Count);
        }

        [Test]
        public void GenerateMovesForColor_AggregatesMoves()
        {
            var board = new Board();
            board.SetPiece(new Square(0, 0), new Piece(PieceType.Rook, PieceColor.White));
            board.SetPiece(new Square(7, 7), new Piece(PieceType.King, PieceColor.Black));

            Assert.AreEqual(14, PseudoLegalMoveGenerator.GenerateMovesForColor(board, PieceColor.White).Count);
            Assert.AreEqual(3, PseudoLegalMoveGenerator.GenerateMovesForColor(board, PieceColor.Black).Count);
        }
    }
}