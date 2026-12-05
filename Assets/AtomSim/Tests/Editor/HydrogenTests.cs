using AtomSim.Physics;
using NUnit.Framework;

namespace AtomSim.Tests {

    /// <summary>
    /// Hydrogen formulalarini tekshiradi (03-dars).
    /// Ishga tushirish: Window → General → Test Runner → EditMode → Run All.
    /// </summary>
    public class HydorgenTests {

        [TestCase(1, -13.606)]
        [TestCase(2, -3.401)]
        [TestCase(3, -1.512)]
        [TestCase(6, -0.378)]
        public void EnergyLevels_MatchTable(int n, double expectedEv) {
            Assert.That(Hydrogen.EnergyEv(n), Is.EqualTo(expectedEv).Within(0.001));
        }
    }
}