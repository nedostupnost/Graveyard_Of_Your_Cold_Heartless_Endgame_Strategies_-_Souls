using NUnit.Framework;
using Chess.Core;

namespace Chess.Core.Tests
{
    public sealed class MoveTests
    {
        [Test]
        public void NormalMove_HasNullPromotionAndExpectedNotation()
        {
            var from = new Square(4, 1);
            var to = new Square(4, 3);

            var move = new Move(from, to);

            Assert.AreEqual(from, move.From);
            Assert.AreEqual(to, move.To);
            Assert.IsNull(move.Promotion);
            Assert.AreEqual("e2e4", move.ToString());
        }

        [Test]
        public void PromotionMove_StoresPromotionAndFormatsNotation()
        {
            var from = new Square(4, 6);
            var to = new Square(4, 7);

            var move = new Move(from, to, PieceType.Queen);

            Assert.IsTrue(move.Promotion.HasValue);
            Assert.AreEqual(PieceType.Queen, move.Promotion.Value);
            Assert.AreEqual("e7e8=Queen", move.ToString());
        }

        [Test]
        public void Equality_MatchesIdenticalMovesAndDistinguishesPromotion()
        {
            var from = new Square(4, 6);
            var to = new Square(4, 7);

            var plainMove = new Move(from, to);
            var plainMoveCopy = new Move(from, to, null);
            var queenPromotion = new Move(from, to, PieceType.Queen);
            var rookPromotion = new Move(from, to, PieceType.Rook);

            Assert.IsTrue(plainMove.Equals(plainMoveCopy));
            Assert.IsTrue(plainMove == plainMoveCopy);
            Assert.IsFalse(plainMove != plainMoveCopy);
            Assert.AreEqual(plainMove.GetHashCode(), plainMoveCopy.GetHashCode());

            Assert.IsFalse(plainMove == queenPromotion);
            Assert.IsTrue(plainMove != queenPromotion);
            Assert.AreNotEqual(queenPromotion, rookPromotion);
            Assert.AreNotEqual(plainMove.GetHashCode(), queenPromotion.GetHashCode());
        }
    }
}