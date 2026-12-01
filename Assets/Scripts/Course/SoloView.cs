using UnityEngine; // Подключает камеру, трансформации и управление курсором.
using UnityEngine.InputSystem; // Даёт доступ к клавиатуре и мыши через Input System.

namespace CollectGame.Course // Объединяет компоненты учебных режимов.
{ // Начало пространства имён.
    public sealed class SoloView : MonoBehaviour // Переключает камеру одиночной арены и читает её управление.
    { // Начало класса.
        [SerializeField] Camera arenaCamera; // Камера с исходным общим планом.
        [SerializeField] Camera eyeCamera; // Камера на высоте глаз.
        [SerializeField] Renderer playerMesh; // Модель, которую скрываем при взгляде от первого лица.
        [SerializeField] Canvas worldHud; // Исходный HUD над персонажем.
        [SerializeField] PlayerController player; // Источник очков и здоровья для экранного HUD.
        [SerializeField] SoloStamina stamina; // Источник выносливости для экранного HUD.
        float yaw; // Угол поворота вокруг вертикали в градусах.
        float pitch; // Угол наклона взгляда в градусах.
        bool firstPerson; // Запоминает выбранную камеру.

        public bool JumpPressed => Keyboard.current?.spaceKey.wasPressedThisFrame == true; // Считывает одиночное нажатие прыжка.

        public Vector3 ReadMovement() // Возвращает горизонтальное направление в мировых координатах.
        { // Начало метода.
            Keyboard keyboard = Keyboard.current; // Получает активную клавиатуру.
            if (keyboard == null) // Учитывает запуск без клавиатуры.
                return Vector3.zero; // Оставляет игрока на месте.

            float x = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f) - // Нажатие вправо добавляет единицу.
                      (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f); // Нажатие влево вычитает единицу.
            float z = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f) - // Нажатие вперёд добавляет единицу.
                      (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f); // Нажатие назад вычитает единицу.
            Vector3 direction = new(x, 0f, z); // Собирает вектор движения по плоскости.
            return firstPerson ? Quaternion.Euler(0f, yaw, 0f) * direction : direction; // При первом лице поворачивает движение по направлению взгляда.
        } // Конец метода.

        void LateUpdate() // Обновляет взгляд после обычной логики кадра.
        { // Начало метода.
            bool active = Application.isFocused && Time.timeScale > 0f; // Мышь нужна только в активной игре вне паузы.
            if (active && Keyboard.current?.vKey.wasPressedThisFrame == true) // Проверяет нажатие V.
                SetFirstPerson(!firstPerson); // Переключает камеру.

            bool capture = active && firstPerson; // Захватывает мышь только при управлении от первого лица.
            SetCursor(capture); // Применяет видимость и захват курсора.
            if (!capture || Mouse.current == null) // Учитывает паузу, потерю фокуса и запуск без мыши.
                return; // Сохраняет предыдущий угол.

            Vector2 motion = Mouse.current.delta.ReadValue() * DisplaySettingsMenu.MouseSensitivity; // Переводит смещение мыши в изменение угла.
            yaw = Mathf.Repeat(yaw + motion.x, 360f); // Удерживает горизонтальный угол в пределах оборота.
            pitch = Mathf.Clamp(pitch - motion.y, -75f, 75f); // Ограничивает наклон вверх и вниз.
            eyeCamera.transform.rotation = Quaternion.Euler(pitch, yaw, 0f); // Поворачивает камеру без наклона горизонта.
        } // Конец метода.

        void SetFirstPerson(bool value) // Меняет активную камеру и её тег.
        { // Начало метода.
            firstPerson = value; // Запоминает выбранный вид.
            arenaCamera.enabled = !value; // Выключает общий план при первом лице.
            arenaCamera.tag = value ? "Untagged" : "MainCamera"; // Возвращает тег общей камере при выходе из первого лица.
            eyeCamera.enabled = value; // Включает камеру на уровне глаз.
            eyeCamera.tag = value ? "MainCamera" : "Untagged"; // Даёт Camera.main ссылку на включённую камеру.
            worldHud.enabled = !value; // Скрывает HUD над капсулой при первом лице.
            playerMesh.enabled = !value; // Убирает свою капсулу из поля зрения.
        } // Конец метода.

        void OnGUI() // Рисует экранные показатели в режиме от первого лица.
        { // Начало метода.
            if (!firstPerson) // Общий план использует существующий Canvas.
                return; // Скрывает дублирующий интерфейс.

            GUILayout.BeginArea(new Rect(Screen.width - 208, 16, 192, 112), GUI.skin.box); // Размещает панель справа вверху.
            GUILayout.Label($"Очки: {player.score}"); // Показывает счёт текущего раунда.
            GUILayout.Label($"Здоровье: {player.health}"); // Показывает здоровье числом.
            Rect bar = GUILayoutUtility.GetRect(160, 8); // Выделяет место под шкалу.
            GUI.DrawTexture(bar, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, Color.gray, 0f, 0f); // Рисует фон шкалы.
            bar.width *= Mathf.Clamp01(player.health / 100f); // Оставляет долю шкалы, равную здоровью.
            GUI.DrawTexture(bar, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, Color.green, 0f, 0f); // Рисует заполненную часть.
            GUILayout.Label($"Выносливость: {Mathf.CeilToInt(stamina.Value)}%"); // Показывает остаток выносливости.
            GUILayout.EndArea(); // Завершает панель.
        } // Конец метода.

        void OnDisable() // Unity вызывает метод при отключении объекта или выгрузке сцены.
        { // Начало метода.
            if (arenaCamera != null && eyeCamera != null && worldHud != null && playerMesh != null) // При смене сцены камеры уже могут быть выгружены.
                SetFirstPerson(false); // Восстанавливает исходный вид при отключении во время игры.
            SetCursor(false); // Освобождает курсор для меню.
        } // Конец метода.

        static void SetCursor(bool capture) // Синхронизирует захват и видимость курсора.
        { // Начало метода.
            CursorLockMode desired = capture ? CursorLockMode.Locked : CursorLockMode.None; // Выбирает требуемый режим.
            if (Cursor.lockState != desired) // Сравнивает с текущим системным состоянием.
                Cursor.lockState = desired; // Меняет режим только при необходимости.
            Cursor.visible = !capture; // Показывает курсор вне управления камерой.
        } // Конец метода.
    } // Конец класса.
} // Конец пространства имён.
