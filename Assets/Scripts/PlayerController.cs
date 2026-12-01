using Unity.Netcode; // Подключает API Unity Netcode for GameObjects.
using UnityEngine; // Подключает основные типы и компоненты Unity.
using UnityEngine.SceneManagement; // Подключает API загрузки сцен Unity.

[RequireComponent(typeof(Rigidbody))] // Объявляет Rigidbody обязательным компонентом объекта игрока.
public class PlayerController : NetworkBehaviour // Компонент управляет игроком и наследует сетевые свойства от NetworkBehaviour.
{ // Начало блока класса.
    public float speed = 5f; // Задаёт скорость движения в единицах сцены за секунду.
    public NetworkVariable<int> networkScore = new(0); // Создаёт сетевую переменную счёта с начальным значением ноль.
    public int health = 100; // Хранит текущее здоровье игрока и начинает со 100.
    public int score; // Хранит количество собранных монет в текущем раунде.
    [SerializeField] float jumpSpeed = 5f; // Задаёт начальную вертикальную скорость прыжка.
    [SerializeField] float arenaHalfSize = 9f; // Задаёт половину ширины и глубины игровой зоны и доступна в инспекторе.

    CollectGame.Course.SoloStamina stamina; // Даёт бег и выносливость, если компонент назначен в одиночной сцене.
    CollectGame.Course.SoloView soloView; // Читает новый ввод и переводит его в направление выбранной камеры.
    Rigidbody body; // Хранит ссылку на физическое тело игрока.
    bool jumpQueued; // Хранит нажатие пробела до следующего шага физики.
    bool isDead; // Отмечает завершение раунда для этого игрока, в том числе при сборе всех монет.

    public bool IsGrounded => Physics.Raycast(body.position, Vector3.down, 1.12f, ~0, QueryTriggerInteraction.Ignore); // Проверяет опору для прыжка и анимации.

    void Awake() // Unity вызывает метод при инициализации объекта игрока.
    { // Начало блока метода Awake.
        TryGetComponent(out soloView); // Ищет компонент управления камерой одиночной сцены.
        TryGetComponent(out stamina); // Ищет необязательный компонент выносливости игрока.
        body = GetComponent<Rigidbody>(); // Получает Rigidbody с объекта игрока и сохраняет ссылку.
    } // Конец блока метода Awake.

    void Update() // Считывает одиночное нажатие между шагами физики.
    { // Начало блока метода Update.
        if (stamina != null && Time.timeScale > 0f && (soloView != null ? soloView.JumpPressed : Input.GetKeyDown(KeyCode.Space))) // Принимает пробел в активном одиночном режиме.
            jumpQueued = true; // Сохраняет запрос до обработки физикой.
    } // Конец блока метода Update.

    void FixedUpdate() // Unity вызывает метод на каждом фиксированном шаге физики.
    { // Начало блока метода FixedUpdate.
        bool canMove = IsSpawned // Выбирает правило управления в зависимости от того, создан ли игрок в сети.
            ? IsOwner // Сетевым экземпляром управляет только его владелец.
            : NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening; // Вне сети управление доступно, пока менеджер не ведёт сетевую сессию.

        bool jump = jumpQueued; // Забирает накопившийся запрос на прыжок.
        jumpQueued = false; // Погашает его после одного шага.

        if (!canMove) // Проверяет, разрешено ли текущему экземпляру обрабатывать управление.
            return; // Выходит из физического обновления, если движение этого объекта управляется извне.

        Vector3 move = Vector3.zero; // Останавливает управление после завершения раунда.
        if (!isDead) // Читает ввод, пока персонаж может двигаться.
            move = soloView != null ? soloView.ReadMovement() : new Vector3( // Одиночная арена использует Input System.
                Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")); // Остальные экземпляры поддерживают прежние оси.
        Vector3 position = body.position; // Берёт текущую позицию из физического тела.
        float step = Time.fixedDeltaTime; // Получает длительность одного шага физики в секундах.
        float movementSpeed = !isDead && stamina != null ? stamina.EvaluateSpeed(move, speed, step) : speed; // Учитывает множитель бега и расход выносливости.
        Vector3 target = position + Vector3.ClampMagnitude(move, 1f) * (movementSpeed * step); // Вычисляет целевую позицию, сохраняя одинаковую максимальную скорость по прямой и диагонали.
        target.x = Mathf.Clamp(target.x, -arenaHalfSize, arenaHalfSize); // Ограничивает целевую координату X боковыми границами арены.
        target.z = Mathf.Clamp(target.z, -arenaHalfSize, arenaHalfSize); // Ограничивает целевую координату Z передней и задней границами арены.

        Vector3 velocity = (target - position) / step; // Переводит требуемое перемещение за один шаг в скорость.
        velocity.y = body.linearVelocity.y; // Сохраняет текущую вертикальную скорость, чтобы продолжала действовать гравитация.
        if (jump && !isDead && IsGrounded) // Проверяет землю под капсулой.
            velocity.y = jumpSpeed; // Придаёт телу вертикальную скорость, сохраняя гравитацию на следующих шагах.
        body.linearVelocity = velocity; // Применяет рассчитанную скорость к физическому телу игрока.
    } // Конец блока метода FixedUpdate.

    public bool TryCollectCoin() // Пытается начислить очко и сообщает вызывающему коду, удалось ли это.
    { // Начало блока метода TryCollectCoin.
        if (isDead || (IsSpawned && !IsServer)) // Запрещает подбор после завершения раунда и на экземпляре клиента для сетевого объекта.
            return false; // Сообщает, что монету нельзя засчитать.

        score++; // Начисляет одно очко за собранную монету.
        if (IsSpawned) // Проверяет, создан ли объект игрока в сетевой сессии.
            networkScore.Value = score; // Публикует обновлённый счёт через сетевую переменную.

        if (score >= GameManager.instance.coinsToWin) // Сравнивает счёт с количеством монет, необходимым для завершения раунда.
            EndRound(); // Завершает раунд, если собрано нужное количество монет.

        return true; // Подтверждает успешное начисление очка.
    } // Конец блока метода TryCollectCoin.

    public void TakeDamage(int damage) // Принимает количество урона от противника или другого источника.
    { // Начало блока метода TakeDamage.
        if (isDead) // Проверяет, не завершён ли раунд у этого игрока.
            return; // Пропускает урон после завершения раунда.

        health = Mathf.Max(0, health - damage); // Вычитает урон и ограничивает здоровье снизу нулём.
        if (health == 0) // Проверяет, исчерпано ли здоровье.
            EndRound(); // Завершает раунд, если здоровья больше нет.
    } // Конец блока метода TakeDamage.

    void EndRound() // Фиксирует завершение раунда и готовит переход к результату.
    { // Начало блока метода EndRound.
        isDead = true; // Помечает игрока выбывшим из активной игры.
        GameManager.instance.score = score; // Записывает итоговый счёт в менеджер, который переживает смену сцен.
        Invoke(nameof(LoadGameOver), 2f); // Планирует вызов метода загрузки результата через две секунды игрового времени.
    } // Конец блока метода EndRound.

    void LoadGameOver() // Метод перехода на экран результата.
    { // Начало блока метода LoadGameOver.
        SceneManager.LoadScene("GameOver"); // Загружает сцену GameOver.
    } // Конец блока метода LoadGameOver.
} // Конец блока класса.
