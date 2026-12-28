using System.Collections;
using UnityEngine;

namespace Netologia.Homework
{
    public class Player : MonoBehaviour
    {
        private bool _ready;
        private Ball _ball;

        [SerializeField]
        private Ball _ballPrefab;

        [SerializeField]
        private Transform _firePoint;

        [SerializeField]
        private float _startVelocity;
     
        [SerializeField]
        private float _respawnDelay;

        private void Update()
        {
            if (!_ready) return;
            if (Input.GetKey(KeyCode.Space))
            {
                StartCoroutine(Reloader());
                _ball.Launch(transform.forward * _startVelocity);
            }
        }

        private IEnumerator Reloader()
        {
            _ready = false;
            yield return new WaitForSeconds(_respawnDelay);
            Spawn();
        }

        private void Spawn()
        {
            _ball = Instantiate(_ballPrefab, _firePoint.position, _firePoint.rotation);
            _ball.transform.SetParent(_firePoint);
            _ball.transform.localPosition = Vector3.zero;
            _ball.transform.localRotation = Quaternion.identity;
            _ready = true;
        }

        private void Start()
        {
            Spawn();
        }
    }
}