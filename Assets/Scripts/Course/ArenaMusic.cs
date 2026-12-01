using UnityEngine; // Подключает MonoBehaviour и AudioSource.

namespace CollectGame.Course // Объединяет компоненты учебных режимов.
{ // Начало пространства имён.
    [RequireComponent(typeof(AudioSource))] // Требует источник для фоновой дорожки.
    public sealed class ArenaMusic : MonoBehaviour // Связывает громкость фоновой дорожки с настройкой.
    { // Начало класса.
        AudioSource source; // Хранит источник музыки.
        void Awake() => source = GetComponent<AudioSource>(); // Получает ссылку перед первым кадром.
        void Update() => source.volume = DisplaySettingsMenu.MusicVolume; // Применяет настройку при изменении ползунка.
    } // Конец класса.
} // Конец пространства имён.
