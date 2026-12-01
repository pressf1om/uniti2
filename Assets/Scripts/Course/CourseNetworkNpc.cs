using Mirror;
using UnityEngine;
using UnityEngine.AI;

namespace CollectGame.Course
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class CourseNetworkNpc : NetworkBehaviour
    {
        NavMeshAgent agent;
        double nextUpdate;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.enabled = false;
        }

        public override void OnStartServer()
        {
            agent.enabled = true;
        }

        public override void OnStopServer()
        {
            agent.enabled = false;
        }

        [ServerCallback]
        void Update()
        {
            if (!agent.isOnNavMesh || NetworkTime.localTime < nextUpdate)
                return;

            nextUpdate = NetworkTime.localTime + 0.15;
            NetworkIdentity nearest = null;
            float nearestDistance = float.PositiveInfinity;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
            {
                NetworkIdentity player = connection.identity;
                if (player == null)
                    continue;

                float distance = (player.transform.position - transform.position).sqrMagnitude;
                if (distance >= nearestDistance)
                    continue;

                nearestDistance = distance;
                nearest = player;
            }

            if (nearest == null)
                agent.ResetPath();
            else
                agent.SetDestination(nearest.transform.position);
        }
    }
}
