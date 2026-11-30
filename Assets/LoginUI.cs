// Scripts/UI/LoginUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoginUI : MonoBehaviour
{
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public Button loginButton;
    public Button registerButton;
    public TextMeshProUGUI errorText;

    public GameObject loginPanel;
    public GameObject registerPanel; // если отдельная панель

    private void Start()
    {
        loginButton.onClick.AddListener(OnLoginClicked);
        // registerButton.onClick.AddListener(...);

        errorText.text = "";
    }

    private void OnLoginClicked()
    {
        string email = emailInput.text.Trim();
        string password = passwordInput.text;

        if (!ValidationHelper.IsValidEmail(email))
        {
            errorText.text = "Некорректный email";
            return;
        }

        if (!ValidationHelper.IsValidPassword(password, out string err))
        {
            errorText.text = err;
            return;
        }

        loginButton.interactable = false;
        errorText.text = "Вход...";

        AuthService.Instance.Login(email, password,
            onSuccess: () =>
            {
                // Успех — загружаем прогресс и переходим в игру
                ProgressService.Instance.LoadProgress(
                    onSuccess: () =>
                    {
                        // Здесь SceneManager.LoadScene("Game") или скрываем панель
                        loginPanel.SetActive(false);
                    },
                    onError: e => errorText.text = "Ошибка загрузки прогресса: " + e
                );
            },
            onError: e =>
            {
                errorText.text = e;
                loginButton.interactable = true;
            }
        );
    }
}