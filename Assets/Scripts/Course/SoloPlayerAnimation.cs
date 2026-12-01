using UnityEngine; // Подключает Animator и Rigidbody.

namespace CollectGame.Course // Объединяет компоненты учебных режимов.
{ // Начало пространства имён.
    [RequireComponent(typeof(PlayerController), typeof(Rigidbody))] // Объявляет компоненты, от которых зависит анимация.
    public sealed class SoloPlayerAnimation : MonoBehaviour // Передаёт состояние физики в Animator модели.
    { // Начало класса.
        static readonly int Speed = Animator.StringToHash("Speed"); // Кэширует идентификатор горизонтальной скорости.
        static readonly int Grounded = Animator.StringToHash("Grounded"); // Кэширует идентификатор контакта с землёй.
        static readonly int Vertical = Animator.StringToHash("Vertical"); // Кэширует идентификатор вертикальной скорости.
        [SerializeField] Animator animator; // Ссылка на Animator видимой дочерней модели.
        PlayerController player; // Контроллер с общей проверкой земли.
        Rigidbody body; // Источник фактической скорости.

        void Awake() // Получает ссылки перед первым кадром.
        { // Начало метода.
            body = GetComponent<Rigidbody>(); // Находит физическое тело на корневом объекте.
            player = GetComponent<PlayerController>(); // Находит скрипт управления на корне.
        } // Конец метода.

        void Update() // Обновляет параметры покадровой анимации.
        { // Начало метода.
            Vector3 velocity = body.linearVelocity; // Считывает скорость после предыдущего физического шага.
            animator.SetFloat(Speed, new Vector2(velocity.x, velocity.z).magnitude / Mathf.Max(0.01f, player.speed)); // Сравнивает скорость на плоскости с обычной ходьбой.
            animator.SetBool(Grounded, player.IsGrounded && velocity.y <= 0.2f); // Сразу переводит модель в воздух при старте прыжка.
            animator.SetFloat(Vertical, velocity.y); // Различает подъём и падение.
        } // Конец метода.
    } // Конец класса.
} // Конец пространства имён.
