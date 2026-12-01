using UnityEngine;
using UnityEngine.InputSystem; // Читает Shift через Input System.

namespace CollectGame.Course
{
    public sealed class SoloStamina : MonoBehaviour
    {
        const float DrainPerSecond = 35f;
        const float RecoveryPerSecond = 24f;
        const float ResumeThreshold = 18f;

        [SerializeField] float sprintMultiplier = 1.45f;
        bool exhausted;

        public float Value { get; private set; } = 100f;

        public float EvaluateSpeed(Vector3 movement, float walkSpeed, float step)
        {
            Keyboard keyboard = Keyboard.current; // Получает активную клавиатуру.
            bool wantsSprint = movement.sqrMagnitude > 0.01f && keyboard != null && // Разрешает бег только при движении.
                (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed); // Принимает любую клавишу Shift.
            bool sprinting = wantsSprint && !exhausted && Value > 0f;
            if (sprinting)
            {
                Value = Mathf.Max(0f, Value - DrainPerSecond * step);
                exhausted = Value <= 0f;
                return walkSpeed * sprintMultiplier;
            }

            Value = Mathf.Min(100f, Value + RecoveryPerSecond * step);
            if (Value >= ResumeThreshold)
                exhausted = false;
            return walkSpeed;
        }
    }
}
