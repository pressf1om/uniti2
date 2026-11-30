using UnityEngine; // Подключает основные типы и компоненты Unity.
using UnityEngine.UI; // Подключает компоненты интерфейса Unity UI.

public class UIManager : MonoBehaviour // Компонент обновляет счёт и шкалу здоровья в игровом интерфейсе.
{ // Начало блока класса.
    [SerializeField] PlayerController player; // Ссылка на контроллер игрока, которую можно назначить в инспекторе.
    public Text scoreText; // Текстовый элемент для отображения очков.
    public Slider healthBar; // Шкала, показывающая текущее здоровье.

    void Update() // Unity вызывает метод каждый кадр, чтобы интерфейс следовал за состоянием игрока.
    { // Начало блока метода Update.
        int score = player.IsSpawned ? player.networkScore.Value : player.score; // Берёт сетевой счёт для созданного в сети игрока и локальный счёт для одиночной игры.
        scoreText.text = "Score: " + score; // Выводит выбранный счёт с подписью Score.
        healthBar.value = player.health; // Передаёт текущее здоровье на шкалу.
    } // Конец блока метода Update.
} // Конец блока класса.
