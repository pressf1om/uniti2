using System.Collections; // Импортирует необобщённые коллекции и IEnumerator, здесь они не используются.
using System.Collections.Generic; // Импортирует обобщённые коллекции, хотя этот скрипт их не использует.
using UnityEngine; // Подключает основные типы и компоненты Unity.
using UnityEngine.AI; // Подключает типы навигации Unity, в том числе NavMeshAgent.

public class EnemyAI : MonoBehaviour // Компонент отвечает за преследование игрока и нанесение урона.
{ // Начало блока класса.
    public Transform player; // Ссылка на Transform игрока, которого преследует противник.
    public float damageDistance = 1.5f; // Максимальная дистанция атаки в единицах сцены.
    public int damage = 10; // Количество здоровья, снимаемое за одну атаку.
    float attackCooldown = 1f; // Минимальная пауза между атаками в секундах.
    float timer = 0f; // Хранит время, прошедшее с последней атаки или старта сцены.

    NavMeshAgent agent; // Хранит ссылку на навигационный компонент противника.

    void Start() // Unity вызывает метод при первом запуске активного компонента.
    { // Начало блока метода Start.
        agent = GetComponent<NavMeshAgent>(); // Находит NavMeshAgent на том же объекте и сохраняет ссылку.
    } // Конец блока метода Start.

    void Update() // Unity вызывает метод каждый кадр, чтобы обновить погоню и атаку.
    { // Начало блока метода Update.
        agent.SetDestination(player.position); // Передаёт агенту текущую позицию игрока как цель движения по NavMesh.

        float distance = Vector3.Distance(transform.position, player.position); // Вычисляет прямое расстояние между противником и игроком.

        timer += Time.deltaTime; // Прибавляет к таймеру время, прошедшее за кадр.

        if (distance < damageDistance && timer >= attackCooldown) // Разрешает атаку, когда игрок достаточно близко и пауза уже прошла.
        { // Начало блока условия.
            PlayerController pc = player.GetComponent<PlayerController>(); // Получает компонент игрока, который обрабатывает урон.
            pc.TakeDamage(damage); // Передаёт игроку урон от одной атаки.

            timer = 0f; // Сбрасывает таймер, начиная новую паузу между атаками.
        } // Конец блока условия.
    } // Конец блока метода Update.
} // Конец блока класса.