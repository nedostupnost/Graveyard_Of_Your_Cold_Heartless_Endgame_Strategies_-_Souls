using NUnit.Framework;
using Chess.Core;
using System;

namespace Chess.Core.Tests
{
    public sealed class PieceTests
    {
        [Test]
        public void Piece_ConstructorSetsTypeAndColor()
        {
            Piece whiteKnight = new Piece(PieceType.Knight, PieceColor.White);
            Piece blackQueen = new Piece(PieceType.Queen, PieceColor.Black);

            Assert.AreEqual(PieceType.Knight, whiteKnight.Type);
            Assert.AreEqual(PieceColor.White, whiteKnight.Color);
            Assert.AreEqual(PieceType.Queen, blackQueen.Type);
            Assert.AreEqual(PieceColor.Black, blackQueen.Color);
        }

        [Test]
        public void Piece_Equality_SameTypeAndColorAreEqual()
        {
            Piece whitePawn1 = new Piece(PieceType.Pawn, PieceColor.White);
            Piece whitePawn2 = new Piece(PieceType.Pawn, PieceColor.White);
            Piece blackRook = new Piece(PieceType.Rook, PieceColor.Black);

            Assert.IsTrue(whitePawn1.Type == whitePawn2.Type);
            Assert.IsTrue(whitePawn1.Color == whitePawn2.Color);

            Assert.IsTrue(whitePawn1.Type != blackRook.Type);
            Assert.IsTrue(whitePawn1.Color != blackRook.Color);

            Assert.IsTrue(whitePawn1 == whitePawn2);
            Assert.IsTrue(whitePawn1.Equals(whitePawn2));

        }

        [Test]
        public void Piece_Equality_DifferentColorOrTypeAreNotEqual()
        {
            Piece whiteKing = new Piece(PieceType.King, PieceColor.White);
            Piece blackKing = new Piece(PieceType.King, PieceColor.Black);
            Piece whiteKing2 = new Piece(PieceType.King, PieceColor.White);
            Piece whitePawn = new Piece(PieceType.Pawn, PieceColor.White);

            Assert.IsTrue(whiteKing.Equals(whiteKing2));
            Assert.IsTrue(whiteKing == whiteKing2);
            Assert.AreEqual(whiteKing.GetHashCode(), whiteKing2.GetHashCode());

            Assert.AreNotEqual(whiteKing, blackKing);
            Assert.IsTrue(whiteKing.Type != whitePawn.Type);
            Assert.IsTrue(whiteKing.Color != blackKing.Color);
        }

        [Test]
        public void NullablePiece_WorksAsExpected()
        {
            Piece? empty = null;
            Piece? whiteKing = new Piece(PieceType.King, PieceColor.White);
            
            Assert.IsNull(empty);
            Assert.IsFalse(empty.HasValue);

            Assert.IsNotNull(whiteKing);
            Assert.IsTrue(whiteKing.HasValue);
            Assert.AreEqual(PieceType.King, whiteKing.Value.Type);
            Assert.AreEqual(PieceColor.White, whiteKing.Value.Color);
        }
    }
}