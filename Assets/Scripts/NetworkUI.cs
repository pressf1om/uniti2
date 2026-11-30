using System.Collections; // Импортирует необобщённые коллекции и IEnumerator, здесь они не используются.
using System.Collections.Generic; // Импортирует обобщённые коллекции, хотя этот скрипт их не использует.
using Unity.Netcode; // Подключает API Unity Netcode for GameObjects.
using UnityEngine; // Подключает основные типы и компоненты Unity.

public class NetworkUI : MonoBehaviour // Компонент связывает кнопки сетевого режима с NetworkManager.
{ // Начало блока класса.
    public void StartHost() // Метод для кнопки Host.
    { // Начало блока метода StartHost.
        NetworkManager.Singleton.StartHost(); // Просит общий NetworkManager запустить сервер и локального клиента в одном экземпляре игры.
    } // Конец блока метода StartHost.

    public void StartClient() // Метод для кнопки Client.
    { // Начало блока метода StartClient.
        NetworkManager.Singleton.StartClient(); // Просит общий NetworkManager запустить клиент и подключиться к настроенному серверу.
    } // Конец блока метода StartClient.
} // Конец блока класса.