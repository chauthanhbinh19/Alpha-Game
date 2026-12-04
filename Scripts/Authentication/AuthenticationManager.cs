using System;
using UnityEngine;
using UnityEngine.UI;

public class AuthenticationManager : MonoBehaviour
{
    public static AuthenticationManager Instance { get; private set; }

    private Transform waitingPanel;
    private Transform rootPanel;
    private Button startButton;
    private Button createSignInButton;

    // Khởi tạo 3 Handler xử lý 3 Panel UI
    private readonly SignInHandler signInHandler = new SignInHandler();
    private readonly SignUpHandler signUpHandler = new SignUpHandler();
    private readonly CreateNameHandler createNameHandler = new CreateNameHandler();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        waitingPanel = UIManager.Instance.GetTransform("WaitingPanel");
        rootPanel = UIManager.Instance.GetTransform("RootPanel");

        startButton = waitingPanel.Find("StartButton").GetComponent<Button>();
        createSignInButton = waitingPanel.Find("SignInButton").GetComponent<Button>();

        createSignInButton.onClick.RemoveAllListeners();
        createSignInButton.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            OpenSignInPanel();
        });

        CheckLoggedIn();
    }

    public async void CheckLoggedIn()
    {
        if (startButton != null)
            startButton.onClick.RemoveAllListeners();

        if (!AuthManager.IsLoggedIn())
        {
            if (waitingPanel.Find("SignInPanelPrefab(Clone)") == null)
                OpenSignInPanel();
            return;
        }

        string savedUserId = AuthManager.GetUserId();
        User authenticatedUser = AuthManager.GetAuthenticatedUser();
        AuthResult authResult = authenticatedUser != null
            && string.Equals(authenticatedUser.Id, savedUserId, StringComparison.Ordinal)
                ? new AuthResult { Success = true, User = authenticatedUser }
                : null;

        if (authResult == null)
        {
            try
            {
                authResult = await UserService.Create()
                    .SignInWithoutUsernameAndPasswordAsync(savedUserId);
            }
            catch (Exception exception)
            {
                Debug.LogError("[AuthenticationManager.CheckLoggedIn] " + exception);
            }
        }

        if (authResult == null || !authResult.Success || authResult.User == null)
        {
            Debug.LogWarning("Saved user session could not be restored. Logging out...");
            AuthManager.Logout();
            OpenSignInPanel();
            return;
        }

        if (string.IsNullOrWhiteSpace(authResult.User.Name))
        {
            OpenCreateNamePanel();
            return;
        }

        if (startButton == null)
            return;

        startButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance?.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            await GameDataCacheConfig.Instance.LoadDataAsync();
            MainMenuManager.Instance.CreateMainPanel();
            MainMenuManager.Instance.CreateMainPanelUserInformation(authResult);
            FindFirstObjectByType<LoadingSystem>()?.Loading(waitingPanel, rootPanel);
        });
    }

    public void OpenSignInPanel()
    {
        CloseAllPanels();
        signInHandler.Show(waitingPanel);
    }

    public void OpenSignUpPanel()
    {
        CloseAllPanels();
        signUpHandler.Show(waitingPanel);
    }

    public void OpenCreateNamePanel()
    {
        CloseAllPanels();
        createNameHandler.Show(waitingPanel);
    }

    private void CloseAllPanels()
    {
        signInHandler.Close();
        signUpHandler.Close();
        createNameHandler.Close();
    }
}