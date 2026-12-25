using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RealmPathController : MonoBehaviour
{
    public static RealmPathController Instance { get; private set; }
    private Transform MainPanel;
    private GameObject RealmPathPanelPrefab;
    private GameObject RealmPathButtonPrefab;
    // private GameObject PopupResearchPanelPrefab;
    // private GameObject PopupResearchQuantityPanelPrefab;
    // private GameObject PopupResearchButtonPrefab;
    // private GameObject MainResearchPanelPrefab;
    // private GameObject ResearchItemPrefab;
    // private GameObject ResearchItemPopupPrefab;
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
        RealmPathPanelPrefab = UIManager.Instance.Get(PrefabConstants.Realm.REALM_PATH_PANEL_PREFAB);
        RealmPathButtonPrefab = UIManager.Instance.Get(PrefabConstants.Realm.REALM_PATH_BUTTON_PREFAB);
        // PopupResearchPanelPrefab = UIManager.Instance.Get(PrefabConstants.Research.POPUP_RESEARCH_PANEL_PREFAB);
        // PopupResearchQuantityPanelPrefab = UIManager.Instance.Get(PrefabConstants.Research.POPUP_RESEARCH_QUANTITY_PANEL_PREFAB);
        // PopupResearchButtonPrefab = UIManager.Instance.Get(PrefabConstants.Research.POPUP_RESEARCH_BUTTON_PREFAB);
        // MainResearchPanelPrefab = UIManager.Instance.Get(PrefabConstants.Research.MAIN_RESEARCH_PANEL_PREFAB);
        // ResearchItemPrefab = UIManager.Instance.Get(PrefabConstants.Research.RESEARCH_ITEM_PREFAB);
        // ResearchItemPopupPrefab = UIManager.Instance.Get(PrefabConstants.Research.RESEARCH_ITEM_POPUP_PREFAB);
    }
}