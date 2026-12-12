using MatchKitchen.Runtime.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace MatchKitchen.Tests
{
    public class BoardFitTests
    {
        [Test]
        public void TallPhoneFitsWidthAndCentersInsideAsymmetricInsets()
        {
            Rect fit = BoardFit.Inside(new Rect(30, 80, 1000, 2100), 8, 8);
            Assert.That(fit.width, Is.EqualTo(940).Within(0.01f));
            Assert.That(fit.height, Is.EqualTo(fit.width));
            Assert.That(fit.center.x, Is.EqualTo(530).Within(0.01f));
            Assert.That(fit.center.y, Is.EqualTo(1130).Within(0.01f));
        }

        [Test]
        public void WideWindowFitsHeightWithoutStretchingRectangularBoard()
        {
            Rect fit = BoardFit.Inside(new Rect(0, 0, 1800, 1000), 9, 6);
            Assert.That(fit.height, Is.EqualTo(940).Within(0.01f));
            Assert.That(fit.width, Is.EqualTo(1410).Within(0.01f));
            Assert.That(fit.center.x, Is.EqualTo(900).Within(0.01f));
        }

        [Test]
        public void SquareWindowKeepsEqualMarginsWhenUnfolded()
        {
            Rect fit = BoardFit.Inside(new Rect(0, 0, 1000, 1000), 8, 8);
            Assert.That(fit.xMin, Is.EqualTo(30).Within(0.01f));
            Assert.That(fit.yMax, Is.EqualTo(970).Within(0.01f));
        }
    }
}
