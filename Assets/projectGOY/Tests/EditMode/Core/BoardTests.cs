using System;
using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public class BoardTests
    {
        [Test]
        public void NewBoard_AllSquaresAreEmpty()
        {
            var board = new Board();

            for (int file = 0; file < Board.Size; file++)
            {
                for (int rank = 0; rank < Board.Size; rank++)
                {
                    Assert.IsNull(board.GetPiece(new Square(file, rank)));
                }
            }
        }

        [Test]
        public void SetPiece_And_GetPiece_WorkAndAllowClearing()
        {
            var board = new Board();
            var square = new Square(4, 3);
            var whiteQueen = new Piece(PieceType.Queen, PieceColor.White);

            board.SetPiece(square, whiteQueen);
            Assert.AreEqual(whiteQueen, board.GetPiece(square));

            board.SetPiece(square, null);
            Assert.IsNull(board.GetPiece(square));
        }

        [Test]
        public void MovePiece_FromOccupiedSquare_MovesPieceAndClearsOrigin()
        {
            var board = new Board();
            var from = new Square(1, 0);
            var to = new Square(2, 2);
            var knight = new Piece(PieceType.Knight, PieceColor.White);

            board.SetPiece(from, knight);

            bool moved = board.MovePiece(from, to);

            Assert.IsTrue(moved);
            Assert.IsNull(board.GetPiece(from));
            Assert.AreEqual(knight, board.GetPiece(to));
        }

        [Test]
        public void MovePiece_FromEmptySquare_ReturnsFalse()
        {
            var board = new Board();
            var from = new Square(0, 0);
            var to = new Square(0, 1);

            bool moved = board.MovePiece(from, to);

            Assert.IsFalse(moved);
            Assert.IsNull(board.GetPiece(to));
        }

        [Test]
        public void Clear_RemovesAllPiece()
        {
            var board = new Board();
            var a1 = new Square(0, 0);
            var h8 = new Square(7, 7);

            board.SetPiece(a1, new Piece(PieceType.Rook, PieceColor.White));
            board.SetPiece(h8, new Piece(PieceType.King, PieceColor.Black));

            board.Clear();

            Assert.IsNull(board.GetPiece(a1));
            Assert.IsNull(board.GetPiece(h8));
        }

        [Test]
        public void OutOfBoundsSquare_ThrowsArgumentOutOfRangeException()
        {
            var board = new Board();
            var valid = new Square(0, 0);
            var invalidLow = new Square(-1, 0);
            var invalidHigh = new Square(8, 0);

            Assert.Throws<ArgumentOutOfRangeException>(() => board.GetPiece(invalidLow));
            Assert.Throws<ArgumentOutOfRangeException>(() => board.SetPiece(invalidHigh, null));
            Assert.Throws<ArgumentOutOfRangeException>(() => board.MovePiece(invalidLow, valid));
            Assert.Throws<ArgumentOutOfRangeException>(() => board.MovePiece(valid, invalidHigh));
        }
    
    }
}
