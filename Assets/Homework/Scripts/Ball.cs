using UnityEngine;
namespace Netologia.Homework
{
    public class Ball : MonoBehaviour
    {
        [SerializeField]
        private float _lifetime;
        private Rigidbody _rb;
        public void Launch(Vector3 velocity)
        {
            if (_rb == null)
            {
                _rb = GetComponent<Rigidbody>();
            }

            if (transform.parent != null)
            {
                transform.parent = null;
            }
            _rb.isKinematic = false;
            _rb.velocity = velocity;
            Destroy(gameObject, _lifetime);
        }

        private void OnCollisionEnter(Collision collision)
        {

        }
    }
}
