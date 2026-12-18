using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RealmManager : MonoBehaviour
{
    public static RealmManager Instance { get; private set; }
    private Transform MainPanel;
    private GameObject RealmPanelPrefab;
    private GameObject RealmButtonPrefab;
    private GameObject SetRealmButtonPrefab;
    private int Set;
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
    // Start is called before the first frame update
    void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        MainPanel = UIManager.Instance.GetTransform(AppConstants.Transform.MAIN_PANEL);
        RealmPanelPrefab = UIManager.Instance.Get(PrefabConstants.Realm.REALM_PANEL_PREFAB);
        // RealmButtonPrefab = UIManager.Instance.Get(PrefabConstants.Realm.RANK_BUTTON_PREFAB);
        // SetRealmButtonPrefab = UIManager.Instance.Get(PrefabConstants.Realm.SET_RANK_BUTTON_PREFAB);
    }
}