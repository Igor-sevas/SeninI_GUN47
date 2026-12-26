using UnityEngine;
namespace Netologia.Homework
{
    [RequireComponent(typeof(Collider))]
    public class Gates : MonoBehaviour
    {

        [SerializeField]
        private int _score;
        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out Ball ball))
                return;
            _score++;
            Debug.Log($"Score {_score}");
            Destroy(ball.gameObject);
        }
    }
}

