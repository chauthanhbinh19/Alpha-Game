using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RealmTypeController : MonoBehaviour
{
    public static RealmTypeController Instance { get; private set; }
    private Transform MainPanel;
    private GameObject RealmTypePanelPrefab;
    private GameObject RealmTypeButtonPrefab;
    // private GameObject PopupResearchPanelPrefab;
    // private GameObject PopupResearchQuantityPanelPrefab;
    // private GameObject PopupResearchButtonPrefab;
    // private GameObject MainResearchPanelPrefab;
    // private GameObject ResearchItemPrefab;
    // private GameObject ResearchItemPopupPrefab;
    private Transform ContentPanel;
    private void Awake()
    {
        // Ensure there's only one instance of PanelManager
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject); // Keep this object across scenes
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate instances
        }
    }
    void Start()
    {
        Initialize();
    }
    public void Initialize()
    {
        MainPanel = UIManager.Instance.GetTransform(AppConstants.Transform.MAIN_PANEL);
        RealmTypePanelPrefab = UIManager.Instance.Get(PrefabConstants.Realm.REALM_TYPE_PANEL_PREFAB);
        RealmTypeButtonPrefab = UIManager.Instance.Get(PrefabConstants.Realm.REALM_TYPE_BUTTON_PREFAB);
        // PopupResearchPanelPrefab = UIManager.Instance.Get(PrefabConstants.Research.POPUP_RESEARCH_PANEL_PREFAB);
        // PopupResearchQuantityPanelPrefab = UIManager.Instance.Get(PrefabConstants.Research.POPUP_RESEARCH_QUANTITY_PANEL_PREFAB);
        // PopupResearchButtonPrefab = UIManager.Instance.Get(PrefabConstants.Research.POPUP_RESEARCH_BUTTON_PREFAB);
        // MainResearchPanelPrefab = UIManager.Instance.Get(PrefabConstants.Research.MAIN_RESEARCH_PANEL_PREFAB);
        // ResearchItemPrefab = UIManager.Instance.Get(PrefabConstants.Research.RESEARCH_ITEM_PREFAB);
        // ResearchItemPopupPrefab = UIManager.Instance.Get(PrefabConstants.Research.RESEARCH_ITEM_POPUP_PREFAB);
    }
    public void CreateRealmTypePanel(string objectType, IStats stat)
    {
        GameObject currentObject = Instantiate(RealmTypePanelPrefab, MainPanel);
        Transform transform = currentObject.transform;
        ContentPanel = transform.Find("Scroll View/Viewport/Content");
        Button CloseButton = transform.Find("CloseButton").GetComponent<Button>();
        CloseButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Destroy(currentObject);
        });
        Button HomeButton = transform.Find("HomeButton").GetComponent<Button>();
        HomeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            ButtonEvent.Instance.Close(MainPanel);
        });

        List<string> types = new List<string>
        {
            AppConstants.Realm.Type.VITAL,
            AppConstants.Realm.Type.SPIRIT,
            AppConstants.Realm.Type.ARCANE,
        };

        foreach (var realmType in types)
        {
            GameObject realmObject = Instantiate(RealmTypeButtonPrefab, ContentPanel);

            TextMeshProUGUI titleText = realmObject.transform.Find("TitleText").GetComponent<TextMeshProUGUI>();
            RawImage image = realmObject.transform.Find("MainImage").GetComponent<RawImage>();

            if (realmType.Equals(AppConstants.Realm.Type.VITAL))
            {
                titleText.text = LocalizationManager.Get(AppDisplayConstants.Realm.VITAL);
                image.texture = TextureHelper.LoadTexture2DCached("UI/Background4/Human_Background_1");
            }
            else if (realmType.Equals(AppConstants.Realm.Type.SPIRIT))
            {
                titleText.text = LocalizationManager.Get(AppDisplayConstants.Realm.SPIRIT);
                image.texture = TextureHelper.LoadTexture2DCached("UI/Background4/Human_Background_3");
            }
            else if (realmType.Equals(AppConstants.Realm.Type.ARCANE))
            {
                titleText.text = LocalizationManager.Get(AppDisplayConstants.Realm.ARCANE);
                image.texture = TextureHelper.LoadTexture2DCached("UI/Background4/Human_Background_2");
            }

            string realmTypeTemp = realmType;

            Button button = realmObject.transform.GetComponent<Button>();
            button.onClick.AddListener(async () =>
            {
                try
                {
                    RealmPathController.Instance.CreateRealmPathPanel(objectType, stat, realmTypeTemp);
                    // Debug.Log("Ok");
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            });
        }
    }
}