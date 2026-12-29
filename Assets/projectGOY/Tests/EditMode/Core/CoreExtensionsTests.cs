using NUnit.Framework;
using Chess.Core;
using UnityEditor;

namespace Chess.Core.Tests
{
    public sealed class CoreExtensionsTests
    {
        [Test]
        public void PieceColorExtentions_OppositeAndPawnDirection_Work()
        {
            Assert.AreEqual(PieceColor.Black, PieceColor.White.Opposite());
            Assert.AreEqual(PieceColor.White, PieceColor.Black.Opposite());

            Assert.AreEqual(1, PieceColor.White.PawnDirection());
            Assert.AreEqual(-1, PieceColor.Black.PawnDirection());
        }

        [Test]
        public void Square_Offset_ComputesExpectedSquare()
        {
            var e4 = new Square(4, 3);
            var knightJump = e4.Offset(1, 2);

            Assert.AreEqual(new Square(5,5), knightJump);
            Assert.IsTrue(knightJump.IsValid());

            var outside = e4.Offset(5, 0);
            Assert.IsFalse(outside.IsValid());
        }

        [Test]
        public void Board_Contains_MatchesIsValid()
        {
            IBoardView view = new Board();

            Assert.AreEqual(Board.Size, view.Size);
            Assert.IsTrue(view.Contains(new Square(0, 0)));
            Assert.IsFalse(view.Contains(new Square(-1, 0)));
        }

        [Test]
        public void Move_IsPromotion_MatchesPromotionPresence()
        {
            var plain = new Move(new Square(4, 1), new Square(4, 3));
            var promo = new Move(new Square(4, 6), new Square(4, 7), PieceType.Queen);

            Assert.IsFalse(plain.IsPromotion);
            Assert.IsTrue(promo.IsPromotion);
        }
    }
}
