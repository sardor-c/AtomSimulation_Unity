using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AtomSim.Bohr {
    /// <summary>
    /// Elektronni yadro atrofida aylantiradi.
    /// Yuqori va pastki strelkalar orbita raqamini (n) o'zgartiradi.
    /// </summary>
    public sealed class ElectronOrbit : MonoBehaviour {

        const int MaxLevel = 6;
        const int OrbitPoints = 160;

        [SerializeField] Transform m_Electron;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;

        [SerializeField] Color m_OrbitColor = new(0.45f, 0.5f, 0.62f, 0.35f);
        [SerializeField] Color m_CurrentOrbitColor = new(0.25f, 0.75f, 1f, 0.9f);

        readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];

        int m_Level = 1;
        float m_Angle;

        void Start() {
            for (int level = 1; level <= MaxLevel; level++) {
                m_Orbits[level - 1] = CreateOrbit(level);
            }
            SetLevel(m_Level);
        }

        private void Update() {
            HandleKeyboard();

            m_Angle += m_AngularSpeed * Time.deltaTime;
            float radius = m_Level * m_LevelSpacing;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * radius;
        }

        void HandleKeyboard() {
            Keyboard current = Keyboard.current;
            if (current == null) return;

            if (current.upArrowKey.wasPressedThisFrame) SetLevel(m_Level + 1);
            if (current.downArrowKey.wasPressedThisFrame) SetLevel(m_Level - 1);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            UpdateOrbitColors();

            double energy = Hydrogen.EnergyEv(m_Level);
            double radius = Hydrogen.OrbitRadiusNm(m_Level);
            Debug.Log($"Orbita : n = {m_Level}, E = {energy:F2} eV, haqiqiy radius = {radius:F3} nm");
        }

        LineRenderer CreateOrbit(int level) {
            GameObject orbit = new($"Orbit n={level}");
            orbit.transform.SetParent(transform, false);

            LineRenderer line = orbit.AddComponent<LineRenderer>();
            line.sharedMaterial = m_LineMaterial;
            line.useWorldSpace = false;
            line.loop = true;

            float radius = level * m_LevelSpacing;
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
