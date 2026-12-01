using System.Collections; // Импортирует необобщённые коллекции и IEnumerator, здесь они не используются.
using System.Collections.Generic; // Импортирует обобщённые коллекции, хотя этот скрипт их не использует.
using UnityEngine; // Подключает основные типы и компоненты Unity.
using UnityEngine.SceneManagement; // Подключает API загрузки сцен Unity.

public class MenuManager : MonoBehaviour // Компонент обрабатывает кнопки главного меню.
{ // Начало блока класса.
    public void StartGame() // Метод для кнопки начала игры.
    { // Начало блока метода StartGame.
        SceneManager.LoadScene("Game"); // Загружает сцену Game вместо главного меню.
    } // Конец блока метода StartGame.

    public void StartMultiplayer() // Открывает отдельную сетевую сцену.
    { // Начало метода StartMultiplayer.
        SceneManager.LoadScene("Multiplayer_01"); // Загружает арену с Mirror.
    } // Конец метода StartMultiplayer.

    public void StartVr() // Открывает учебную VR-сцену.
    { // Начало метода StartVr.
        SceneManager.LoadScene("VR_01"); // Загружает тир с XR Interaction Toolkit.
    } // Конец метода StartVr.

    public void ExitGame() // Метод для кнопки выхода из игры.
    { // Начало блока метода ExitGame.
        Application.Quit(); // Запрашивает завершение приложения в собранной игре.
    } // Конец блока метода ExitGame.
} // Конец блока класса.