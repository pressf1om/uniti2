using System.Collections; // Импортирует необобщённые коллекции и IEnumerator, здесь они не используются.
using System.Collections.Generic; // Импортирует обобщённые коллекции, хотя этот скрипт их не использует.
using UnityEngine; // Подключает основные типы и компоненты Unity.

public class Billboard : MonoBehaviour // Компонент ориентирует объект интерфейса по направлению главной камеры.
{ // Начало блока класса.
    void Update() // Unity вызывает этот метод один раз за кадр.
    { // Начало блока метода Update.
        transform.forward = Camera.main.transform.forward; // Направляет переднюю ось объекта в ту же сторону, куда смотрит главная камера.
    } // Конец блока метода Update.
} // Конец блока класса.