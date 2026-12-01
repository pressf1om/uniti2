using UnityEngine;

namespace CollectGame.Course
{
    public sealed class VrBall : MonoBehaviour
    {
        bool scored;

        public bool TryRegisterHit()
        {
            if (scored)
                return false;

            scored = true;
            return true;
        }
    }
}
