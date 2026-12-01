using Mirror;
using UnityEngine;

namespace CollectGame.Course
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class CourseNetworkPlayer : NetworkBehaviour
    {
        const float SendInterval = 0.05f;
        const double InputTimeout = 0.35;
        const float ArenaLimit = 7f;

        [SerializeField] float moveSpeed = 5f;
        [SyncVar] int acceptedInputs;

        Rigidbody body;
        Vector2 serverInput;
        double lastInputAt;
        double nextSendAt;
        double nextPushAt;
        bool pushQueued;

        public int AcceptedInputs => acceptedInputs;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        void Update()
        {
            if (!isLocalPlayer)
                return;

            pushQueued |= Input.GetKeyDown(KeyCode.E);
            if (Time.unscaledTimeAsDouble < nextSendAt)
                return;

            nextSendAt = Time.unscaledTimeAsDouble + SendInterval;
            CmdSubmitInput(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), pushQueued);
            pushQueued = false;
        }

        [Command]
        void CmdSubmitInput(Vector2 movement, bool push)
        {
            if (!float.IsFinite(movement.x) || !float.IsFinite(movement.y))
                return;

            serverInput = Vector2.ClampMagnitude(movement, 1f);
            lastInputAt = NetworkTime.localTime;
            acceptedInputs++;

            if (push && lastInputAt >= nextPushAt)
            {
                nextPushAt = lastInputAt + 0.5;
                PushNearbyCube();
            }
        }

        [ServerCallback]
        void FixedUpdate()
        {
            if (NetworkTime.localTime - lastInputAt > InputTimeout)
                return;

            Vector3 movement = new Vector3(serverInput.x, 0f, serverInput.y);
            Vector3 target = body.position + movement * (moveSpeed * Time.fixedDeltaTime);
            target.x = Mathf.Clamp(target.x, -ArenaLimit, ArenaLimit);
            target.z = Mathf.Clamp(target.z, -ArenaLimit, ArenaLimit);
            body.MovePosition(target);
        }

        [Server]
        void PushNearbyCube()
        {
            if (NetworkManager.singleton is not CourseNetworkManager manager || manager.SharedCube == null)
                return;

            Rigidbody cube = manager.SharedCube;
            Vector3 direction = Vector3.ProjectOnPlane(cube.position - body.position, Vector3.up);
            if (direction.sqrMagnitude is < 0.01f or > 9f)
                return;

            cube.AddForce(direction.normalized * 5f, ForceMode.VelocityChange);
        }
    }
}
