using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CollectGame.Course
{
    public sealed class CourseNetworkManager : NetworkManager
    {
        [SerializeField] Rigidbody sharedCube;

        string address = "localhost";
        string connectionStatus = "Выбери Host или Client.";

        public Rigidbody SharedCube => sharedCube;

        public override void OnClientConnect()
        {
            base.OnClientConnect();
            connectionStatus = "Подключено.";
        }

        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            connectionStatus = "Соединение закрыто.";
        }

        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16, 16, 345, 240), GUI.skin.box);
            GUILayout.Label("CollectGame — сетевая арена (Mirror / KCP)");
            GUILayout.Label(connectionStatus);

            if (!NetworkServer.active && !NetworkClient.active)
            {
                GUILayout.Label("Адрес компьютера Host");
                address = GUILayout.TextField(address, 253);
                if (GUILayout.Button("Host"))
                {
                    connectionStatus = "Запуск хоста…";
                    StartHost();
                }

                if (GUILayout.Button("Client") && !string.IsNullOrWhiteSpace(address))
                {
                    networkAddress = address.Trim();
                    connectionStatus = "Подключение…";
                    StartClient();
                }
            }
            else
            {
                GUILayout.Label("WASD / стрелки — играть своим персонажем");
                GUILayout.Label("E — толкнуть куб вблизи");
                CourseNetworkPlayer player = NetworkClient.localPlayer != null
                    ? NetworkClient.localPlayer.GetComponent<CourseNetworkPlayer>()
                    : null;
                if (player != null)
                    GUILayout.Label($"Сервер принял пакетов: {player.AcceptedInputs}");

                if (NetworkServer.active && NetworkClient.active)
                    GUILayout.Label($"Игроки на сервере: {numPlayers}");
            }

            if (GUILayout.Button("В главное меню"))
            {
                if (NetworkServer.active && NetworkClient.active)
                    StopHost();
                else if (NetworkClient.active)
                    StopClient();
                else if (NetworkServer.active)
                    StopServer();

                SceneManager.LoadScene("Menu");
            }

            GUILayout.EndArea();
        }
    }
}
