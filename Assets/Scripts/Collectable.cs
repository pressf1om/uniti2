using System.Collections; // Импортирует необобщённые коллекции и IEnumerator, здесь они не используются.
using System.Collections.Generic; // Импортирует обобщённые коллекции, хотя этот скрипт их не использует.
using UnityEngine; // Подключает основные типы и компоненты Unity.

public abstract class Collectable : MonoBehaviour // Задаёт абстрактный компонент, общий для собираемых объектов.
{ // Начало блока класса.
    public abstract void Collect(PlayerController player); // Требует от наследников реализовать подбор с указанием игрока.
} // Конец блока класса.