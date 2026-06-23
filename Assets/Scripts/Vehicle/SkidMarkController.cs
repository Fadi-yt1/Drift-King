using UnityEngine;

namespace DriftKing.Vehicle
{
    /// <summary>
    /// Procedurally generates tire skid marks while the car is drifting by
    /// appending quads to a single persistent mesh per wheel. Using one shared
    /// mesh (rather than many decals) keeps draw calls low for mobile.
    ///
    /// Attach one per rear wheel and feed it the WheelCollider so it can detect
    /// ground contact and slip.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
    public class SkidMarkController : MonoBehaviour
    {
        [SerializeField] private CarController _car;
        [SerializeField] private WheelCollider _wheel;
        [SerializeField] private float _markWidth = 0.28f;
        [SerializeField] private float _groundOffset = 0.02f;
        [SerializeField] private int _maxMarks = 512;

        private Mesh _mesh;
        private Vector3[] _vertices;
        private int[] _triangles;
        private Vector2[] _uvs;
        private Color[] _colors;
        private int _index;
        private int _lastIndex = -1;

        private void Awake()
        {
            _mesh = new Mesh { name = "SkidMarks" };
            _mesh.MarkDynamic();
            GetComponent<MeshFilter>().mesh = _mesh;

            int vCount = _maxMarks * 4;
            _vertices = new Vector3[vCount];
            _triangles = new int[_maxMarks * 6];
            _uvs = new Vector2[vCount];
            _colors = new Color[vCount];
        }

        private void FixedUpdate()
        {
            if (_car == null || _wheel == null)
                return;

            bool laying = _car.IsDrifting && _wheel.isGrounded;
            if (laying && _wheel.GetGroundHit(out var hit))
                AddMark(hit.point + hit.normal * _groundOffset, hit.normal);
            else
                _lastIndex = -1; // break the strip so segments don't connect
        }

        private void AddMark(Vector3 position, Vector3 normal)
        {
            if (_index >= _maxMarks)
                return;

            Vector3 right = Vector3.Cross(normal, transform.forward).normalized * _markWidth;
            int v = _index * 4;

            // Connect to previous segment for a continuous ribbon.
            if (_lastIndex >= 0)
            {
                int pv = _lastIndex * 4;
                _vertices[v + 0] = _vertices[pv + 2];
                _vertices[v + 1] = _vertices[pv + 3];
            }
            else
            {
                _vertices[v + 0] = position - right;
                _vertices[v + 1] = position + right;
            }

            _vertices[v + 2] = position - right;
            _vertices[v + 3] = position + right;

            float alpha = Mathf.Clamp01(_car.DriftAngle / 60f);
            var c = new Color(0f, 0f, 0f, alpha);
            _colors[v + 0] = _colors[v + 1] = _colors[v + 2] = _colors[v + 3] = c;

            _uvs[v + 0] = new Vector2(0, 0);
            _uvs[v + 1] = new Vector2(1, 0);
            _uvs[v + 2] = new Vector2(0, 1);
            _uvs[v + 3] = new Vector2(1, 1);

            int t = _index * 6;
            _triangles[t + 0] = v + 0;
            _triangles[t + 1] = v + 2;
            _triangles[t + 2] = v + 1;
            _triangles[t + 3] = v + 2;
            _triangles[t + 4] = v + 3;
            _triangles[t + 5] = v + 1;

            _mesh.vertices = _vertices;
            _mesh.triangles = _triangles;
            _mesh.colors = _colors;
            _mesh.uv = _uvs;
            _mesh.RecalculateBounds();

            _lastIndex = _index;
            _index++;
        }

        public void ClearMarks()
        {
            _index = 0;
            _lastIndex = -1;
            _mesh.Clear();
        }
    }
}
