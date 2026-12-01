using System.Collections; // Импортирует необобщённые коллекции и IEnumerator, здесь они не используются.
using System.Collections.Generic; // Импортирует обобщённые коллекции, хотя этот скрипт их не использует.
using UnityEngine; // Подключает основные типы и компоненты Unity.
using UnityEngine.AI; // Подключает типы навигации Unity, в том числе NavMeshAgent.

public class EnemyAI : MonoBehaviour // Компонент отвечает за преследование игрока и нанесение урона.
{ // Начало блока класса.
    public Transform player; // Ссылка на Transform игрока, которого преследует противник.
    public float damageDistance = 1.5f; // Максимальная дистанция атаки в единицах сцены.
    public int damage = 10; // Количество здоровья, снимаемое за одну атаку.
    [SerializeField] Transform[] patrolPoints; // Задаёт маршрут по точкам сцены.
    [SerializeField] float sightDistance = 6.5f; // Максимальная дальность обнаружения игрока.
    [SerializeField] LayerMask sightObstacles; // Слои, которые закрывают прямую видимость.
    int patrolIndex; // Хранит индекс следующей точки.
    float attackCooldown = 1f; // Минимальная пауза между атаками в секундах.
    float timer = 0f; // Хранит время, прошедшее с последней атаки или старта сцены.

    NavMeshAgent agent; // Хранит ссылку на навигационный компонент противника.

    void Start() // Unity вызывает метод при первом запуске активного компонента.
    { // Начало блока метода Start.
        agent = GetComponent<NavMeshAgent>(); // Находит NavMeshAgent на том же объекте и сохраняет ссылку.
    } // Конец блока метода Start.

    void Update() // Unity вызывает метод каждый кадр, чтобы обновить погоню и атаку.
    { // Начало блока метода Update.
        if (!agent.isOnNavMesh) // Проверяет, что агент находится на проходимой поверхности.
            return; // Ожидает появления навигационной поверхности.

        float distance = Vector3.Distance(transform.position, player.position); // Вычисляет расстояние до игрока.
        bool visible = distance <= sightDistance && !Physics.Linecast( // Ищет преграду на прямой между объектами.
            transform.position, player.position, sightObstacles, QueryTriggerInteraction.Ignore); // Учитывает только заслоняющие поверхности.

        if (visible) // Начинает или продолжает погоню, пока игрок видим.
            agent.SetDestination(player.position); // Прокладывает путь к текущей позиции игрока.
        else // Возвращается к маршруту, если цель за стеной или далеко.
            Patrol(); // Выбирает очередную точку патруля.

        timer += Time.deltaTime; // Прибавляет к таймеру время, прошедшее за кадр.

        if (visible && distance < damageDistance && timer >= attackCooldown) // Разрешает атаку, когда игрок достаточно близко и пауза уже прошла.
        { // Начало блока условия.
            PlayerController pc = player.GetComponent<PlayerController>(); // Получает компонент игрока, который обрабатывает урон.
            pc.TakeDamage(damage); // Передаёт игроку урон от одной атаки.

            timer = 0f; // Сбрасывает таймер, начиная новую паузу между атаками.
        } // Конец блока условия.
    } // Конец блока метода Update.

    void Patrol() // Ведёт агента по замкнутому маршруту.
    { // Начало блока метода Patrol.
        if (patrolPoints == null || patrolPoints.Length == 0) // Поддерживает сцены без маршрута.
            return; // Оставляет агента без очередной точки.

        Transform point = patrolPoints[patrolIndex]; // Читает выбранную точку.
        Vector3 offset = point.position - transform.position; // Вычисляет смещение до неё.
        offset.y = 0f; // Сравнивает только положение на плоскости уровня.
        if (offset.sqrMagnitude < 0.36f) // Считает точку достигнутой в пределах 0,6 единицы.
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length; // Переходит к следующей точке с возвратом в начало списка.
        agent.SetDestination(patrolPoints[patrolIndex].position); // Передаёт агенту цель маршрута.
    } // Конец блока метода Patrol.
} // Конец блока класса.