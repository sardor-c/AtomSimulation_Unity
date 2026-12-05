using AtomSim.Physics;
using NUnit.Framework;

namespace AtomSim.Tests {
    /// <summary>
    /// Hydrogen formulalarini tekshiradi (03-dars).
    /// Ishga tushirish: Window → General → Test Runner → EditMode → Run All.
    /// </summary>
    public class HydrogenTests {
        [TestCase(1, -13.606)]
        [TestCase(2, -3.401)]
        [TestCase(3, -1.512)]
        [TestCase(6, -0.378)]
        public void EnergyLevels_MatchTable(int n, double expectedEv) {
            Assert.That(Hydrogen.EnergyEv(n), Is.EqualTo(expectedEv).Within(0.001));
        }

        [Test]
        public void Energies_AreNegative_AndRiseTowardsZero() {
            for (int n = 1; n < 20; n++) {
                Assert.That(Hydrogen.EnergyEv(n), Is.LessThan(0.0));
                Assert.That(Hydrogen.EnergyEv(n + 1), Is.GreaterThan(Hydrogen.EnergyEv(n)));
            }
        }

        [Test]
        public void Jump1To2_Needs10_2eV() {
            double gap = Hydrogen.EnergyEv(2) - Hydrogen.EnergyEv(1);
            Assert.That(gap, Is.EqualTo(10.2).Within(0.01));
        }

        [Test]
        public void OrbitRadius_GrowsAsNSquared() {
            Assert.That(Hydrogen.OrbitRadiusNm(1), Is.EqualTo(0.0529).Within(0.0001));
            Assert.That(Hydrogen.OrbitRadiusNm(3) / Hydrogen.OrbitRadiusNm(1), Is.EqualTo(9.0).Within(1e-9));
        }
    }
}
