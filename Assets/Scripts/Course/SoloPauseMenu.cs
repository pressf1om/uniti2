using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // Читает Escape через Input System.

namespace CollectGame.Course
{
    public sealed class SoloPauseMenu : MonoBehaviour
    {
        [SerializeField] DisplaySettingsMenu settings; // Меню настроек одиночного режима.
        float previousTimeScale;
        bool paused;

        void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame != true) // Открывает или закрывает паузу одним нажатием Esc.
                return;

            if (paused)
                Resume();
            else
            {
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
                paused = true;
            }
        }

        void OnGUI()
        {
            if (!paused)
                return;

            GUILayout.BeginArea(new Rect((Screen.width - 280) / 2f, (Screen.height - 145) / 2f, 280, 145), GUI.skin.box);
            GUILayout.Label("Пауза");
            if (GUILayout.Button("Продолжить"))
                Resume();
            if (settings != null && GUILayout.Button("Настройки"))
                settings.Toggle();
            if (GUILayout.Button("В главное меню"))
            {
                Resume();
                SceneManager.LoadScene("Menu");
            }
            if (GUILayout.Button("Выйти из игры"))
            {
                Resume();
                Application.Quit();
            }
            GUILayout.EndArea();
        }

        void OnDisable()
        {
            Resume();
        }

        void Resume()
        {
            if (!paused)
                return;

            if (settings != null)
                settings.Close();
            Time.timeScale = previousTimeScale;
            paused = false;
        }
    }
}
