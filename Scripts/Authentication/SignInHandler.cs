using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SignInHandler
{
    private GameObject currentInstance;

    private InputField usernameInput;
    private InputField passwordInput;

    private Button signInButton;
    private Button signUpButton;
    private Button closeButton;

    private TextMeshProUGUI errorUsernameText;
    private TextMeshProUGUI errorPasswordText;

    public void Show(Transform parentTransform)
    {
        // 1. Lấy Prefab từ UIManager
        GameObject prefab = UIManager.Instance.Get("SignInPanelPrefab");
        if (prefab == null)
        {
            Debug.LogError("SignInPanelPrefab not found in UIManager!");
            return;
        }

        // 2. Instantiate Prefab lên Scene
        currentInstance = Object.Instantiate(prefab, parentTransform);
        Transform panelTransform = currentInstance.transform;

        // 3. Tìm các component con dựa trên Transform của Instance vừa tạo
        usernameInput = panelTransform.Find("UsernameInput")?.GetComponent<InputField>();
        passwordInput = panelTransform.Find("PasswordInput")?.GetComponent<InputField>();

        signInButton = panelTransform.Find("Sign In")?.GetComponent<Button>();
        signUpButton = panelTransform.Find("Sign Up")?.GetComponent<Button>();
        closeButton = panelTransform.Find("CloseButton")?.GetComponent<Button>();

        errorUsernameText = panelTransform.Find("ErrorUsername")?.GetComponent<TextMeshProUGUI>();
        errorPasswordText = panelTransform.Find("ErrorPassword")?.GetComponent<TextMeshProUGUI>();

        ClearErrors();
        BindEvents();
    }

    public void Close()
    {
        if (currentInstance != null)
        {
            Object.Destroy(currentInstance);
        }
    }

    private void ClearErrors()
    {
        if (errorUsernameText != null) errorUsernameText.text = "";
        if (errorPasswordText != null) errorPasswordText.text = "";
    }

    private void BindEvents()
    {
        if (signInButton != null)
        {
            var btnText = signInButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null) btnText.text = LocalizationManager.Get(AppDisplayConstants.Title.SIGN_IN);

            signInButton.onClick.RemoveAllListeners();
            signInButton.onClick.AddListener(async () =>
            {
                PlayClickSound();
                if (await OnSignInClick())
                    NotificationManager.Instance.ShowSuccessNotification(MessageConstants.SIGN_IN_SUCCESSFULLY);
            });
        }

        if (signUpButton != null)
        {
            var btnText = signUpButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null) btnText.text = LocalizationManager.Get(AppDisplayConstants.Title.SIGN_UP);

            signUpButton.onClick.RemoveAllListeners();
            signUpButton.onClick.AddListener(() =>
            {
                PlayClickSound();
                Close();
                AuthenticationManager.Instance.OpenSignUpPanel();
                // NotificationManager.Instance.ShowSuccessNotification(MessageConstants.SIGN_UP_SUCCESSFULLY);
            });
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() =>
            {
                PlayClickSound();
                Close();
            });
        }
    }

    private async Task<bool> OnSignInClick()
    {
        ClearErrors();

        string username = usernameInput != null ? usernameInput.text.Trim() : "";
        string password = passwordInput != null ? passwordInput.text : "";

        bool isValid = true;

        if (string.IsNullOrEmpty(username))
        {
            if (errorUsernameText != null) errorUsernameText.text = MessageConstants.USERNAME_IS_EMPTY;
            isValid = false;
        }

        if (string.IsNullOrEmpty(password))
        {
            if (errorPasswordText != null) errorPasswordText.text = MessageConstants.PASSWORD_IS_EMPTY;
            isValid = false;
        }

        if (!isValid) return false;

        SetInteractable(false);
        try
        {
            AuthResult authResult = await UserService.Create()
                .SignInWithUsernameAndPasswordAsync(username, password);

            if (authResult != null && authResult.Success && authResult.User != null)
            {
                Close();
                AuthenticationManager.Instance.CheckLoggedIn();
                return true;
            }

            if (authResult != null
                && authResult.ErrorField != null
                && authResult.ErrorField.Equals(AppConstants.MainType.USERNAME))
            {
                if (errorUsernameText != null) errorUsernameText.text = authResult.ErrorMessage;
            }
            else if (errorPasswordText != null)
            {
                errorPasswordText.text = authResult != null
                    ? authResult.ErrorMessage
                    : LocalizationManager.Get(MessageConstants.SERVER_ERROR);
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogError("[SignInHandler.OnSignInClick] " + exception);
            if (errorPasswordText != null)
                errorPasswordText.text = LocalizationManager.Get(MessageConstants.SERVER_ERROR);
        }
        finally
        {
            SetInteractable(true);
        }

        return false;
    }

    private void SetInteractable(bool state)
    {
        if (signInButton != null) signInButton.interactable = state;
        if (signUpButton != null) signUpButton.interactable = state;
    }

    private void PlayClickSound()
    {
        AudioManager.Instance?.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
    }
}