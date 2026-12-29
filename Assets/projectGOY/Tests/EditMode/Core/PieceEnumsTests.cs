using NUnit.Framework;
using Chess.Core;
using System;

namespace Chess.Core.Tests
{
    public sealed class PieceEnumsTests
    {
        [Test]
        public void PieceColor_Enum_Checking()
        {
            Assert.AreEqual(PieceColor.White, (PieceColor)0);
            Assert.AreEqual(PieceColor.Black, (PieceColor)1);
            Assert.AreNotEqual(PieceColor.White, PieceColor.Black);
        }

        [Test]
        public void PieceType_Enum_Checking()
        {
            Array values = Enum.GetValues(typeof(PieceType));
            Assert.AreEqual(6, values.Length);
        }
    }
}