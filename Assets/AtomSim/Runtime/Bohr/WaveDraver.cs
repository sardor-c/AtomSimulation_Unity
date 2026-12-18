using UnityEngine;

namespace AtomSim.Bohr {

    [RequireComponent(typeof(LineRenderer))]
    public class WaveDraver : MonoBehaviour {
        [SerializeField] int pointsCount = 100;
        [SerializeField] float length = 10f;
        [SerializeField] float amplitude = 1f;
        [SerializeField] float waveLength = 1f;

        private LineRenderer lineRenderer;

        void Awake() {
            lineRenderer = GetComponent<LineRenderer>();
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
            lineRenderer.useWorldSpace = true;
        }

        void Update() {
            DrawWave();
        }

        void DrawWave() {
            if (pointsCount < 2) return;

            lineRenderer.positionCount = pointsCount;
            float step = length / (pointsCount - 1);
            for (int i = 0; i < pointsCount; i++) {
                float x = i * step;
                float y = amplitude * Mathf.Sin(2 * Mathf.PI * x / waveLength);
                lineRenderer.SetPosition(i, new Vector3(x, y, 0f));
            }
        }
    }
}
