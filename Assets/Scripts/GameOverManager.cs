using System.Collections; // Импортирует необобщённые коллекции и IEnumerator, здесь они не используются.
using System.Collections.Generic; // Импортирует обобщённые коллекции, хотя этот скрипт их не использует.
using UnityEngine; // Подключает основные типы и компоненты Unity.
using UnityEngine.SceneManagement; // Подключает API загрузки сцен Unity.
using UnityEngine.UI; // Подключает компоненты интерфейса Unity UI.

public class GameOverManager : MonoBehaviour // Компонент показывает итог раунда и обрабатывает повторный запуск.
{ // Начало блока класса.
    public Text finalScoreText; // Текстовый элемент, в котором отображается результат.

    void Start() // Unity вызывает метод, когда экран результата начинает работу.
    { // Начало блока метода Start.
        finalScoreText.text = "Score: " + GameManager.instance.score; // Читает сохранённые очки из общего менеджера и выводит их на экран.
    } // Конец блока метода Start.

    public void Restart() // Метод для кнопки повторного запуска.
    { // Начало блока метода Restart.
        UnityEngine.SceneManagement.SceneManager.LoadScene("Game"); // Снова загружает игровую сцену для нового раунда.
    } // Конец блока метода Restart.
} // Конец блока класса.