using UnityEngine; // Подключает трансформации, материалы и время кадра.
using UnityEngine.XR.Interaction.Toolkit; // Подключает данные события XR Select.

namespace CollectGame.Course // Объединяет компоненты учебных режимов.
{ // Начало пространства имён.
    public sealed class VrRangeConsole : MonoBehaviour // Управляет дверью и цветовым образцом VR-стенда.
    { // Начало класса.
        [SerializeField] Transform door; // Подвижная панель двери.
        [SerializeField] Renderer colorSample; // Панель, меняющая цвет по кнопке.
        [SerializeField] Material[] colors; // Палитра материалов для панели.
        Vector3 closedPosition; // Исходная позиция двери.
        bool opened; // Текущее состояние двери.
        int color; // Индекс показанного материала.

        void Awake() // Сохраняет исходное положение до первого взаимодействия.
        { // Начало метода.
            closedPosition = door.localPosition; // Читает координаты относительно стойки.
        } // Конец метода.

        void Update() // Сдвигает дверь с постоянной скоростью.
        { // Начало метода.
            Vector3 destination = closedPosition + Vector3.up * (opened ? 1.95f : 0f); // Выбирает открытое или закрытое положение.
            door.localPosition = Vector3.MoveTowards(door.localPosition, destination, 2.8f * Time.deltaTime); // Двигает дверь без превышения целевой позиции.
        } // Конец метода.

        public void ToggleDoor(SelectEnterEventArgs _) => opened = !opened; // Переключает дверь по событию Select.

        public void ChangeColor(SelectEnterEventArgs _) // Выбирает следующий цвет по событию Select.
        { // Начало метода.
            color = (color + 1) % colors.Length; // Возвращается к первому материалу в конце палитры.
            colorSample.sharedMaterial = colors[color]; // Меняет материал выбранного объекта.
        } // Конец метода.
    } // Конец класса.
} // Конец пространства имён.
