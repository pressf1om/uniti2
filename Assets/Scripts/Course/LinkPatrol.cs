using System.Collections; // Подключает IEnumerator для корутины прыжка.
using UnityEngine; // Подключает компоненты и математические операции.
using UnityEngine.AI; // Подключает агент навигации и данные перехода.

namespace CollectGame.Course // Объединяет компоненты учебных режимов.
{ // Начало пространства имён.
    [RequireComponent(typeof(NavMeshAgent))] // Объявляет навигационного агента обязательным.
    public sealed class LinkPatrol : MonoBehaviour // Водит патрульного между двумя островами NavMesh.
    { // Начало класса.
        [SerializeField] Transform firstPoint; // Задаёт цель на первой платформе.
        [SerializeField] Transform secondPoint; // Задаёт цель на второй платформе.
        NavMeshAgent agent; // Кэширует ссылку на навигационного агента.
        bool towardsSecond = true; // На старте NPC идёт ко второй платформе.
        bool crossing; // Блокирует смену маршрута во время прыжка.

        void Awake() // Подготавливает агента до первого кадра.
        { // Начало метода.
            agent = GetComponent<NavMeshAgent>(); // Получает компонент на этом объекте.
            agent.autoTraverseOffMeshLink = false; // Позволяет скрипту задавать форму прыжка.
        } // Конец метода.

        void Update() // Продолжает патруль по мере достижения целей.
        { // Начало метода.
            if (!agent.isOnNavMesh || crossing) // Учитывает отсутствие поверхности и активный переход.
                return; // Ждёт следующего кадра.

            if (agent.isOnOffMeshLink) // Определяет, что маршрут дошёл до разрыва.
            { // Начало обработки перехода.
                StartCoroutine(CrossGap()); // Начинает движение по дуге.
                return; // Откладывает выбор следующей цели до посадки.
            } // Конец обработки перехода.

            Transform goal = towardsSecond ? secondPoint : firstPoint; // Берёт текущую точку маршрута.
            if (Vector3.Distance(transform.position, goal.position) < 0.38f) // Проверяет достижение платформы.
            { // Начало смены цели.
                towardsSecond = !towardsSecond; // Выбирает обратное направление.
                goal = towardsSecond ? secondPoint : firstPoint; // Получает новую точку назначения.
            } // Конец смены цели.
            if (!agent.pathPending && (!agent.hasPath || (agent.destination - goal.position).sqrMagnitude > 0.15f)) // Запрашивает путь только при новой цели или потере старого пути.
                agent.SetDestination(goal.position); // Планирует маршрут с учётом NavMesh Link.
        } // Конец метода.

        IEnumerator CrossGap() // Проходит ссылку по параболической дуге.
        { // Начало корутины.
            crossing = true; // Устанавливает флаг до первого ожидания.
            Vector3 from = transform.position; // Берёт текущую мировую позицию.
            Vector3 to = agent.currentOffMeshLinkData.endPos + Vector3.up * agent.baseOffset; // Переводит конечную точку поверхности в позицию объекта.
            const float duration = 0.68f; // Задаёт время полёта в секундах.
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime) // Меняет положение один раз за кадр.
            { // Начало кадра прыжка.
                float progress = elapsed / duration; // Преобразует секунды в долю перехода.
                transform.position = Vector3.Lerp(from, to, progress) + Vector3.up * (4f * progress * (1f - progress)); // Добавляет высоту дуги поверх прямой траектории.
                yield return null; // Продолжает на следующем кадре.
            } // Конец цикла прыжка.
            transform.position = to; // Ставит NPC точно на точку посадки.
            agent.CompleteOffMeshLink(); // Возвращает агенту управление на другой платформе.
            crossing = false; // Разрешает дальнейшее патрулирование.
        } // Конец корутины.
    } // Конец класса.
} // Конец пространства имён.
