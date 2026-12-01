using UnityEngine;

namespace CollectGame.Course
{
    [RequireComponent(typeof(Rigidbody), typeof(AudioSource))]
    public sealed class SoloFootsteps : MonoBehaviour
    {
        [SerializeField] AudioClip stepClip;
        Rigidbody body;
        AudioSource source;
        float nextStepAt;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            source = GetComponent<AudioSource>();
        }

        void FixedUpdate()
        {
            Vector3 velocity = body.linearVelocity;
            float groundSpeed = new Vector2(velocity.x, velocity.z).magnitude;
            if (groundSpeed < 0.3f || Time.time < nextStepAt ||
                !Physics.Raycast(body.position, Vector3.down, out RaycastHit ground, 1.12f, ~0, QueryTriggerInteraction.Ignore))
                return;

            nextStepAt = Time.time + Mathf.Clamp(1.9f / groundSpeed, 0.24f, 0.62f);
            source.pitch = Random.Range(0.88f, 1.07f);
            AudioClip clip = ground.collider.TryGetComponent(out FootstepSurface surface) ? surface.Clip : stepClip; // Берёт звук текущего покрытия.
            source.PlayOneShot(clip); // Проигрывает шаг один раз.
        }
    }
}
