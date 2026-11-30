// Scripts/Network/AuthService.cs
using System;
using UnityEngine;

public class AuthService : MonoBehaviour
{
    public static AuthService Instance { get; private set; }

    public event Action<UserDto> OnLoginSuccess;
    public event Action OnLogout;
    public event Action<string> OnAuthError;

    public UserDto CurrentUser { get; private set; }

    /// <summary>
    /// Проверяет, есть ли токен и загружен ли пользователь
    /// </summary>
    public bool IsLoggedIn => ApiClient.Instance != null &&
                              ApiClient.Instance.IsLoggedIn &&
                              CurrentUser != null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ==================== ЛОГИН ====================
    public void Login(string email, string password,
                      Action onSuccess = null, Action<string> onError = null)
    {
        ApiClient.Instance.Login(
            email,
            password,
            onSuccess: response =>
            {
                CurrentUser = response.user;
                OnLoginSuccess?.Invoke(CurrentUser);
                onSuccess?.Invoke();
            },
            onError: error =>
            {
                OnAuthError?.Invoke(error);
                onError?.Invoke(error);
            }
        );
    }

    // ==================== РЕГИСТРАЦИЯ ====================
    public void Register(string email, string password, string displayName,
                         Action onSuccess = null, Action<string> onError = null)
    {
        ApiClient.Instance.Register(
            email,
            password,
            displayName,
            onSuccess: response =>
            {
                CurrentUser = response.user;
                OnLoginSuccess?.Invoke(CurrentUser);
                onSuccess?.Invoke();
            },
            onError: error =>
            {
                OnAuthError?.Invoke(error);
                onError?.Invoke(error);
            }
        );
    }

    // ==================== ВЫХОД ====================
    public void Logout()
    {
        ApiClient.Instance.ClearToken();
        CurrentUser = null;
        OnLogout?.Invoke();
    }

    // ==================== СМЕНА ПАРОЛЯ ====================
    public void ChangePassword(string currentPassword, string newPassword,
                               Action onSuccess = null, Action<string> onError = null)
    {
        ApiClient.Instance.ChangePassword(
            currentPassword,
            newPassword,
            onSuccess: () => onSuccess?.Invoke(),
            onError: error =>
            {
                OnAuthError?.Invoke(error);
                onError?.Invoke(error);
            }
        );
    }

    // ==================== ОБНОВЛЕНИЕ ПРОФИЛЯ ====================
    public void UpdateProfile(string displayName,
                              Action onSuccess = null, Action<string> onError = null)
    {
        ApiClient.Instance.UpdateProfile(
            displayName,
            onSuccess: user =>
            {
                CurrentUser = user;
                onSuccess?.Invoke();
            },
            onError: error =>
            {
                OnAuthError?.Invoke(error);
                onError?.Invoke(error);
            }
        );
    }

    // ==================== АВТО-ВХОД ПРИ СТАРТЕ ====================
    /// <summary>
    /// Пытается восстановить сессию по сохранённому токену
    /// </summary>
    public void TryAutoLogin(Action onSuccess = null, Action onFail = null)
    {
        if (ApiClient.Instance == null || !ApiClient.Instance.IsLoggedIn)
        {
            onFail?.Invoke();
            return;
        }

        ApiClient.Instance.GetMe(
            onSuccess: user =>
            {
                CurrentUser = user;
                OnLoginSuccess?.Invoke(user);
                onSuccess?.Invoke();
            },
            onError: error =>
            {
                // Токен невалидный — очищаем
                Logout();
                onFail?.Invoke();
            }
        );
    }
}