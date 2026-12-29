using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class SquareTests
    {
        [Test]
        public void Square_Checking_Valid_Cells()
        {
            Square a = new Square(4, 3);

            Assert.IsTrue(a.IsValid());
            Assert.AreEqual("e4", a.ToString());
        }
        
        [Test]
        public void Square_Bounds_Checking()
        {
            Square a = new Square(-1, 0);
            Square b = new Square(0, 8);

            Assert.IsFalse(a.IsValid());
            Assert.IsFalse(b.IsValid());
        }

        [Test]
        public void Square_Equality_Checking()
        {
            Square a = new Square(4, 3);
            Square b = new Square(4, 3);
            Square c = new Square(5, 3);

            Assert.IsTrue(a.Equals(b));
            Assert.IsFalse(a.Equals(c));
            Assert.IsTrue(a == b);
            Assert.IsFalse(a != b);
            Assert.IsTrue(a != c);
            Assert.IsFalse(a == c);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.AreNotEqual(a.GetHashCode(), c.GetHashCode());
        }
    }
}