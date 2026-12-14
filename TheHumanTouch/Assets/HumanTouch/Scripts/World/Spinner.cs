using UnityEngine;

namespace HumanTouch
{
    /// <summary>Rotates continuously (emergency beacons, fans).</summary>
    public class Spinner : MonoBehaviour
    {
        public Vector3 axis = Vector3.up;
        public float speed = 180f;
        public bool spinning = true;

        private void Update()
        {
            if (spinning) transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
        }
    }
}
