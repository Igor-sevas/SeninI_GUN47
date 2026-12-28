using System.Collections;
using UnityEngine;
namespace Netologia.Homework
{
    [RequireComponent(typeof(Rigidbody))]
    public class Rotator : MonoBehaviour
    {
        [SerializeField]
        private Vector3 _rotate;
        private Rigidbody _rb;
        IEnumerator Start()
        {
            _rb = GetComponent<Rigidbody>();
          
            _rb.isKinematic = true;

            while (true)
            {
                yield return new WaitForFixedUpdate();
                Quaternion delta = Quaternion.Euler(_rotate * Time.fixedDeltaTime);
                _rb.MoveRotation(_rb.rotation * delta);
            }
        }
    }
}