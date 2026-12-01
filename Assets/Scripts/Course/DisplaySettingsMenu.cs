using UnityEngine;

namespace CollectGame.Course
{
    public sealed class DisplaySettingsMenu : MonoBehaviour
    {
        const string VolumeKey = "CollectGame.MasterVolume";
        const string QualityKey = "CollectGame.Quality";
        const string FullscreenKey = "CollectGame.Fullscreen";
        const string WidthKey = "CollectGame.ScreenWidth";
        const string HeightKey = "CollectGame.ScreenHeight";
        const string MusicKey = "CollectGame.MusicVolume"; // Хранит настройку громкости музыки.
        const string MouseKey = "CollectGame.MouseSensitivity"; // Хранит чувствительность обзора.
        public static float MusicVolume { get; private set; } = 0.22f; // Общая громкость фоновой дорожки.
        public static float MouseSensitivity { get; private set; } = 0.12f; // Градусы поворота на единицу смещения мыши.
        bool open;

        public void Toggle()
        {
            if (open)
                Close();
            else
                open = true;
        }

        public void Close() // Закрывает окно и сохраняет выбранные настройки.
        {
            if (!open)
                return;
            open = false;
            PlayerPrefs.Save();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Restore()
        {
            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 0.22f));
            MouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(MouseKey, 0.12f), 0.03f, 0.35f);
            AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
            string[] levels = QualitySettings.names;
            if (levels.Length > 0)
            {
                int savedQuality = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
                QualitySettings.SetQualityLevel(Mathf.Clamp(savedQuality, 0, levels.Length - 1));
            }
            if (PlayerPrefs.HasKey(FullscreenKey))
            {
                Screen.SetResolution(
                    PlayerPrefs.GetInt(WidthKey, Screen.width),
                    PlayerPrefs.GetInt(HeightKey, Screen.height),
                    PlayerPrefs.GetInt(FullscreenKey) != 0);
            }
        }

        void OnGUI()
        {
            if (!open)
                return;

            GUILayout.BeginArea(new Rect(16, 16, 300, 305), GUI.skin.box);
            GUILayout.Label("Настройки");
            GUILayout.Label($"Громкость: {AudioListener.volume:P0}");
            float volume = GUILayout.HorizontalSlider(AudioListener.volume, 0f, 1f);
            if (!Mathf.Approximately(volume, AudioListener.volume))
            {
                AudioListener.volume = volume;
                PlayerPrefs.SetFloat(VolumeKey, volume);
            }

            GUILayout.Label($"Музыка: {MusicVolume:P0}"); // Показывает громкость фонового трека.
            float music = GUILayout.HorizontalSlider(MusicVolume, 0f, 1f); // Меняет громкость музыки отдельно.
            if (!Mathf.Approximately(music, MusicVolume)) // Проверяет, сдвинулся ли ползунок.
            {
                MusicVolume = music; // Обновляет значение для источника.
                PlayerPrefs.SetFloat(MusicKey, music); // Запоминает настройку.
            }

            GUILayout.Label($"Чувствительность мыши: {MouseSensitivity:F2}"); // Показывает текущую чувствительность.
            float sensitivity = GUILayout.HorizontalSlider(MouseSensitivity, 0.03f, 0.35f); // Меняет угол обзора на единицу движения.
            if (!Mathf.Approximately(sensitivity, MouseSensitivity)) // Проверяет изменение.
            {
                MouseSensitivity = sensitivity; // Применяет значение к камере.
                PlayerPrefs.SetFloat(MouseKey, sensitivity); // Запоминает настройку.
            }

            string[] levels = QualitySettings.names;
            if (levels.Length > 0 && GUILayout.Button($"Качество: {levels[QualitySettings.GetQualityLevel()]}"))
            {
                int level = (QualitySettings.GetQualityLevel() + 1) % levels.Length;
                QualitySettings.SetQualityLevel(level);
                PlayerPrefs.SetInt(QualityKey, level);
            }

            Resolution[] modes = Screen.resolutions;
            bool fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) != 0;
            if (GUILayout.Button(fullscreen ? "Перейти в окно" : "На весь экран"))
                ApplyDisplay(Screen.width, Screen.height, !fullscreen);

            if (modes.Length > 0 && GUILayout.Button($"Разрешение: {Screen.width} × {Screen.height}"))
            {
                int index = System.Array.FindLastIndex(modes, mode =>
                    mode.width == Screen.width && mode.height == Screen.height);
                Resolution next = modes[(index + 1) % modes.Length];
                ApplyDisplay(next.width, next.height, fullscreen);
            }

            if (GUILayout.Button("Закрыть"))
                Close();
            GUILayout.EndArea();
        }

        static void ApplyDisplay(int width, int height, bool fullscreen)
        {
            Screen.SetResolution(width, height, fullscreen);
            PlayerPrefs.SetInt(WidthKey, width);
            PlayerPrefs.SetInt(HeightKey, height);
            PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
