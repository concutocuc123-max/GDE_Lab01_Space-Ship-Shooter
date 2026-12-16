using UnityEngine;

namespace Lab01
{
    public class ScreenBounds
    {
        public float MinX { get; private set; }
        public float MaxX { get; private set; }
        public float MinZ { get; private set; }
        public float MaxZ { get; private set; }

        private readonly Camera _camera;
        private readonly float _playPlaneY;

        public ScreenBounds(Camera targetCamera, float playPlaneY = 0f)
        {
            _camera = targetCamera;
            _playPlaneY = playPlaneY;
            Recalculate();
        }

        public void Recalculate()
        {
            if (_camera == null) return;

            float distanceToPlane = Mathf.Abs(_camera.transform.position.y - _playPlaneY);
            Vector3 bottomLeft = _camera.ScreenToWorldPoint(new Vector3(0f, 0f, distanceToPlane));
            Vector3 topRight = _camera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, distanceToPlane));

            MinX = Mathf.Min(bottomLeft.x, topRight.x);
            MaxX = Mathf.Max(bottomLeft.x, topRight.x);
            MinZ = Mathf.Min(bottomLeft.z, topRight.z);
            MaxZ = Mathf.Max(bottomLeft.z, topRight.z);
        }

        public Vector3 ClampPosition(Vector3 position, float padding)
        {
            position.x = Mathf.Clamp(position.x, MinX + padding, MaxX - padding);
            position.z = Mathf.Clamp(position.z, MinZ + padding, MaxZ - padding);
            position.y = _playPlaneY;
            return position;
        }

        public bool IsOutside(Vector3 position, float margin)
        {
            return position.x < MinX - margin
                || position.x > MaxX + margin
                || position.z < MinZ - margin
                || position.z > MaxZ + margin;
        }
    }
}