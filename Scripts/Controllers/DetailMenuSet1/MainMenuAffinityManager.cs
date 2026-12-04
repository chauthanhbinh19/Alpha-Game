using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Threading.Tasks;

public class MainMenuAffinityManager : MonoBehaviour
{
    private Transform MainPanel;
    private Transform MateriralPanel;
    private GameObject MainMenuAffinityPanelPrefab;
    private GameObject CurrentObject;
    private GameObject ItemPopupPrefab;
    private RawImage MainImage;
    private TextMeshProUGUI MainLevelText;
    private Button UpLevelButton;
    private Button UpMaxLevelButton;
    private string MainType = "Affinity";
    private List<Items> ItemsList;
    // Start is called before the first frame update
    void Start()
    {
        Initialize();
    }
    public void Initialize()
    {
        MainPanel = UIManager.Instance.GetTransform("MainPanel");
        MainMenuAffinityPanelPrefab = UIManager.Instance.Get("MainMenuAffinityPanelPrefab");
        ItemPopupPrefab = UIManager.Instance.Get("ItemPopupPrefab");
        // List<Items> itemsList = new List<Items>();
    }
    public void CreateMainMenuAffinityManager(object data)
    {
        CurrentObject = Instantiate(MainMenuAffinityPanelPrefab, MainPanel);
        Transform transform = CurrentObject.transform;
        MateriralPanel = transform.Find("DictionaryCards/SetGroup/Viewport/Content");
        MainImage = transform.Find("DictionaryCards/CardImage").GetComponent<RawImage>();
        MainLevelText = transform.Find("DictionaryCards/LevelText").GetComponent<TextMeshProUGUI>();
        // SlotPanel = transform.Find("DictionaryCards/Slot");
        TextMeshProUGUI titleText = transform.Find("DictionaryCards/Title").GetComponent<TextMeshProUGUI>();
        titleText.text = LocalizationManager.Get(AppDisplayConstants.MainMenuSet1.AFFINITY);
        UpLevelButton = transform.Find("DictionaryCards/UpLevelButton").GetComponent<Button>();
        UpMaxLevelButton = transform.Find("DictionaryCards/UpMaxLevelButton").GetComponent<Button>();
        Button closeButton = transform.Find("DictionaryCards/CloseButton").GetComponent<Button>();
        Button homeButton = transform.Find("DictionaryCards/HomeButton").GetComponent<Button>();
        homeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Close(MainPanel);
        });
        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Destroy(CurrentObject);
        });

        RawImage background = transform.Find("DictionaryBackground").GetComponent<RawImage>();
        background.texture = TextureHelper.LoadTextureCached(ImageConstants.Background.BACKGROUND_53_URL);
        RawImage closeButtonBackground = closeButton.GetComponent<RawImage>();
        RawImage homeButtonBackground = homeButton.GetComponent<RawImage>();
        closeButtonBackground.texture = TextureHelper.LoadTextureCached(ImageConstants.Button.BACK_BUTTON_BACKGROUND_URL);
        homeButtonBackground.texture = TextureHelper.LoadTextureCached(ImageConstants.Button.HOME_BUTTON_BACKGROUND_URL);
        RawImage scrollViewBackground = transform.Find("DictionaryCards/ScrollViewBackground").GetComponent<RawImage>();
        scrollViewBackground.texture = TextureHelper.LoadTextureCached(ImageConstants.Background.SCROLLVIEW_BACKGROUND_1_URL);
        RawImage titleBackground = transform.Find("DictionaryCards/TitleBackground").GetComponent<RawImage>();
        titleBackground.texture = TextureHelper.LoadTextureCached(ImageConstants.Button.TITLE_BUTTON_BACKGROUND_URL);

        if (data is CardHeroes cardHero)
        {
            // mainId = cardHero.id;
            _=CreateCardHeroesEquipmentsAsync(cardHero);
        }
        else if (data is Books book)
        {
            // mainId = books.id;
            _=CreateBooksEquipmentsAsync(book);
        }
        else if (data is CardCaptains cardCaptain)
        {
            // mainId = cardCaptains.id;
            _=CreateCardCaptainsEquipmentsAsync(cardCaptain);
        }
        else if (data is Pets pet)
        {
            // mainId = pets.id;
            _=CreatePetsEquipmentsAsync(pet);
        }
        else if (data is CardMilitaries cardMilitary)
        {
            // mainId = cardMilitary.id;
            _=CreateCardMilitaryEquipmentsAsync(cardMilitary);
        }
        else if (data is CardSpells cardSpell)
        {
            // mainId = cardSpell.id;
            _=CreateCardSpellEquipmentsAsync(cardSpell);
        }
        else if (data is CardMonsters cardMonster)
        {
            // mainId = cardMonsters.id;
            _=CreateCardMonstersEquipmentsAsync(cardMonster);
        }
        else if (data is CardColonels cardColonel)
        {
            // mainId = cardColonels.id;
            _=CreateCardColonelsEquipmentsAsync(cardColonel);
        }
        else if (data is CardGenerals cardGeneral)
        {
            // mainId = cardGenerals.id;
            _=CreateCardGeneralsEquipmentsAsync(cardGeneral);
        }
        else if (data is CardAdmirals cardAdmiral)
        {
            // mainId = cardAdmirals.id;
            _=CreateCardAdmiralsEquipmentsAsync(cardAdmiral);
        }
        else if (data is CardSoldiers cardSoldier)
        {
            // mainId = cardAdmirals.id;
            _=CreateCardSoldiersEquipmentsAsync(cardSoldier);
        }
    }
    public void Close(Transform content)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }
    public async Task CreateCardHeroesEquipmentsAsync(CardHeroes cardHero)
    {
        UserRanks rank = await UserCardHeroesRankService.Create().GetUserCardHeroRankAsync(UserSession.CurrentUserId, MainType, cardHero.Id);
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(cardHero.Image)}");
        MainImage.texture = texture;
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(cardHero, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardHeroesEquipmentsAsync(cardHero);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(cardHero, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardHeroesEquipmentsAsync(cardHero);
        });
    }
    public async Task CreateBooksEquipmentsAsync(Books book)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(book.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserBooksRankService.Create().GetUserBookRankAsync(UserSession.CurrentUserId, MainType, book.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(book, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateBooksEquipmentsAsync(book);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(book, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateBooksEquipmentsAsync(book);
        });
    }
    public async Task CreateCardCaptainsEquipmentsAsync(CardCaptains cardCaptain)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(cardCaptain.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserCardCaptainsRankService.Create().GetUserCardCaptainRankAsync(UserSession.CurrentUserId, MainType, cardCaptain.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(cardCaptain, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardCaptainsEquipmentsAsync(cardCaptain);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(cardCaptain, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardCaptainsEquipmentsAsync(cardCaptain);
        });
    }
    public async Task CreatePetsEquipmentsAsync(Pets pet)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(pet.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserPetsRankService.Create().GetUserPetRankAsync(UserSession.CurrentUserId, MainType, pet.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(pet, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreatePetsEquipmentsAsync(pet);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(pet, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreatePetsEquipmentsAsync(pet);
        });
    }
    public async Task CreateCardMilitaryEquipmentsAsync(CardMilitaries cardMilitary)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(cardMilitary.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserCardMilitariesRankService.Create().GetUserCardMilitaryRankAsync(UserSession.CurrentUserId, MainType, cardMilitary.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(cardMilitary, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardMilitaryEquipmentsAsync(cardMilitary);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(cardMilitary, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardMilitaryEquipmentsAsync(cardMilitary);
        });
    }
    public async Task CreateCardSpellEquipmentsAsync(CardSpells cardSpell)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(cardSpell.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserCardSpellsRankService.Create().GetUserCardSpellRankAsync(UserSession.CurrentUserId, MainType, cardSpell.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(cardSpell, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardSpellEquipmentsAsync(cardSpell);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(cardSpell, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardSpellEquipmentsAsync(cardSpell);
        });
    }
    public async Task CreateCardMonstersEquipmentsAsync(CardMonsters cardMonster)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(cardMonster.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserCardMonstersRankService.Create().GetUserCardMonsterRankAsync(UserSession.CurrentUserId, MainType, cardMonster.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(cardMonster, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardMonstersEquipmentsAsync(cardMonster);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình
            

            await UpLevelAsync(cardMonster, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardMonstersEquipmentsAsync(cardMonster);
        });
    }
    public async Task CreateCardColonelsEquipmentsAsync(CardColonels cardColonel)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(cardColonel.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserCardColonelsRankService.Create().GetUserCardColonelRankAsync(UserSession.CurrentUserId, MainType, cardColonel.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(cardColonel, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardColonelsEquipmentsAsync(cardColonel);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(cardColonel, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardColonelsEquipmentsAsync(cardColonel);
        });
    }
    public async Task CreateCardGeneralsEquipmentsAsync(CardGenerals cardGeneral)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(cardGeneral.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserCardGeneralsRankService.Create().GetUserCardGeneralRankAsync(UserSession.CurrentUserId, MainType, cardGeneral.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(cardGeneral, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardGeneralsEquipmentsAsync(cardGeneral);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(cardGeneral, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardGeneralsEquipmentsAsync(cardGeneral);
        });
    }
    public async Task CreateCardAdmiralsEquipmentsAsync(CardAdmirals cardAdmiral)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(cardAdmiral.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserCardAdmiralsRankService.Create().GetUserCardAdmiralRankAsync(UserSession.CurrentUserId, MainType, cardAdmiral.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(cardAdmiral, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardAdmiralsEquipmentsAsync(cardAdmiral);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(cardAdmiral, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardAdmiralsEquipmentsAsync(cardAdmiral);
        });
    }
    public async Task CreateCardSoldiersEquipmentsAsync(CardSoldiers cardSoldier)
    {
        Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(cardSoldier.Image)}");
        MainImage.texture = texture;
        UserRanks rank = await UserCardAdmiralsRankService.Create().GetUserCardAdmiralRankAsync(UserSession.CurrentUserId, MainType, cardSoldier.Id);
        MainLevelText.text = rank.Level.ToString();
        await CreateMaterialUIAsync();
        UpLevelButton.onClick.RemoveAllListeners();
        UpMaxLevelButton.onClick.RemoveAllListeners();
        UpLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm giữ cấp hiện tại
            int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên 1 cấp
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào quantity
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                // Nếu exp của vật phẩm quá lớn, chỉ lấy số lượng cần thiết
                while (availableQuantity > 0 && totalExp < expNeeded)
                {
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Nếu đã đủ exp để lên cấp, dừng lại
                    if (totalExp >= expNeeded)
                        break;
                }

                // Nếu có vật phẩm được dùng, thêm vào danh sách
                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đủ exp để nâng cấp, dừng lại
                if (totalExp >= expNeeded)
                    break;
            }

            // Kiểm tra nếu không đủ exp thì không làm gì
            if (totalExp < expNeeded)
                return;

            // Tính số cấp có thể nâng, nhưng không tiêu thụ toàn bộ exp ngay lập tức
            int levelsUp = 0;
            while (totalExp >= expNeeded && tempLevel < 100000)
            {
                expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Tính lại exp cần cho cấp hiện tại
                if (totalExp < expNeeded)
                    break;

                totalExp -= expNeeded;
                tempLevel++; // Chỉ tăng cấp trên biến tạm
                levelsUp++;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Gọi EnhanceRank với cấp tạm thời, không chỉnh rank.level trực tiếp
            UserRanks newRank = EnhanceRank(rank, levelsUp);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng 1 lần duy nhất

            // Cập nhật sức mạnh đội hình
            
            await UpLevelAsync(cardSoldier, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardSoldiersEquipmentsAsync(cardSoldier);
        });
        UpMaxLevelButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

            Dictionary<string, Features> feature = new Dictionary<string, Features>();
            feature = await FeaturesService.Create().GetFeaturesByTypeAsync(MainType);
            rank.Id = feature[MainType].Id;

            if (rank.Level >= 100000)
                return; // Nếu đã đạt giới hạn, không nâng cấp nữa

            int tempLevel = rank.Level; // Biến tạm để giữ cấp hiện tại
            double totalExp = 0;
            List<(Items item, int usedQuantity)> usedItems = new List<(Items, int)>(); // Lưu vật phẩm + số lượng đã sử dụng

            // Tính tổng exp từ vật phẩm dựa vào số lượng còn lại
            foreach (var item in ItemsList)
            {
                double itemExp = ItemHelper.GetItemExp(item.Name);
                double availableQuantity = item.Quantity;
                int usedQuantity = 0;

                while (availableQuantity > 0)
                {
                    int expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Exp cần để lên cấp hiện tại

                    // Nếu đã đạt level 100000 thì dừng
                    if (tempLevel >= 100000)
                        break;

                    // Nếu vật phẩm này có thể giúp lên cấp tiếp theo, thì sử dụng
                    totalExp += itemExp;
                    availableQuantity--;
                    usedQuantity++;

                    // Khi đủ exp để lên cấp, tăng cấp ngay
                    while (totalExp >= expNeeded && tempLevel < 100000)
                    {
                        totalExp -= expNeeded;
                        tempLevel++;
                        expNeeded = (tempLevel == 0 ? 1 : tempLevel) * 100; // Cập nhật exp cần thiết cho cấp tiếp theo
                    }
                }

                if (usedQuantity > 0)
                {
                    usedItems.Add((item, usedQuantity));
                }

                // Nếu đã đạt level 100000 thì dừng hoàn toàn
                if (tempLevel >= 100000)
                    break;
            }

            // Cập nhật số lượng vật phẩm đã sử dụng
            foreach (var (usedItem, usedQuantity) in usedItems)
            {
                usedItem.Quantity -= usedQuantity;
                await UserItemsService.Create().UpdateUserItemQuantityAsync(UserSession.CurrentUserId, usedItem);
            }

            // Cập nhật rank sau khi tính toán xong
            UserRanks newRank = EnhanceRank(rank, tempLevel - rank.Level);
            rank.Level = tempLevel; // Cập nhật cấp cuối cùng

            // Cập nhật sức mạnh đội hình

            await UpLevelAsync(cardSoldier, newRank, MainType);
            double newPower = await TeamsService.Create().GetTeamsPowerAsync(UserSession.CurrentUserId);
            double currentPower = UserSession.CurrentUserPower;
            UserSession.CurrentUserPower = newPower;
            FindObjectOfType<PowerController>().ShowPower(currentPower, newPower - currentPower, 1);

            await CreateCardSoldiersEquipmentsAsync(cardSoldier);
        });
    }
    public async Task CreateMaterialUIAsync()
    {
        Close(MateriralPanel);
        Items items = new Items();
        ItemsList = new List<Items>();
        ItemsList = await UserItemsService.Create().GetItemForRankAsync(UserSession.CurrentUserId, "Affinity");
        foreach (Items item in ItemsList)
        {
            GameObject itemObject = Instantiate(ItemPopupPrefab, MateriralPanel);

            RawImage itemImage = itemObject.transform.Find("ItemImage").GetComponent<RawImage>();
            Texture itemTexture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(item.Image)}");
            itemImage.texture = itemTexture;

            TextMeshProUGUI itemText = itemObject.transform.Find("Quantity").GetComponent<TextMeshProUGUI>();
            itemText.text = item.Quantity.ToString();

            RawImage itemFrameImage = itemObject.transform.Find("Frame").GetComponent<RawImage>();
            itemFrameImage.gameObject.SetActive(false);
        }
    }
    public UserRanks EnhanceRank(UserRanks rank, int level)
    {
        int startLevel = rank.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            int statMultiplier = 1;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                rank.Health += 10000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                rank.PhysicalAttack += 1500000 * statMultiplier;
                rank.PhysicalDefense += 1500000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                rank.MagicalAttack += 1500000 * statMultiplier;
                rank.MagicalDefense += 1500000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                rank.ChemicalAttack += 1500000 * statMultiplier;
                rank.ChemicalDefense += 1500000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                rank.AtomicAttack += 1500000 * statMultiplier;
                rank.AtomicDefense += 1500000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                rank.MentalAttack += 1500000 * statMultiplier;
                rank.MentalDefense += 1500000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                rank.Speed += 1500000 * statMultiplier;
                rank.CriticalDamageRate += 0.1 * statMultiplier;
                rank.CriticalRate += 0.1 * statMultiplier;
                rank.PenetrationRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                rank.EvasionRate += 0.1 * statMultiplier;
                rank.DamageAbsorptionRate += 0.1 * statMultiplier;
                rank.VitalityRegenerationRate += 0.1 * statMultiplier;
                rank.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                rank.LifestealRate += 0.1 * statMultiplier;
                rank.Mana += 1500000 * statMultiplier;
                rank.ManaRegenerationRate += 0.1 * statMultiplier;
                rank.ShieldStrength += 1500000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                rank.Tenacity += 0.5 * statMultiplier;
                rank.ResistanceRate += 0.1 * statMultiplier;
                rank.ComboRate += 0.1 * statMultiplier;
                rank.ReflectionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                rank.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                rank.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                rank.DamageToSameFactionRate += 0.1 * statMultiplier;
                rank.ResistanceToSameFactionRate += 0.1 * statMultiplier;
                rank.PercentAllHealth += 5 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                rank.PercentAllPhysicalAttack += 5 * statMultiplier;
                rank.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                rank.PercentAllMagicalAttack += 5 * statMultiplier;
                rank.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                rank.PercentAllChemicalAttack += 5 * statMultiplier;
                rank.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                rank.PercentAllAtomicAttack += 5 * statMultiplier;
                rank.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                rank.PercentAllMentalAttack += 5 * statMultiplier;
                rank.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                rank.PhysicalAttack += 1500000 * statMultiplier;
                rank.MagicalAttack += 1500000 * statMultiplier;
                rank.ChemicalAttack += 1500000 * statMultiplier;
                rank.AtomicAttack += 1500000 * statMultiplier;
                rank.MentalAttack += 1500000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                rank.PhysicalDefense += 1500000 * statMultiplier;
                rank.MagicalDefense += 1500000 * statMultiplier;
                rank.ChemicalDefense += 1500000 * statMultiplier;
                rank.AtomicDefense += 1500000 * statMultiplier;
                rank.MentalDefense += 1500000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                rank.Speed += 1500000 * statMultiplier;
                rank.CriticalDamageRate += 0.1 * statMultiplier;
                rank.CriticalRate += 0.1 * statMultiplier;
                rank.PenetrationRate += 0.1 * statMultiplier;
                rank.EvasionRate += 0.1 * statMultiplier;
                rank.DamageAbsorptionRate += 0.1 * statMultiplier;
                rank.VitalityRegenerationRate += 0.1 * statMultiplier;
                rank.AccuracyRate += 0.1 * statMultiplier;
                rank.LifestealRate += 0.1 * statMultiplier;
                rank.Mana += 1500000 * statMultiplier;
                rank.ManaRegenerationRate += 0.1 * statMultiplier;
                rank.ShieldStrength += 1500000 * statMultiplier;
                rank.Tenacity += 0.5 * statMultiplier;
                rank.ResistanceRate += 0.1 * statMultiplier;
                rank.ComboRate += 0.1 * statMultiplier;
                rank.ReflectionRate += 0.1 * statMultiplier;
                rank.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                rank.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                rank.DamageToSameFactionRate += 0.1 * statMultiplier;
                rank.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        rank.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return rank;
    }
    public async Task UpLevelAsync(object data, UserRanks rank, string type)
    {
        // if (data is CardHeroes cardHero)
        // {
        //     await UserCardHeroesRankService.Create().InsertOrUpdateCardHeroRankAsync(rank, cardHero.Id);
        // }
        // else if (data is Books book)
        // {
        //     await UserBooksRankService.Create().InsertOrUpdateBookRankAsync(rank, book.Id);
        // }
        // else if (data is CardCaptains cardCaptain)
        // {
        //     await UserCardCaptainsRankService.Create().InsertOrUpdateCardCaptainRankAsync(rank, cardCaptain.Id);
        // }
        // else if (data is Pets pet)
        // {
        //     await UserPetsRankService.Create().InsertOrUpdatePetRankAsync(rank, pet.Id);
        // }
        // else if (data is CardMilitaries cardMilitary)
        // {
        //     await UserCardMilitariesRankService.Create().InsertOrUpdateCardMilitaryRankAsync(rank, cardMilitary.Id);
        // }
        // else if (data is CardSpells cardSpell)
        // {
        //     await UserCardSpellsRankService.Create().InsertOrUpdateCardSpellRankAsync(rank, cardSpell.Id);
        // }
        // else if (data is CardMonsters cardMonster)
        // {
        //     await UserCardMonstersRankService.Create().InsertOrUpdateCardMonsterRankAsync(rank, cardMonster.Id);
        // }
        // else if (data is CardColonels cardColonel)
        // {
        //     await UserCardColonelsRankService.Create().InsertOrUpdateCardColonelRankAsync(rank, cardColonel.Id);
        // }
        // else if (data is CardGenerals cardGeneral)
        // {
        //     await UserCardGeneralsRankService.Create().InsertOrUpdateCardGeneralRankAsync(rank, cardGeneral.Id);
        // }
        // else if (data is CardAdmirals cardAdmiral)
        // {
        //     await UserCardAdmiralsRankService.Create().InsertOrUpdateCardAdmiralRankAsync(rank, cardAdmiral.Id);
        // }
        // else if (data is CardSoldiers cardSoldier)
        // {
        //     await UserCardSoldiersRankService.Create().InsertOrUpdateCardSoldierRankAsync(rank, cardSoldier.Id);
        // }
    }
}
