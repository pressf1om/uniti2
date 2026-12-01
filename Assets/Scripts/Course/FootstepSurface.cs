using UnityEngine; // Подключает базовый компонент и тип аудиоклипа.

namespace CollectGame.Course // Объединяет компоненты учебных режимов.
{ // Начало пространства имён.
    public sealed class FootstepSurface : MonoBehaviour // Задаёт альтернативный звук шагов для коллайдера.
    { // Начало класса.
        [SerializeField] AudioClip clip; // Назначает клип через инспектор.
        public AudioClip Clip => clip; // Позволяет контроллеру шагов прочитать клип.
    } // Конец класса.
} // Конец пространства имён.
