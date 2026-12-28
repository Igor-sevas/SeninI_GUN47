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
        private Rigidbody _rb;

        private readonly WaitForFixedUpdate _fixedUpdate = new WaitForFixedUpdate();

        private readonly WaitForSeconds _waitSecondDelay = new WaitForSeconds(1f);

        [SerializeField]
        private Vector3 _start;

        [SerializeField]
        private Vector3 _end;

        private IEnumerator Start()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.isKinematic = true;

            if (!TryGetComponent<Rigidbody>(out var rb))
                rb = gameObject.AddComponent<Rigidbody>();

            Vector3 target = _end;

            while (true)
            {
                while ((_rb.position - target).sqrMagnitude >= 0.0001f)
                {
                    _rb.MovePosition(Vector3.MoveTowards(_rb.position, target, _speed * Time.fixedDeltaTime));
                    yield return _fixedUpdate;
                }
                yield return _waitSecondDelay;
                yield return MoveTo(_start);
               
            }
        }
        private IEnumerator MoveTo(Vector3 target)
        {
            while ((_rb.position - target).sqrMagnitude >= 0.0001f)
            {
                _rb.MovePosition(Vector3.MoveTowards(_rb.position, target, _speed * Time.fixedDeltaTime));
                yield return _fixedUpdate;
            }
        }
    }
}

