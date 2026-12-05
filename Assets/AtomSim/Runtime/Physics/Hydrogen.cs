

namespace AtomSim.Physics {
    /// <summary>
    /// Vodorod atomining fizik formulalari (03-darsdan boshlab).
    /// Hamma sonlar double: fizikaga float'ning 7 xonasi yetmaydi.
    /// </summary>
    public static class Hydrogen {
        /// <summary> Ridberg energiyasi: n = 1 dagi elektronni atomdan chiqarish uchun kerak eneggiya, eV.</summary>
        public static double RydbergEv = 13.605693122994;

        /// <summary> Bor radiusi: n = 1 orbitanig haqiqiy radiusi, nanometrda. </summary>
        public static double BohrRadiusNm = 0.0529177;

        /// <summary>n-orbitadagi elektronning to'liq energiyasi, eV. Manfiy: elektron atomga bog'langan.</summary>
        public static double EnergyEv(int n) => -RydbergEv / (n * n);

        /// <summary>n-orbitaning haqiqiy radiusi, nanometrda: n × n × Bor radiusi.</summary>
        public static double OrbitRadiusNm(int n) => BohrRadiusNm * n * n;
    }
}