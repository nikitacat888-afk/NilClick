// Scripts/Network/ApiClient.cs
using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiClient : MonoBehaviour
{
    public static ApiClient Instance { get; private set; }

    [Header("Настройки")]
    [Tooltip("Пример: http://localhost:5241/api   (без слэша в конце)")]
    public string baseUrl = "http://localhost:5023/api";

    public float timeout = 15f;

    private string _token;

    public bool IsLoggedIn => !string.IsNullOrEmpty(_token);

    // ==================== ЖИЗНЕННЫЙ ЦИКЛ ====================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _token = PlayerPrefs.GetString("auth_token", "");
    }

    // ==================== УПРАВЛЕНИЕ ТОКЕНОМ ====================

    public void SetToken(string token)
    {
        _token = token ?? "";
        PlayerPrefs.SetString("auth_token", _token);
        PlayerPrefs.Save();
    }

    public void ClearToken()
    {
        _token = "";
        PlayerPrefs.DeleteKey("auth_token");
        PlayerPrefs.Save();
    }

    // ==================== АВТОРИЗАЦИЯ ====================

    public void Login(string email, string password,
                      Action<AuthResponse> onSuccess, Action<string> onError)
    {
        var body = new LoginRequest
        {
            email = email?.Trim(),
            password = password
        };

        StartCoroutine(SendRequest<AuthResponse>(
            "POST",
            "/auth/login",
            body,
            response =>
            {
                SetToken(response.token);
                onSuccess?.Invoke(response);
            },
            onError,
            requireAuth: false
        ));
    }

    public void Register(string email, string password, string displayName,
                         Action<AuthResponse> onSuccess, Action<string> onError)
    {
        var body = new RegisterRequest
        {
            email = email?.Trim(),
            password = password,
            displayName = displayName?.Trim()
        };

        StartCoroutine(SendRequest<AuthResponse>(
            "POST",
            "/auth/register",
            body,
            response =>
            {
                SetToken(response.token);
                onSuccess?.Invoke(response);
            },
            onError,
            requireAuth: false
        ));
    }

    public void Logout()
    {
        ClearToken();
    }

    // ==================== ПРОГРЕСС ====================

    public void GetProgress(Action<ProgressDto> onSuccess, Action<string> onError)
    {
        StartCoroutine(SendRequest<ProgressDto>(
            "GET",
            "/progress",
            null,
            onSuccess,
            onError
        ));
    }

    public void SaveProgress(ProgressDto progress, Action onSuccess, Action<string> onError)
    {
        // Обновляем время на клиенте
        progress.lastUpdatedUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        StartCoroutine(SendRequest<MessageResponse>(
            "PUT",
            "/progress",
            progress,
            _ => onSuccess?.Invoke(),
            onError
        ));
    }

    // ==================== ПОЛЬЗОВАТЕЛЬ ====================

    public void GetMe(Action<UserDto> onSuccess, Action<string> onError)
    {
        StartCoroutine(SendRequest<UserDto>(
            "GET",
            "/user/me",
            null,
            onSuccess,
            onError
        ));
    }

    public void UpdateProfile(string newDisplayName,
                              Action<UserDto> onSuccess, Action<string> onError)
    {
        var body = new UpdateProfileRequest
        {
            displayName = newDisplayName?.Trim()
        };

        StartCoroutine(SendRequest<UserDto>(
            "PUT",
            "/user/profile",
            body,
            onSuccess,
            onError
        ));
    }

    public void ChangePassword(string currentPassword, string newPassword,
                               Action onSuccess, Action<string> onError)
    {
        var body = new ChangePasswordRequest
        {
            currentPassword = currentPassword,
            newPassword = newPassword
        };

        StartCoroutine(SendRequest<MessageResponse>(
            "POST",
            "/user/change-password",
            body,
            _ => onSuccess?.Invoke(),
            onError
        ));
    }

    // ==================== УНИВЕРСАЛЬНЫЙ ЗАПРОС ====================

    public IEnumerator SendRequest<T>(
        string method,
        string endpoint,
        object body,
        Action<T> onSuccess,
        Action<string> onError,
        bool requireAuth = true)
    {
        string url = baseUrl.TrimEnd('/') + endpoint;

        using UnityWebRequest request = new UnityWebRequest(url, method);

        if (body != null)
        {
            string json = JsonUtility.ToJson(body);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.SetRequestHeader("Content-Type", "application/json");
        }

        request.downloadHandler = new DownloadHandlerBuffer();
        request.timeout = (int)timeout;

        if (requireAuth && !string.IsNullOrEmpty(_token))
        {
            request.SetRequestHeader("Authorization", "Bearer " + _token);
        }

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            try
            {
                // Иногда сервер возвращает пустой ответ
                if (string.IsNullOrEmpty(request.downloadHandler.text))
                {
                    onSuccess?.Invoke(default);
                    yield break;
                }

                T data = JsonUtility.FromJson<T>(request.downloadHandler.text);
                onSuccess?.Invoke(data);
            }
            catch (Exception e)
            {
                onError?.Invoke("Ошибка разбора ответа сервера: " + e.Message);
            }
        }
        else
        {
            string errorMsg = ParseError(request);
            onError?.Invoke(errorMsg);

            // Токен протух или невалидный
            if (request.responseCode == 401)
            {
                ClearToken();
                // Здесь можно вызвать событие "нужно перелогиниться"
                // OnUnauthorized?.Invoke();
            }
        }
    }

    private string ParseError(UnityWebRequest request)
    {
        try
        {
            string text = request.downloadHandler.text;
            if (!string.IsNullOrEmpty(text))
            {
                var err = JsonUtility.FromJson<ApiError>(text);
                if (err != null)
                {
                    if (!string.IsNullOrEmpty(err.message))
                        return err.message;

                    if (err.errors != null && err.errors.Length > 0)
                        return string.Join("\n", err.errors);
                }
            }
        }
        catch { }

        return $"Ошибка {request.responseCode}: {request.error}";
    }
}