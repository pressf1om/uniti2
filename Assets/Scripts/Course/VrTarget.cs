using UnityEngine;

namespace CollectGame.Course
{
    public sealed class VrTarget : MonoBehaviour
    {
        [SerializeField] VrRange range;

        void OnCollisionEnter(Collision collision)
        {
            if (collision.rigidbody != null && collision.rigidbody.TryGetComponent(out VrBall ball))
                range.ScoreHit(ball);
        }
    }
}
