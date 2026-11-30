using UnityEngine; // Подключает основные типы и компоненты Unity.

public class Coin : Collectable // Реализует поведение собираемой монеты на основе абстрактного Collectable.
{ // Начало блока класса.
    public GameObject effectPrefab; // Префаб эффекта, создаваемого в точке подбора монеты.
    public AudioClip collectSound; // Аудиоклип, который проигрывается при подборе.

    bool collected; // Отмечает, собрана ли монета, чтобы повторное столкновение не дало лишнее очко.

    public override void Collect(PlayerController player) // Пытается начислить очко указанному игроку и воспроизвести эффект подбора.
    { // Начало блока метода Collect.
        if (collected || !player.TryCollectCoin()) // Проверяет, что монета ещё не собрана и игрок может получить очко.
            return; // Прерывает подбор, если он уже обработан или игроку нельзя начислить очко.

        collected = true; // Сразу помечает монету собранной, пока объект ещё существует в сцене.
        Debug.Log("Score: " + player.score); // Записывает обновлённый счёт игрока в консоль Unity.

        if (effectPrefab != null) // Проверяет, назначен ли префаб эффекта.
            Instantiate(effectPrefab, transform.position, Quaternion.identity); // Создаёт эффект в позиции монеты без дополнительного поворота.

        if (collectSound != null) // Проверяет, назначен ли звук подбора.
        { // Начало блока условия.
            float volume = Random.Range(0.5f, 1f); // Выбирает случайную громкость от половины до полной.
            AudioSource.PlayClipAtPoint(collectSound, transform.position, volume); // Проигрывает звук в точке подбора через временный источник звука.
        } // Конец блока условия.

        Destroy(gameObject); // Удаляет объект монеты из сцены после подбора.
    } // Конец блока метода Collect.

    void OnTriggerEnter(Collider other) // Unity вызывает метод, когда другой коллайдер входит в триггер монеты.
    { // Начало блока метода OnTriggerEnter.
        if (other.TryGetComponent(out PlayerController player)) // Ищет контроллер игрока на объекте вошедшего коллайдера.
            Collect(player); // Передаёт в логику подбора именно того игрока, который коснулся монеты.
    } // Конец блока метода OnTriggerEnter.
} // Конец блока класса.
