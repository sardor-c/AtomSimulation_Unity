using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AtomSim.Bohr {
    /// <summary>
    /// Vodorod atomining Bor modeli, 2D: oltita orbita va n-orbitada aylanayotgan elektron.
    /// Yuqori va pastki strelka n ni o'zgartiradi; energiya va haqiqiy radius Console'ga yoziladi.
    /// Burchak tezligi 1 / n³ ga proporsional. Orbitalar chizmada bir xil oraliqda turadi,
    /// haqiqiy radius esa n × n ga o'sadi (03-dars).
    /// </summary>
    public sealed class BohrAtom2D : MonoBehaviour {
        const int MaxLevel = 6;
        const int OrbitPoints = 160;

        [SerializeField] Transform m_Electron;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;
        [SerializeField] float m_RadiusHalfLife = 0.1f;
        [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
        [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);

        readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
        int m_Level = 1;
        float m_Angle;
        float m_VisualRadius;

        void Start() {
            for (int level = 1; level <= MaxLevel; level++) {
                m_Orbits[level - 1] = CreateOrbit(level);
            }
            SetLevel(m_Level);
            m_VisualRadius = RadiusOf(m_Level);
        }

        void Update() {
            HandleKeyboard();

            float dt = Time.deltaTime;
            float t = 1f - Mathf.Pow(0.5f, dt / m_RadiusHalfLife);
            m_VisualRadius = Mathf.Lerp(m_VisualRadius, RadiusOf(m_Level), t);

            float angularSpeed = m_AngularSpeed / (m_Level * m_Level * m_Level);
            m_Angle += angularSpeed * dt;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * m_VisualRadius;
        }

        float RadiusOf(int level) => level * m_LevelSpacing;

        void HandleKeyboard() {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.upArrowKey.wasPressedThisFrame) SetLevel(m_Level + 1);
            if (keyboard.downArrowKey.wasPressedThisFrame) SetLevel(m_Level - 1);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            UpdateOrbitColors();

            double energy = Hydrogen.EnergyEv(m_Level);
            double radius = Hydrogen.OrbitRadiusNm(m_Level);
            Debug.Log($"Orbita: n = {m_Level}, E = {energy:F2} eV, haqiqiy radius = {radius:F3} nm");
        }

        LineRenderer CreateOrbit(int level) {
            GameObject orbit = new GameObject($"Orbit n={level}");
            orbit.transform.SetParent(transform, false);

            LineRenderer line = orbit.AddComponent<LineRenderer>();
            line.sharedMaterial = m_LineMaterial;
            line.useWorldSpace = false;
            line.loop = true;

            float radius = RadiusOf(level);
            float step = 2f * Mathf.PI / OrbitPoints;
            line.positionCount = OrbitPoints;
            for (int i = 0; i < OrbitPoints; i++) {
                float angle = i * step;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
            return line;
        }

        void UpdateOrbitColors() {
            for (int i = 0; i < MaxLevel; i++) {
                bool isCurrent = i + 1 == m_Level;
                Color color = isCurrent ? m_CurrentOrbitColor : m_OrbitColor;
                LineRenderer line = m_Orbits[i];
                line.startColor = color;
                line.endColor = color;
                line.widthMultiplier = isCurrent ? 0.12f : 0.06f;
            }
        }
    }
}
