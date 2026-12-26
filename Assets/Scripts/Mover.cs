using System.Collections;
using UnityEngine;
namespace Netologia.Homework
{

    [RequireComponent(typeof(Rigidbody))]

    public class Mover : MonoBehaviour
    {

        [SerializeField, Min(.1f)]
        private float _speed = .1f;

        [SerializeField, Min(.1f)]
        private float _delay = .1f;

        private Rigidbody _rb;


        [SerializeField]
        private Vector3 _start;

        [SerializeField]
        private Vector3 _end;

        private IEnumerator Start()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.isKinematic = true;
            if (_rb == null)
            {
                _rb = gameObject.AddComponent<Rigidbody>();
            }
            

            Vector3 target = _end;

            while (true)
            {

                while ((_rb.position - target).sqrMagnitude >= 0.0001f)
                {
                    _rb.MovePosition(Vector3.MoveTowards(_rb.position, target, _speed * Time.fixedDeltaTime));
                    yield return new WaitForFixedUpdate();
                }

                yield return new WaitForSeconds(_delay);

                target = (target == _end) ? _start : _end;
            }
        }
    }
}