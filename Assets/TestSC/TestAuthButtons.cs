using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TestAuthButtons : MonoBehaviour
{
    [Header("Поля ввода (можно оставить пустыми)")]
    public TMP_InputField emailField;
    public TMP_InputField passwordField;
    public TMP_InputField displayNameField;

    [Header("Кнопки")]
    public Button loginButton;
    public Button registerButton;
    public Button getProgressButton;
    public Button saveProgressButton;
    public Button logoutButton;

    [Header("Статус")]
    public TextMeshProUGUI statusText;

    private void Start()
    {
        // Подписываем кнопки
        if (loginButton != null) loginButton.onClick.AddListener(OnLoginClicked);
        if (registerButton != null) registerButton.onClick.AddListener(OnRegisterClicked);
        if (getProgressButton != null) getProgressButton.onClick.AddListener(OnGetProgressClicked);
        if (saveProgressButton != null) saveProgressButton.onClick.AddListener(OnSaveProgressClicked);
        if (logoutButton != null) logoutButton.onClick.AddListener(OnLogoutClicked);

        // Можно сразу попробовать автологин
        AuthService.Instance.TryAutoLogin(
            onSuccess: () => SetStatus("Автологин успешен: " + AuthService.Instance.CurrentUser.displayName),
            onFail: () => SetStatus("Нужно войти")
        );
    }

    private void OnLoginClicked()
    {
        string email = emailField != null ? emailField.text : "test@test.com";
        string password = passwordField != null ? passwordField.text : "Password123!";

        SetStatus("Выполняется вход...");

        AuthService.Instance.Login(email, password,
            onSuccess: () => SetStatus("Успешный вход! Пользователь: " + AuthService.Instance.CurrentUser.displayName),
            onError: (err) => SetStatus("Ошибка входа: " + err)
        );
    }

    private void OnRegisterClicked()
    {
        string email = emailField != null ? emailField.text : "test@test.com";
        string password = passwordField != null ? passwordField.text : "Password123!";
        string displayName = displayNameField != null ? displayNameField.text : "TestPlayer";

        SetStatus("Регистрация...");

        AuthService.Instance.Register(email, password, displayName,
            onSuccess: () => SetStatus("Регистрация успешна!"),
            onError: (err) => SetStatus("Ошибка регистрации: " + err)
        );
    }

    private void OnGetProgressClicked()
    {
        SetStatus("Загружаем прогресс...");

        ApiClient.Instance.GetProgress(
            onSuccess: (progress) =>
            {
                SetStatus($"Прогресс загружен\nМеталл: {progress.metalAmount}\nДерево: {progress.woodAmount}");
            },
            onError: (err) => SetStatus("Ошибка загрузки прогресса: " + err)
        );
    }

    private void OnSaveProgressClicked()
    {
        // Создаём тестовый прогресс
        var testProgress = new ProgressDto
        {
            metalAmount = 12345,
            woodAmount = 6789,
            essenceAmount = 42,
            lastUpdatedUnix = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };

        SetStatus("Сохраняем прогресс...");

        ApiClient.Instance.SaveProgress(testProgress,
            onSuccess: () => SetStatus("Прогресс успешно сохранён!"),
            onError: (err) => SetStatus("Ошибка сохранения: " + err)
        );
    }

    private void OnLogoutClicked()
    {
        AuthService.Instance.Logout();
        SetStatus("Вы вышли из аккаунта");
    }

    private void SetStatus(string text)
    {
        Debug.Log(text);
        if (statusText != null)
            statusText.text = text;
    }
}