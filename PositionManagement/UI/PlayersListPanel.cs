using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using PvPBiomeDominions.Helpers;
using PvPBiomeDominions.PositionManagement.PlayersDatabase;
using PvPBiomeDominions.RPC;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using PlayerReference = Groups.PlayerReference;

namespace PvPBiomeDominions.PositionManagement.UI
{
    public class PlayersListPanel
    {
        private static readonly Vector2 ROW_SIZE_DELTA = new(230f, 24f);
        
        public readonly GameObject panelRoot;
        public readonly RectTransform panelRT;
        private readonly GameObject content;

        private readonly Sprite killsIconSprite;

        public Button showHidePanelButton;
        public Button movePanelButton;
        private Button azSortButton;
        private Button levelSortButton;

        private readonly List<GameObject> moveListButtonGOs = new();

        private readonly List<GameObject> playerEntriesObjects = new();
        public readonly List<PlayerEntry> cachedPlayerEntries = new();

        private PlayersListOrderType orderType = PlayersListOrderType.ByName;
        private PlayersListOrderDirection orderDirection = PlayersListOrderDirection.ASC;

        private readonly int offsetStandardRowElements;
        
        public PlayersListPanel(Minimap minimap)
        {
            bool hasMMO = EpicMMOSystem_API.IsLoaded();
            bool hasGuilds = Guilds.API.IsLoaded();
            if (hasMMO && hasGuilds)
                offsetStandardRowElements = 0;
            else if (hasMMO || hasGuilds)
                offsetStandardRowElements = 25;
            else
                offsetStandardRowElements = 50;
            
            // === MAIN PANEL ===
            panelRoot = new GameObject("PlayersListPanel", typeof(RectTransform), typeof(Image));
            panelRoot.transform.SetParent(minimap.transform.Find("large"), false);

            panelRT = panelRoot.GetComponent<RectTransform>();
            panelRT.anchorMin = new Vector2(0.5f, 0.5f);
            panelRT.anchorMax = new Vector2(0.5f, 0.5f);
            panelRT.pivot = new Vector2(0.5f, 0.5f);
            panelRT.anchoredPosition = ConfigurationFile.mapPlayersListPosition.Value;
            panelRT.sizeDelta = ConfigurationFile.mapPlayersListSize.Value;

            Image bgImage = panelRoot.GetComponent<Image>();
            bgImage.color = new Color(0, 0, 0, ConfigurationFile.mapPlayersListTransparency.Value);
            
            // --- SCROLLRECT ---
            GameObject scrollObj = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scrollObj.transform.SetParent(panelRoot.transform, false);
            Object.Destroy(scrollObj.GetComponent<Image>()); // transparent
            RectTransform scrollRT = scrollObj.GetComponent<RectTransform>();
            scrollRT.anchorMin = new Vector2(0, 0);
            scrollRT.anchorMax = new Vector2(1, 1);
            scrollRT.offsetMin = Vector2.zero;
            scrollRT.offsetMax = Vector2.zero;

            ScrollRect scrollRect = scrollObj.GetComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.scrollSensitivity = 2000f;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;

            // --- VIEWPORT ---
            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Mask), typeof(Image));
            viewport.transform.SetParent(scrollObj.transform, false);
            RectTransform vpRT = viewport.GetComponent<RectTransform>();
            vpRT.anchorMin = Vector2.zero;
            vpRT.anchorMax = Vector2.one;
            vpRT.offsetMin = Vector2.zero;
            vpRT.offsetMax = Vector2.zero;

            viewport.GetComponent<Image>().color = new Color(1, 1, 1, 0.05f);
            viewport.GetComponent<Mask>().showMaskGraphic = false;
            scrollRect.viewport = vpRT;

            // --- CONTENT ---
            content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            RectTransform contentRT = content.GetComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0, 1);
            contentRT.anchorMax = new Vector2(1, 1);
            contentRT.pivot = new Vector2(0.5f, 1);
            contentRT.anchoredPosition = Vector2.zero;
            contentRT.sizeDelta = Vector2.zero;

            var layout = content.GetComponent<VerticalLayoutGroup>();
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.spacing = 35f;
            layout.padding = new RectOffset(0, 0, 20, 20);

            var fitter = content.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.content = contentRT;

            // --- SCROLLBAR ---
            GameObject recipeScroll = InventoryGui.instance.m_recipeListScroll.gameObject;
            GameObject scrollbarObj = Object.Instantiate(recipeScroll, panelRoot.transform);
            scrollbarObj.name = "Scrollbar";

            RectTransform sbRT = scrollbarObj.GetComponent<RectTransform>();
            sbRT.anchorMin = new Vector2(1, 0);
            sbRT.anchorMax = new Vector2(1, 1);
            sbRT.pivot = new Vector2(1, 1);
            sbRT.sizeDelta = new Vector2(11, 0);
            sbRT.anchoredPosition = Vector2.zero;

            Scrollbar scrollbar = scrollbarObj.GetComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            scrollRect.verticalScrollbar = scrollbar;
            scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;

            // --- LIST POSITION MANIPULATION ---
            //Horizontal
            addMapPlayerListResizeButton("MoveListMoreLeft",  new Vector2(-125, -20), "<<", "-5", KeyCode.Joystick1Button9, false, -5, 0, true, true);
            addMapPlayerListResizeButton("MoveListLeft",      new Vector2(-90, -20),  "<",  "-1", KeyCode.Joystick1Button9, false, -1, 0, true);
            addMapPlayerListResizeButton("MoveListRight",     new Vector2(-55, -20),  ">",  "+1", KeyCode.Joystick1Button9, false, 1, 0, true);
            addMapPlayerListResizeButton("MoveListMoreRight", new Vector2(-20, -20),  ">>", "+5", KeyCode.Joystick1Button9, false, 5, 0, true);
            //Vertical
            addMapPlayerListResizeButton("MoveListMoreUp",    new Vector2(20f, -20),  "<<", "-5", KeyCode.Joystick1Button9, true, 0, 5, true);
            addMapPlayerListResizeButton("MoveListUp",        new Vector2(55f, -20),  "<",  "-1", KeyCode.Joystick1Button9, true, 0, 1, true);
            addMapPlayerListResizeButton("MoveListDown",      new Vector2(90f, -20),  ">",  "+1", KeyCode.Joystick1Button9, true, 0, -1, true);
            addMapPlayerListResizeButton("MoveListMoreDown",  new Vector2(125f, -20), ">>", "+5", KeyCode.Joystick1Button9, true, 0, -5, true);
            
            // --- LIST SIZE MANIPULATION ---
            //Horizontal
            addMapPlayerListResizeButton("SizeListMoreLeft",  new Vector2(-125, -55), "<<", "-5", KeyCode.Joystick1Button10, false, -5, 0, false, true);
            addMapPlayerListResizeButton("SizeListLeft",      new Vector2(-90, -55),  "<",  "-1", KeyCode.Joystick1Button10, false, -1, 0, false);
            addMapPlayerListResizeButton("SizeListRight",     new Vector2(-55, -55),  ">",  "+1", KeyCode.Joystick1Button10, false, 1, 0, false);
            addMapPlayerListResizeButton("SizeListMoreRight", new Vector2(-20, -55),  ">>", "+5", KeyCode.Joystick1Button10, false, 5, 0, false);
            //Vertical
            addMapPlayerListResizeButton("SizeListMoreUp",    new Vector2(20, -55),   "<<", "-5", KeyCode.Joystick1Button10, true, 0, 5, false);
            addMapPlayerListResizeButton("SizeListUp",        new Vector2(55, -55),   "<",  "-1", KeyCode.Joystick1Button10, true, 0, 1, false);
            addMapPlayerListResizeButton("SizeListDown",      new Vector2(90, -55),   ">",  "+1", KeyCode.Joystick1Button10, true, 0, -1, false);
            addMapPlayerListResizeButton("SizeListMoreDown",  new Vector2(125, -55),  ">>", "+5", KeyCode.Joystick1Button10, true, 0, -5, false);

            createButtons(minimap);
            
            killsIconSprite = minimap.m_largeRoot.transform.Find("IconPanel2/IconDeath").GetComponent<Image>().sprite;
        }

        private void addMapPlayerListResizeButton(string name, Vector2 anchoredPosition, string text, string tooltip, KeyCode keyCode, bool spinClockwise90, int xChange, int yChange, bool positionBtn, bool hintActive = false)
        {
            GameObject buttonGO = GameObject.Instantiate(InventoryGui.instance.m_skillsDialog.transform.Find("SkillsFrame/Closebutton").gameObject, panelRoot.transform, false);
            buttonGO.name = name;
            buttonGO.SetActive(false); //Hidden by default
            buttonGO.transform.SetParent(panelRoot.transform, false);
            buttonGO.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
            buttonGO.GetComponent<RectTransform>().sizeDelta = new Vector2(32, 32);
            ControllerUtils.BindGamePad(buttonGO.transform, keyCode, Vector2.zero, hintActive);
            if (spinClockwise90)
                buttonGO.GetComponent<RectTransform>().localEulerAngles = new Vector3(0f, 0f, -90f);
            
            UITooltip nameGOTooltip = buttonGO.AddComponent<UITooltip>();
            nameGOTooltip.m_tooltipPrefab = GameObject.Instantiate(
                InventoryGui.instance.transform.Find("root/Info/Skills").GetComponent<UITooltip>().m_tooltipPrefab);
            nameGOTooltip.m_text = tooltip;
            
            Button button = buttonGO.GetComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent();
            if (positionBtn) {
                button.onClick.AddListener(() =>
                {
                    panelRT.anchoredPosition = new Vector2(panelRT.anchoredPosition.x + xChange, panelRT.anchoredPosition.y + yChange); //Faster refresh
                    ConfigurationFile.mapPlayersListPosition.Value = panelRT.anchoredPosition; //Save in config
                });
            } else {
                button.onClick.AddListener(() =>
                {
                    panelRT.sizeDelta = new Vector2(panelRT.sizeDelta.x + xChange, panelRT.sizeDelta.y + yChange); //Faster refresh
                    ConfigurationFile.mapPlayersListSize.Value = panelRT.sizeDelta; //Save in config
                });
            }

            TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();
            buttonText.fontStyle = FontStyles.Normal;
            buttonText.color = new Color(1f, 0.7176f, 0.3603f);
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.text = text;
            
            moveListButtonGOs.Add(buttonGO);
        }

        private void createButtons(Minimap minimap)
        {
            // --- MAP PLAYERS LIST BUTTONS
            // SHOW/HIDE BUTTON
            GameObject showHidePanelButtonGO =
                GameObject.Instantiate(InventoryGui.instance.m_skillsDialog.transform.Find("SkillsFrame/Closebutton").gameObject,
                    minimap.transform.Find("large"));
            showHidePanelButtonGO.name = "PlayersListPanelButton";
            ControllerUtils.BindGamePad(showHidePanelButtonGO.transform, KeyCode.JoystickButton4, new Vector2(-172, 0));
            RectTransform showHidePanelButtonRt = showHidePanelButtonGO.GetComponent<RectTransform>();
            showHidePanelButtonRt.anchoredPosition = new Vector2(-680, 45);
            showHidePanelButton = showHidePanelButtonGO.GetComponent<Button>();
            TextMeshProUGUI buttonText = showHidePanelButton.GetComponentInChildren<TextMeshProUGUI>();
            buttonText.fontStyle = FontStyles.Normal;
            buttonText.color = new Color(1f, 0.7176f, 0.3603f);
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.text = ConfigurationFile.playersListPanelButtonText.Value;
            
            // MOVE BUTTON
            GameObject movePanelButtonGO = GameObject.Instantiate(InventoryGui.instance.m_skillsDialog.transform.Find("SkillsFrame/Closebutton").gameObject,
                    minimap.transform.Find("large"));
            movePanelButtonGO.name = "PlayersListMoveButton";
            ControllerUtils.BindGamePad(movePanelButtonGO.transform, KeyCode.JoystickButton9, new Vector2(-172, 0), false);
            RectTransform movePanelButtonRt = movePanelButtonGO.GetComponent<RectTransform>();
            movePanelButtonRt.anchoredPosition = new Vector2(-680, 90);
            movePanelButtonRt.sizeDelta = new Vector2(170, 46);
            movePanelButton = movePanelButtonGO.GetComponent<Button>();
            TextMeshProUGUI moveButtonText = movePanelButton.GetComponentInChildren<TextMeshProUGUI>();
            moveButtonText.fontStyle = FontStyles.Normal;
            moveButtonText.color = new Color(1f, 0.7176f, 0.3603f);
            moveButtonText.alignment = TextAlignmentOptions.Center;
            moveButtonText.text = ConfigurationFile.playersListSizeArrangeButtonText.Value;
            movePanelButton.onClick = new Button.ButtonClickedEvent();
            movePanelButton.onClick.AddListener(() =>
            {
                foreach (GameObject moveListButtonGO in moveListButtonGOs)
                {
                    moveListButtonGO.SetActive(!moveListButtonGO.activeSelf);
                }
            });
            
            // A-Z SORT BUTTON
            GameObject azSortButtonGO =
                GameObject.Instantiate(InventoryGui.instance.m_skillsDialog.transform.Find("SkillsFrame/Closebutton").gameObject,
                    minimap.transform.Find("large"));
            azSortButtonGO.name = "PlayersListPanelAZButton";
            ControllerUtils.BindGamePad(azSortButtonGO.transform, KeyCode.JoystickButton5, Vector2.zero);
            RectTransform azSortButtonRt = azSortButtonGO.GetComponent<RectTransform>();
            azSortButtonRt.anchoredPosition = new Vector2(-555, 45);
            azSortButtonRt.sizeDelta = new Vector2(70, 46);
            azSortButton = azSortButtonGO.GetComponent<Button>();
            TextMeshProUGUI azSortbuttonText = azSortButton.GetComponentInChildren<TextMeshProUGUI>();
            azSortbuttonText.fontStyle = FontStyles.Normal;
            azSortbuttonText.color = new Color(1f, 0.7176f, 0.3603f);
            azSortbuttonText.alignment = TextAlignmentOptions.Center;
            azSortbuttonText.text = "A-Z";
            azSortButton.onClick = new Button.ButtonClickedEvent();
            azSortButton.onClick.AddListener(() =>
            {
                orderType = PlayersListOrderType.ByName;
                if (azSortbuttonText.text.Equals("A-Z"))
                {
                    azSortbuttonText.text = "Z-A";
                    orderDirection = PlayersListOrderDirection.DESC;
                }
                else
                {
                    azSortbuttonText.text = "A-Z";
                    orderDirection = PlayersListOrderDirection.ASC;
                }
                RefreshContent(ZNet.instance.GetPlayerList(), false);
            });
            
            // LEVEL SORT BUTTON
            GameObject levelSortButtonGO = GameObject.Instantiate(InventoryGui.instance.m_skillsDialog.transform.Find("SkillsFrame/Closebutton").gameObject,
                    minimap.transform.Find("large"));
            levelSortButtonGO.name = "PlayersListPanelLevelButton";
            levelSortButtonGO.SetActive(EpicMMOSystem_API.IsLoaded());
            RectTransform levelSortButtonRt = levelSortButtonGO.GetComponent<RectTransform>();
            levelSortButtonRt.anchoredPosition = new Vector2(-555, 90);
            levelSortButtonRt.sizeDelta = new Vector2(70, 46);
            levelSortButton = levelSortButtonGO.GetComponent<Button>();
            TextMeshProUGUI levelSortButtonText = levelSortButton.GetComponentInChildren<TextMeshProUGUI>();
            levelSortButtonText.fontStyle = FontStyles.Normal;
            levelSortButtonText.color = new Color(1f, 0.7176f, 0.3603f);
            levelSortButtonText.alignment = TextAlignmentOptions.Center;
            levelSortButtonText.text = "1-100";
            levelSortButton.onClick = new Button.ButtonClickedEvent();
            levelSortButton.onClick.AddListener(() =>
            {
                orderType = PlayersListOrderType.ByLevel;
                if (levelSortButtonText.text.Equals("1-100"))
                {
                    levelSortButtonText.text = "100-1";
                    orderDirection = PlayersListOrderDirection.DESC;
                }
                else
                {
                    levelSortButtonText.text = "1-100";
                    orderDirection = PlayersListOrderDirection.ASC;
                }
                RefreshContent(ZNet.instance.GetPlayerList(), false);
            });
            
            showHidePanelButton.onClick = new Button.ButtonClickedEvent();
            showHidePanelButton.onClick.AddListener(() =>
            {
                panelRoot.SetActive(!panelRoot.activeSelf);
                movePanelButtonGO.SetActive(panelRoot.activeSelf);
                azSortButtonGO.SetActive(panelRoot.activeSelf);
                levelSortButtonGO.SetActive(panelRoot.activeSelf && EpicMMOSystem_API.IsLoaded());
            });
        }
        
        public void RefreshContent(List<ZNet.PlayerInfo> players, bool createNewCache)
        {
            // Clear previous entries
            foreach (var go in playerEntriesObjects)
                Object.Destroy(go);
            playerEntriesObjects.Clear();

            if (createNewCache)
                cachedPlayerEntries.Clear();
            else
            {
                //Remove already disconnected players
                List<PlayerEntry> cachedPlayerEntriesToRemove = new List<PlayerEntry>();
                foreach (var cachedPlayerEntry in cachedPlayerEntries)
                    if (!players.Exists(p => p.m_name.Equals(cachedPlayerEntry.name)))
                        cachedPlayerEntriesToRemove.Add(cachedPlayerEntry);

                foreach (var cachedPlayerEntryToRemove in cachedPlayerEntriesToRemove)
                    cachedPlayerEntries.Remove(cachedPlayerEntryToRemove);
            }

            //Group info 
            List<PlayerReference> groupPlayers = GameManager.GetGroupPlayers();

            // Connected players list
            AddTitleHeaderToScrollList(players.Count);
            
            // Sort list
            players = sortList(players);
            
            // Add people in the group first
            foreach (var info in players)
            {
                string playerName = info.m_name;
                bool isInCurrentGroup = groupPlayers.FindIndex(pRef => pRef.name.Equals(playerName)) >= 0;
                if (isInCurrentGroup)
                    AddRowToScrollList(info, true, createNewCache);
            }
            // Then people not in the group
            foreach (var info in players)
            {
                string playerName = info.m_name;
                bool isInCurrentGroup = groupPlayers.FindIndex(pRef => pRef.name.Equals(playerName)) >= 0;
                if (!isInCurrentGroup)
                    AddRowToScrollList(info, false, createNewCache);
            }
            
            // Add offline players
            List<string> allOnlineNames = players.Select(elem => elem.m_name).ToList();
            List<PlayerDataEntry> playerDataList = sortPlayerDataList(PlayerDataDatabase._data.Values
                .ToList()
                .FindAll(elem => !string.IsNullOrEmpty(elem.playerName) && !allOnlineNames.Contains(elem.playerName))); //removing already connected player entries
            foreach (var playerDataEntry in playerDataList)
            {
                ZNet.PlayerInfo ph = new ZNet.PlayerInfo() { m_name = playerDataEntry.playerName };
                AddRowToScrollList(ph, false, false, playerDataEntry);
            }

            // ----- SEND RPC MESSAGE TO EVERYONE TO REQUEST INFO AND FILL THE FIELDS WITH UPDATED VALUES ----- //
            Logger.Log("Sending request to everyone");
            ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody, "RPC_RequestPlayerRelevantInfo");
        }

        private List<ZNet.PlayerInfo> sortList(List<ZNet.PlayerInfo> players)
        {
            if (orderType == PlayersListOrderType.ByName)
            {
                if (orderDirection == PlayersListOrderDirection.ASC)
                    return players.OrderBy(p => p.m_name).ToList();
                else
                    return players.OrderBy(p => p.m_name).Reverse().ToList();
            }
            else
            {
                Dictionary<string, int> cachedLevels = cachedPlayerEntries.ToDictionary(
                    entry => entry.name, 
                    entry => entry.level <= 0 ? int.MaxValue : entry.level);
                if (!cachedLevels.Keys.Contains(Player.m_localPlayer.GetPlayerName())) {
                    cachedLevels.Add(Player.m_localPlayer.GetPlayerName(), EpicMMOSystem_API.GetLevel());
                }
                if (orderDirection == PlayersListOrderDirection.ASC)
                    return players.OrderBy(p => getCachedLevel(p.m_name, cachedLevels)).ToList();
                else
                    return players.OrderBy(p => getCachedLevel(p.m_name, cachedLevels)).Reverse().ToList();
            }
        }
        
        private List<PlayerDataEntry> sortPlayerDataList(List<PlayerDataEntry> players)
        {
            if (orderType == PlayersListOrderType.ByName)
            {
                if (orderDirection == PlayersListOrderDirection.ASC)
                    return players.OrderBy(p => p.playerName).ToList();
                else
                    return players.OrderBy(p => p.playerName).Reverse().ToList();
            }
            else if (orderType == PlayersListOrderType.ByLevel)
            {
                if (orderDirection == PlayersListOrderDirection.ASC)
                    return players.OrderBy(p => p.level).ToList();
                else
                    return players.OrderBy(p => p.level).Reverse().ToList();
            }

            return null;
        }

        private int getCachedLevel(string playerName, Dictionary<string, int> cachedLevels)
        {
            if (playerName.Equals(Player.m_localPlayer.GetPlayerName()))
                return EpicMMOSystem_API.GetLevel();
            if (cachedLevels.ContainsKey(playerName))
                return cachedLevels[playerName];
            return orderDirection == PlayersListOrderDirection.ASC ? int.MaxValue : int.MinValue;
        }

        private void AddTitleHeaderToScrollList(int playersCount)
        {
            var entry = new GameObject("Title_Row", typeof(RectTransform));
            entry.transform.SetParent(content.transform, false);
            RectTransform rt = entry.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1);
            rt.anchorMax = new Vector2(0.5f, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -10);
            rt.sizeDelta = ROW_SIZE_DELTA;
            
            var textGO = new GameObject("Title_Name", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGO.transform.SetParent(entry.transform, false);
            RectTransform textRt = textGO.GetComponent<RectTransform>();
            textRt.anchoredPosition = Vector2.zero;
            var text = textGO.GetComponent<TextMeshProUGUI>();
            text.name = "name";
            text.text = $"{ConfigurationFile.playersMapListTitle.Value}: <color=yellow>{playersCount}</color>";
            text.font = GameManager.getFontAsset("Valheim-Norse");
            text.fontSize = 22;
            text.color = Color.white;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            
            playerEntriesObjects.Add(entry);
        }
        
        private void AddRowToScrollList(ZNet.PlayerInfo info, bool isInCurrentGroup, bool newCache, PlayerDataEntry playerDataEntry = null)
        {
            // -------- CREATE ROW COMPONENTS ONLY WITH ICON/NAME -------- //
            var entry = new GameObject("Player_Row", typeof(RectTransform));
            entry.transform.SetParent(content.transform, false);
            RectTransform rt = entry.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1);
            rt.anchorMax = new Vector2(0.5f, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -10);
            rt.sizeDelta = ROW_SIZE_DELTA;
            
            //Admin Icon
            var adminIconGO = new GameObject("Admin_Icon", typeof(RectTransform), typeof(Image));
            adminIconGO.transform.SetParent(entry.transform, false);
            adminIconGO.SetActive(ConfigurationFile.mapPlayersAdminSpriteEnabled.Value == ConfigurationFile.Toggle.On && GameManager.IsAdmin(info.m_name));
            RectTransform adminImagePlayerIconRt = adminIconGO.GetComponent<RectTransform>();
            adminImagePlayerIconRt.sizeDelta = new Vector2(32, 32);
            adminImagePlayerIconRt.anchoredPosition = new Vector2(-233 + offsetStandardRowElements, 0);
            Image adminIcon = adminIconGO.GetComponent<Image>();
            adminIcon.sprite = ImageManager.getSpriteAdminImage();
            UITooltip adminIconGOTooltip = adminIconGO.AddComponent<UITooltip>();
            adminIconGOTooltip.m_tooltipPrefab = GameObject.Instantiate(
                InventoryGui.instance.transform.Find("root/Info/Skills").GetComponent<UITooltip>().m_tooltipPrefab);
            adminIconGOTooltip.m_text = ConfigurationFile.serverAdminText.Value;
            
            //Player Icon
            var iconGO = new GameObject("Player_Icon", typeof(RectTransform), typeof(Image));
            iconGO.transform.SetParent(entry.transform, false);
            RectTransform imagePlayerIconRt = iconGO.GetComponent<RectTransform>();
            imagePlayerIconRt.sizeDelta = new Vector2(32, 32);
            imagePlayerIconRt.anchoredPosition = new Vector2(-200 + offsetStandardRowElements, 0);
            Image playerIcon = iconGO.GetComponent<Image>();
            playerIcon.sprite = ImageManager.getSpriteIconVanillaImage(); //by default
            
            //Player Name
            var nameGO = new GameObject("Player_Name", typeof(RectTransform), typeof(TextMeshProUGUI));
            nameGO.transform.SetParent(entry.transform, false);
            RectTransform textRt = nameGO.GetComponent<RectTransform>();
            textRt.anchoredPosition = new Vector2(-80 + offsetStandardRowElements, 0);
            var nameText = GetTextEntryComponent(nameGO, "Name");
            if (info.m_name.Length < ConfigurationFile.maxPlayerNamesCharactersInList.Value)
            {
                nameText.text = info.m_name;
            } else {
                nameText.text = info.m_name.Substring(0, ConfigurationFile.maxPlayerNamesCharactersInList.Value - 3) + "...";
                UITooltip nameGOTooltip = nameGO.AddComponent<UITooltip>();
                nameGOTooltip.m_tooltipPrefab = GameObject.Instantiate(
                    InventoryGui.instance.transform.Find("root/Info/Skills").GetComponent<UITooltip>().m_tooltipPrefab);
                nameGOTooltip.m_text = info.m_name;
            }
            
            //Kills value in m_knownTexts
            var killsIconGO = new GameObject("Player_KillsIcon", typeof(RectTransform), typeof(Image));
            killsIconGO.transform.SetParent(entry.transform, false);
            killsIconGO.SetActive(info.m_name != Player.m_localPlayer.GetPlayerName());
            RectTransform killsIconRt = killsIconGO.GetComponent<RectTransform>();
            killsIconRt.sizeDelta = new Vector2(32, 32);
            killsIconRt.anchoredPosition = new Vector2(-30 + offsetStandardRowElements, 0);
            Image killsIcon = killsIconGO.GetComponent<Image>();
            killsIcon.sprite = killsIconSprite;
            killsIcon.color = new Color32(0, 255, 0, 255);
            UITooltip killsIconGOTooltip = killsIconGO.AddComponent<UITooltip>();
            killsIconGOTooltip.m_tooltipPrefab = GameObject.Instantiate(
                InventoryGui.instance.transform.Find("root/Info/Skills").GetComponent<UITooltip>().m_tooltipPrefab);
            killsIconGOTooltip.m_text = ConfigurationFile.greenSkullPlayersMapList.Value;

            var killsValueGO = new GameObject("Player_Kills_" + info.m_name, typeof(RectTransform), typeof(TextMeshProUGUI));
            killsValueGO.transform.SetParent(entry.transform, false);
            killsValueGO.SetActive(info.m_name != Player.m_localPlayer.GetPlayerName());
            RectTransform killsValueGORt = killsValueGO.GetComponent<RectTransform>();
            killsValueGORt.sizeDelta = new Vector2(32, 32);
            killsValueGORt.anchoredPosition = new Vector2(10 + offsetStandardRowElements, 0);
            TextMeshProUGUI killsValue = GetTextEntryComponent(killsValueGO, "Kills");
            
            //Killed value in m_knownTexts
            var killedByIconGO = new GameObject("Player_KilledByIcon", typeof(RectTransform), typeof(Image));
            killedByIconGO.transform.SetParent(entry.transform, false);
            killedByIconGO.SetActive(info.m_name != Player.m_localPlayer.GetPlayerName());
            RectTransform killedByIconRt = killedByIconGO.GetComponent<RectTransform>();
            killedByIconRt.sizeDelta = new Vector2(32, 32);
            killedByIconRt.anchoredPosition = new Vector2(50 + offsetStandardRowElements, 0);
            Image killedByIcon = killedByIconGO.GetComponent<Image>();
            killedByIcon.sprite = killsIconSprite;
            killedByIcon.color = new Color32(255, 0, 0, 255);
            UITooltip killedByIconGOTooltip = killedByIconGO.AddComponent<UITooltip>();
            killedByIconGOTooltip.m_tooltipPrefab = GameObject.Instantiate(
                InventoryGui.instance.transform.Find("root/Info/Skills").GetComponent<UITooltip>().m_tooltipPrefab);
            killedByIconGOTooltip.m_text = ConfigurationFile.redSkullPlayersMapList.Value;
            
            var killedByValueGO = new GameObject("Player_KilledBy_" + info.m_name, typeof(RectTransform), typeof(TextMeshProUGUI));
            killedByValueGO.transform.SetParent(entry.transform, false);
            killedByValueGO.SetActive(info.m_name != Player.m_localPlayer.GetPlayerName());
            RectTransform killedByValueGORt = killedByValueGO.GetComponent<RectTransform>();
            killedByValueGORt.sizeDelta = new Vector2(32, 32);
            killedByValueGORt.anchoredPosition = new Vector2(90 + offsetStandardRowElements, 0);
            TextMeshProUGUI killedByValue = GetTextEntryComponent(killedByValueGO, "KilledBy");

            //MMO Level
            var levelGO = new GameObject("Player_Level", typeof(RectTransform), typeof(TextMeshProUGUI));
            levelGO.transform.SetParent(entry.transform, false);
            levelGO.SetActive(EpicMMOSystem_API.IsLoaded());
            RectTransform killRt = levelGO.GetComponent<RectTransform>();
            killRt.anchoredPosition = new Vector2(215, 0);
            var levelText = GetTextEntryComponent(levelGO, "Level");
            levelText.text = "LVL: ???"; //init value

            //Player Guild icon
            var guildGO = new GameObject("Player_Guild", typeof(RectTransform), typeof(Image));
            guildGO.SetActive(false);
            guildGO.transform.SetParent(entry.transform, false);
            RectTransform guildRt = guildGO.GetComponent<RectTransform>();
            guildRt.sizeDelta = new Vector2(32, 32);
            guildRt.anchoredPosition = new Vector2(EpicMMOSystem_API.IsLoaded() ? 195 : 135, 0);
            Image imageGuild = guildGO.GetComponent<Image>();
            //Guild icon tooltip
            UITooltip guildTooltip = guildGO.AddComponent<UITooltip>();
            guildTooltip.m_tooltipPrefab = GameObject.Instantiate(
                InventoryGui.instance.transform.Find("root/Info/Skills").GetComponent<UITooltip>().m_tooltipPrefab);
            
            // Party invite/leave button
            Transform copyButton = InventoryGui.instance.m_skillsDialog.transform.Find("SkillsFrame/Closebutton");
            var btnParty = Object.Instantiate(copyButton.gameObject, entry.transform);
            btnParty.name = "PartyButton";
            btnParty.GetComponent<RectTransform>().sizeDelta = new Vector2(30, 30);
            btnParty.GetComponent<RectTransform>().anchoredPosition = new Vector2(EpicMMOSystem_API.IsLoaded() ? 230 : 170, 0);
            var btnPartyText = btnParty.GetComponentInChildren<TextMeshProUGUI>();
            btnPartyText.font = GameManager.getFontAsset("Valheim-AveriaSerifLibre");
            btnPartyText.fontStyle = FontStyles.Normal;
            btnPartyText.alignment = TextAlignmentOptions.Center;
            btnPartyText.text = isInCurrentGroup ? "-" : "+";
            var btnPartyButton = btnParty.GetComponent<Button>();
            btnPartyButton.onClick = new Button.ButtonClickedEvent();
            btnPartyButton.onClick.AddListener(() =>
            {
                // Invite or leave
                if (isInCurrentGroup)
                {
                    // Execute Leave party
                    Logger.Log("Disbanding party...");
                    Console.instance.TryRunCommand("leave");
                    MessageHud.instance.ShowMessage(MessageHud.MessageType.TopLeft, ConfigurationFile.disbandPartyText.Value);
                }
                else
                {
                    // Execute Invite party
                    Logger.Log($"Inviting {info.m_name} to party...");
                    Console.instance.TryRunCommand("invite "+info.m_name);
                    MessageHud.instance.ShowMessage(MessageHud.MessageType.TopLeft, ConfigurationFile.inviteSentToText.Value + info.m_name);
                }
            });
            //Party invite/leave button tooltip
            UITooltip partyButtonTooltip = btnParty.AddComponent<UITooltip>();
            partyButtonTooltip.m_tooltipPrefab = GameObject.Instantiate(
                InventoryGui.instance.transform.Find("root/Info/Skills").GetComponent<UITooltip>().m_tooltipPrefab);
            partyButtonTooltip.m_text = isInCurrentGroup ? ConfigurationFile.disbandPartyText.Value : ConfigurationFile.inviteToJoinPartyText.Value;

            playerEntriesObjects.Add(entry);

            killsValue.text = "0";
            killedByValue.text = "0";
            
            //Local player
            if (info.m_name == Player.m_localPlayer.GetPlayerName())
            {
                //1) Icon
                if (isInCurrentGroup)
                    playerIcon.sprite = ImageManager.getSpriteGroupIconImage();
                else
                    playerIcon.sprite = Player.m_localPlayer.IsPVPEnabled() ? ImageManager.getSpriteIconVanillaImage() : ImageManager.getSpriteIconPVEImage();
                
                // 2) Level
                levelText.text = $"LVL: {GetLevelText(EpicMMOSystem_API.GetLevel())}";
                
                // 3) Guild icon
                Guilds.Guild guild = Guilds.API.GetOwnGuild();
                if (guild != null)
                {
                    imageGuild.sprite = Guilds.API.GetGuildIconById(guild.General.icon);
                    guildTooltip.m_text = guild.Name;
                }
                guildGO.SetActive(Guilds.API.IsLoaded() && guild != null && imageGuild.sprite != null);
                
                // 4) Invite button
                btnParty.SetActive(isInCurrentGroup);
                
                return;
            }

            //Other player
            if (newCache)
                AddPlayerEntryToCachedPlayers(info, levelText, killsValue, killedByValue, playerIcon, imageGuild);
            else 
            {
                var knownTexts = (Dictionary<string, string>)GameManager.GetPrivateValue(Player.m_localPlayer, "m_knownTexts");
                // Kills number
                if (knownTexts.ContainsKey(GameManager.PREFIX_KILLS + info.m_name))
                    killsValue.text = knownTexts.GetValueSafe(GameManager.PREFIX_KILLS + info.m_name);
                // KilledBy number
                if (knownTexts.ContainsKey(GameManager.PREFIX_KILLEDBY + info.m_name))
                    killedByValue.text = knownTexts.GetValueSafe(GameManager.PREFIX_KILLEDBY + info.m_name);
                
                // -------- FILL FIELDS WITH OFFLINE PLAYER INFO -------- //
                if (playerDataEntry != null)
                {
                    //Offline player data
                    //1) Icon 
                    playerIcon.sprite = ImageManager.getSpriteBadConnectionImage();
                    //Icon tooltip
                    UITooltip iconTooltip = iconGO.AddComponent<UITooltip>();
                    iconTooltip.m_tooltipPrefab = GameObject.Instantiate(
                        InventoryGui.instance.transform.Find("root/Info/Skills").GetComponent<UITooltip>().m_tooltipPrefab);
                    if (DateTime.TryParse(playerDataEntry.lastSeen, out DateTime lastSeenDateTime))
                        iconTooltip.m_text = lastSeenDateTime.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    else
                        iconTooltip.m_text = playerDataEntry.lastSeen;
                    

                    // 2) Level
                    levelText.text = "LVL: " + playerDataEntry.level;

                    // 3) Guild icon
                    if (playerDataEntry.guildIconId != -1)
                    {
                        imageGuild.sprite = Guilds.API.GetGuildIconById(playerDataEntry.guildIconId);
                        guildTooltip.m_text = playerDataEntry.guildName;
                    }

                    guildGO.SetActive(Guilds.API.IsLoaded() && playerDataEntry.guildIconId != -1 && imageGuild.sprite != null);

                    // 4) Invite button
                    btnParty.SetActive(false);

                    return;
                }
                
                // -------- FILL FIELDS WITH CACHE -------- //
                PlayerEntry cachedPlayerEntry = cachedPlayerEntries.Find(pe => pe.name.Equals(info.m_name));
                if (cachedPlayerEntry != null)
                {
                    //1) Icon 
                    if (isInCurrentGroup)
                        playerIcon.sprite = ImageManager.getSpriteGroupIconImage();
                    else
                        playerIcon.sprite = cachedPlayerEntry.isPvP ? ImageManager.getSpriteIconVanillaImage() : ImageManager.getSpriteIconPVEImage();

                    // 2) Level
                    string cachedLevel = cachedPlayerEntry.GetLevelText();
                    if (int.TryParse(cachedLevel, out int result))
                        levelText.text = "LVL: " + GetLevelText(result);
                    else
                        levelText.text = "LVL: " + cachedLevel;
                    
                    // 3) Guild icon
                    if (cachedPlayerEntry.guildIconId != -1)
                    {
                        imageGuild.sprite = Guilds.API.GetGuildIconById(cachedPlayerEntry.guildIconId);
                        guildTooltip.m_text = cachedPlayerEntry.guildName;
                    }
                    guildGO.SetActive(Guilds.API.IsLoaded() && cachedPlayerEntry.guildIconId != -1 && imageGuild.sprite != null);
                    
                    // 4) Invite button
                    btnParty.SetActive(!isInCurrentGroup);
                    
                    //Rebind UI elements in cache
                    cachedPlayerEntry.rebind(killsValue, killedByValue, playerIcon, imageGuild);
                }
                else
                {
                    //New player connected after table creation
                    AddPlayerEntryToCachedPlayers(info, levelText, killsValue, killedByValue, playerIcon, imageGuild);
                }
            }
        }

        private string GetLevelText(int level)
        {
            if (EpicMMOSystem_API.IsMaxLevel(level))
                return "<color=yellow>"+level+"</color>";
            return level.ToString();
        }

        private void AddPlayerEntryToCachedPlayers(ZNet.PlayerInfo info, TextMeshProUGUI levelText, TextMeshProUGUI killsValue, TextMeshProUGUI killedByValue, Image playerIcon, Image imageGuild)
        {
            Logger.Log("[AddPlayerEntryToCachedPlayers] Adding...");
            cachedPlayerEntries.Add(new PlayerEntry
            {
                name = info.m_name,
                level = 0, //default
                isPvP = false, //default
                guildName = "", //default
                guildIconId = -1, //default
                iconPlayer = playerIcon,
                killsTimesUI = killsValue,
                killedByTimesUI = killedByValue,
                levelUI = levelText,
                guildIconUI = imageGuild
            });
            //Request the info with a message and update in response
            ZRoutedRpc.instance.InvokeRoutedRPC(info.m_characterID.UserID, "RPC_RequestPlayerRelevantInfo");
        }

        private TextMeshProUGUI GetTextEntryComponent(GameObject parent, string name)
        {
            var text = parent.GetComponent<TextMeshProUGUI>();
            text.name = name;
            text.font = GameManager.getFontAsset("Valheim-Norse");
            text.fontSize = 22;
            text.color = Color.white;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Left;
            return text;
        }

        public void UpdatePlayerRelevantInfo(RPC_PlayerRelevantInfo playerRelevantInfo)
        {
            Logger.Log($"[UpdatePlayerRelevantInfo] playerRelevantInfo: name {playerRelevantInfo.playerName}, level {playerRelevantInfo.level}, isPvP {playerRelevantInfo.isPvP}, guildName {playerRelevantInfo.guildName}, guildIconId {playerRelevantInfo.guildIconId}");
            
            //It has to exist at this point
            PlayerEntry playerEntry = cachedPlayerEntries.Find(p => p.name.Equals(playerRelevantInfo.playerName));
            if (playerEntry == null)
            {
                Logger.LogWarning("[UpdatePlayerRelevantInfo] playerEntry "+playerRelevantInfo.playerName+" not found.");
                return;
            }

            //Icon (UI)
            if (playerEntry.iconPlayer)
            {
                bool inGroup = Groups.API.GroupPlayers().FindIndex(p => p.name.Equals(playerRelevantInfo.playerName)) >= 0;
                Logger.Log("[UpdatePlayerRelevantInfo] isInGroup: " + inGroup);
                playerEntry.iconPlayer.sprite = inGroup
                    ? ImageManager.getSpriteGroupIconImage()
                    : playerRelevantInfo.isPvP
                        ? ImageManager.getSpriteIconVanillaImage()
                        : ImageManager.getSpriteIconPVEImage();
            }

            //isPvP
            playerEntry.isPvP = playerRelevantInfo.isPvP;
            
            //Kills number (UI)
            if (playerEntry.killsTimesUI)
            {
                var knownTexts = (Dictionary<string, string>)GameManager.GetPrivateValue(Player.m_localPlayer, "m_knownTexts");
                bool existKillsTimes = knownTexts.ContainsKey(GameManager.PREFIX_KILLS + playerRelevantInfo.playerName);
                Logger.Log("UpdatePlayerRelevantInfo - existKillsTimes: " + existKillsTimes);
                if (existKillsTimes)
                    playerEntry.killsTimesUI.text = knownTexts[GameManager.PREFIX_KILLS + playerRelevantInfo.playerName];
                else
                    playerEntry.killsTimesUI.text = "0";
            }
            //KilledBy number (UI)
            if (playerEntry.killedByTimesUI)
            {
                var knownTexts = (Dictionary<string, string>)GameManager.GetPrivateValue(Player.m_localPlayer, "m_knownTexts");
                bool existKilledByTimes = knownTexts.ContainsKey(GameManager.PREFIX_KILLEDBY + playerRelevantInfo.playerName);
                Logger.Log("UpdatePlayerRelevantInfo - existKilledByTimes: " + existKilledByTimes);
                if (existKilledByTimes)
                    playerEntry.killedByTimesUI.text = knownTexts[GameManager.PREFIX_KILLEDBY + playerRelevantInfo.playerName];
                else
                    playerEntry.killedByTimesUI.text = "0";
            }
            
            //Level
            playerEntry.level = playerRelevantInfo.level;
            //Level (UI)
            if (playerEntry.levelUI)
                playerEntry.levelUI.text = "LVL: " + playerRelevantInfo.GetLevelText();

            //Guild name
            playerEntry.guildName = playerRelevantInfo.guildName;
            //GuildIcon (UI)
            playerEntry.guildIconId = playerRelevantInfo.guildIconId;
            if (playerEntry.guildIconUI)
            {
                if (playerEntry.guildIconId != -1)
                {
                    Sprite spriteGuild = Guilds.API.GetGuildIconById(playerEntry.guildIconId);
                    if (spriteGuild == null)
                    {
                        Logger.LogWarning("Not sprite found for guildIconId " + playerEntry.guildIconId);
                        return;
                    }

                    playerEntry.guildIconUI.sprite = spriteGuild;
                }
            }

            //TODO Minimap icon visibility refresh
            //Minimap.instance.m_
        }

        public void UpdatePlayerKillsCount(string playerNameToFind, int newCount)
        {
            PlayerEntry cachedPlayer = cachedPlayerEntries.Find(cpe => cpe.name.Equals(playerNameToFind));
            if (cachedPlayer != null)
            {
                Logger.Log($"cachedPlayer {cachedPlayer.name} found. Updating kills count...");
                cachedPlayer.killsTimesUI.text = newCount.ToString();
            }
        }
        public void UpdatePlayerKilledByCount(string playerNameToFind, int newCount)
        {
            PlayerEntry cachedPlayer = cachedPlayerEntries.Find(cpe => cpe.name.Equals(playerNameToFind));
            if (cachedPlayer != null)
            {
                Logger.Log($"cachedPlayer {cachedPlayer.name} found. Updating killed by count...");
                cachedPlayer.killedByTimesUI.text = newCount.ToString();
            }
        }
    }
}
