using BepInEx.Configuration;
using BepInEx;
using System;
using System.IO;
using PvPBiomeDominions.Helpers;
using PvPBiomeDominions.PositionManagement;
using PvPBiomeDominions.RulesManagement;
using PvPBiomeDominions.TombstoneManagement;
using ServerSync;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PvPBiomeDominions
{
    public enum ScareEffect
    {
        None,
        Burning,
        Frost,
        Lightning,
        Poison
    }
    internal class ConfigurationFile
    {
        public enum Toggle
        {
            On = 1,
            Off = 0
        }
        private static ConfigEntry<bool> _serverConfigLocked = null;

        public static ConfigEntry<bool> debug;
        public static ConfigEntry<Toggle> mapPlayersAdminSpriteEnabled;
        public static ConfigEntry<string> mapPlayersAdminSpriteName;
        public static ConfigEntry<Vector2> mapPlayersListPosition;
        public static ConfigEntry<Vector2> mapPlayersListSize;
        public static ConfigEntry<float> mapPlayersListTransparency;
        public static ConfigEntry<bool> mapPinColoring;
        public static ConfigEntry<int> maxPlayerNamesCharactersInList;
        public static ConfigEntry<Toggle> showMessageWhenLootingYourTombstone;
        public static ConfigEntry<DeathPinMapRule> pveDeathPinMapRule;
        public static ConfigEntry<DeathPinMapRule> pvpDeathPinMapRule;
        

        public static ConfigFile configFile;
        private static readonly string ConfigFileName = PvPBiomeDominions.GUID + ".cfg";
        private static readonly string ConfigFileFullPath = Paths.ConfigPath + Path.DirectorySeparatorChar + ConfigFileName;

        public static readonly ConfigSync ConfigSync = new ConfigSync(PvPBiomeDominions.GUID)
        {
            DisplayName = PvPBiomeDominions.NAME,
            CurrentVersion = PvPBiomeDominions.VERSION,
            MinimumRequiredVersion = PvPBiomeDominions.VERSION
        };
        
        //PVP Management
        public static ConfigEntry<Toggle> pvpAdminExempt;
        public static ConfigEntry<PvPWardRule> pvpRuleInWards;
        public static ConfigEntry<PvPBiomeRule> pvpRuleInMeadows;
        public static ConfigEntry<PvPBiomeRule> pvpRuleInBlackForest;
        public static ConfigEntry<PvPBiomeRule> pvpRuleInSwamp;
        public static ConfigEntry<PvPBiomeRule> pvpRuleInMountain;
        public static ConfigEntry<PvPBiomeRule> pvpRuleInPlains;
        public static ConfigEntry<PvPBiomeRule> pvpRuleInMistlands;
        public static ConfigEntry<PvPBiomeRule> pvpRuleInAshlands;
        public static ConfigEntry<PvPBiomeRule> pvpRuleInDeepNorth;
        public static ConfigEntry<PvPBiomeRule> pvpRuleInOcean;
        public static ConfigEntry<float> waitingTimeBeforeUpdatingBiomePvPStatus;
        public static ConfigEntry<float> waitingTimeAfterDyingToFightPlayersAgain; 
        public static ConfigEntry<string> tombstoneLootAlertMessage;
        public static ConfigEntry<string> tombstoneDestroyAlertMessage;
        public static ConfigEntry<string> forbidLootOtherTombstonesMessage;
        public static ConfigEntry<int> pvpMinimapPlayersListRefresh;
        public static ConfigEntry<Toggle> dayMessageOff;
        public static ConfigEntry<float> waterImpactDamage;

        //Position management
        public static ConfigEntry<Toggle> positionAdminExempt;
        public static ConfigEntry<PositionSharingWardRule> positionRuleInWards;
        public static ConfigEntry<PositionSharingBiomeRule> positionRuleInMeadows;
        public static ConfigEntry<PositionSharingBiomeRule> positionRuleInBlackForest;
        public static ConfigEntry<PositionSharingBiomeRule> positionRuleInSwamp;
        public static ConfigEntry<PositionSharingBiomeRule> positionRuleInMountain;
        public static ConfigEntry<PositionSharingBiomeRule> positionRuleInPlains;
        public static ConfigEntry<PositionSharingBiomeRule> positionRuleInMistlands;
        public static ConfigEntry<PositionSharingBiomeRule> positionRuleInAshlands;
        public static ConfigEntry<PositionSharingBiomeRule> positionRuleInDeepNorth;
        public static ConfigEntry<PositionSharingBiomeRule> positionRuleInOcean;
        
        //Other mods integration
        public static ConfigEntry<string> pvpRuleInCustomBiomes;
        public static ConfigEntry<string> positionRuleInCustomBiomes;
        public static ConfigEntry<string> wardCreationForbiddenInCustomBiomes;
        public static ConfigEntry<string> forbiddenEquipmentInCustomBiomes;
        public static ConfigEntry<string> forbiddenAttackInCustomBiomes;
        
        //Translations
        public static ConfigEntry<string> serverAdminText;
        public static ConfigEntry<string> playersListPanelButtonText;
        public static ConfigEntry<string> playersListSizeArrangeButtonText;
        public static ConfigEntry<string> playersMapListTitle;
        public static ConfigEntry<string> wardCreationNotAllowed;
        public static ConfigEntry<string> pvpSpawnProtection;
        public static ConfigEntry<string> pvpSpawnProtectionDescription;
        public static ConfigEntry<string> greenSkullPlayersMapList;
        public static ConfigEntry<string> redSkullPlayersMapList;
        public static ConfigEntry<string> inviteToJoinPartyText;
        public static ConfigEntry<string> inviteSentToText;
        public static ConfigEntry<string> disbandedPartyText;
        public static ConfigEntry<string> disbandPartyText;
        public static ConfigEntry<string> maxWardsReachedText;
        
        
        //Wards creation
        public static ConfigEntry<Toggle> wardCreationInMeadows;
        public static ConfigEntry<Toggle> wardCreationInBlackForest;
        public static ConfigEntry<Toggle> wardCreationInSwamp;
        public static ConfigEntry<Toggle> wardCreationInMountain;
        public static ConfigEntry<Toggle> wardCreationInPlains;
        public static ConfigEntry<Toggle> wardCreationInMistlands;
        public static ConfigEntry<Toggle> wardCreationInAshlands;
        public static ConfigEntry<Toggle> wardCreationInDeepNorth;
        public static ConfigEntry<Toggle> wardCreationInOcean;
        public static ConfigEntry<string> wardModsPrefabIds;
        
        public static ConfigEntry<int> maxWardsInMeadows;
        public static ConfigEntry<int> maxWardsInBlackForest;
        public static ConfigEntry<int> maxWardsInSwamp;
        public static ConfigEntry<int> maxWardsInMountain;
        public static ConfigEntry<int> maxWardsInPlains;
        public static ConfigEntry<int> maxWardsInMistlands;
        public static ConfigEntry<int> maxWardsInAshlands;
        public static ConfigEntry<int> maxWardsInDeepNorth;
        public static ConfigEntry<int> maxWardsInOcean;
        public static ConfigEntry<string> maxWardsInCustomBiomes;
        
        //Tombstones
        public static ConfigEntry<Toggle> pveAllowLootOtherTombstones;
        public static ConfigEntry<Toggle> pveNoItemLoss;
        public static ConfigEntry<Toggle> pveKeepEquipped;
        public static ConfigEntry<Toggle> pveKeepHotbar;
        public static ConfigEntry<string> pveExceptionPrefabIds;
        public static ConfigEntry<Toggle> pvpAllowLootOtherTombstones;
        public static ConfigEntry<Toggle> pvpNoItemLoss;
        public static ConfigEntry<Toggle> pvpKeepEquipped;
        public static ConfigEntry<Toggle> pvpKeepHotbar;
        public static ConfigEntry<string> pvpExceptionPrefabIds;
        
        //Communication
        public static ConfigEntry<Toggle> logoutInChatMessage;
        public static ConfigEntry<string> logoutMessage;
        public static ConfigEntry<Toggle> welcomeInChatMessage;
        
        //Forbidden Rules
        public static ConfigEntry<ScareEffect> scareEffect;
        public static ConfigEntry<int> scareEffectDuration;
        
        //Equipment
        public static ConfigEntry<Toggle> forbiddenEquipmentAdminExempt;
        public static ConfigEntry<Toggle> forbiddenEquipmentIgnoreInWards;
        public static ConfigEntry<string> forbiddenEquipmentRuleInAllBiomes;
        public static ConfigEntry<string> forbiddenEquipmentRuleInMeadows;
        public static ConfigEntry<string> forbiddenEquipmentRuleInBlackForest;
        public static ConfigEntry<string> forbiddenEquipmentRuleInSwamp;
        public static ConfigEntry<string> forbiddenEquipmentRuleInMountain;
        public static ConfigEntry<string> forbiddenEquipmentRuleInPlains;
        public static ConfigEntry<string> forbiddenEquipmentRuleInMistlands;
        public static ConfigEntry<string> forbiddenEquipmentRuleInAshlands;
        public static ConfigEntry<string> forbiddenEquipmentRuleInDeepNorth;
        public static ConfigEntry<string> forbiddenEquipmentRuleInOcean;
        //Attack
        public static ConfigEntry<Toggle> forbiddenAttackAdminExempt; 
        public static ConfigEntry<Toggle> forbiddenAttackIgnoreInWards;
        public static ConfigEntry<string> forbiddenAttackRuleInAllBiomes;
        public static ConfigEntry<string> forbiddenAttackRuleInMeadows;
        public static ConfigEntry<string> forbiddenAttackRuleInBlackForest;
        public static ConfigEntry<string> forbiddenAttackRuleInSwamp;
        public static ConfigEntry<string> forbiddenAttackRuleInMountain;
        public static ConfigEntry<string> forbiddenAttackRuleInPlains;
        public static ConfigEntry<string> forbiddenAttackRuleInMistlands;
        public static ConfigEntry<string> forbiddenAttackRuleInAshlands;
        public static ConfigEntry<string> forbiddenAttackRuleInDeepNorth;
        public static ConfigEntry<string> forbiddenAttackRuleInOcean;
               

        internal static void LoadConfig(BaseUnityPlugin plugin)
        {
            {
                configFile = plugin.Config;

                _serverConfigLocked = config("1 - General", "Lock Configuration", true, new ConfigDescription("If on, the configuration is locked and can be changed by server admins only."));
                _ = ConfigSync.AddLockingConfigEntry(_serverConfigLocked);

                debug = config("1 - General", "DebugMode", false, new ConfigDescription("Enabling/Disabling the debugging in the console (default = false)"), false);
                mapPlayersAdminSpriteEnabled = config("1 - General", "Map Players Admin Sprite Enabled", Toggle.On, new ConfigDescription("If on, an image will be used on the left side of the admin player in the map players list (default = On)"));
                mapPlayersAdminSpriteName = config("1 - General", "Map Players Admin Sprite Name", "CrownofValheim", new ConfigDescription("Sprite name to use in the map players list when an admin is connected in the server (default = CrownofValheim)"));
                mapPlayersListPosition = config("1 - General", "Map Players List Position", new Vector2(-533, 100), new ConfigDescription("Left corner position for the map players list (default: x=-568, y=100)"), false);
                mapPlayersListSize = config("1 - General", "Map Players List Size", new Vector2(500, 620), new ConfigDescription("Width/Height for the map players list size (default: x=420, y=620)"), false);
                mapPlayersListTransparency = config("1 - General", "Map Players List Transparency", 0.5f, new ConfigDescription("Background transparency of the map players list (default: 0.5)", new AcceptableValueRange<float>(0, 1)), false);
                mapPinColoring = config("1 - General", "Map Pins PvP Coloring", true, new ConfigDescription("Enable/disable the pins coloring in the player maps according to their pvp status"), false);
                maxPlayerNamesCharactersInList = config("1 - General", "Max Player Names Number of Characters In List", 15, new ConfigDescription("Limits the player name shown in the map players list and replace by '...' when too long to avoid overlap with other elements"), false);
                pvpMinimapPlayersListRefresh = config("1 - General", "Map Players List Refresh", 10, new ConfigDescription("Time in seconds to refresh the players list in the map."));
                dayMessageOff = config("1.1 - Miscellaneous", "Turn off Day Message", Toggle.Off, new ConfigDescription("If on, the mod will disable the day count message when attempting to display it on the player's screen."));
                waterImpactDamage = config("1.1 - Miscellaneous", "Water Impact Damage", 10f, new ConfigDescription("Water impact damage ships receive when sailing"));

                pvpAdminExempt = config("2 - PvP Settings", "Admin Exempt", Toggle.On, new ConfigDescription("If on, server admins can bypass the pvp biomes rules."));
                pvpRuleInWards = config("2 - PvP Settings", "PvP Rule In Wards (override biome)", PvPWardRule.FollowBiomeRule, new ConfigDescription("Set up the pvp rule inside wards, overriding biome rules if it's needed. Possible values: Pvp,Pve,PlayerChoice,FollowBiomeRule."));
                pvpRuleInMeadows = config("2 - PvP Settings", "Biome 1 - Meadows Rule", PvPBiomeRule.PlayerChoose, new ConfigDescription("Set up the pvp rule in Meadows. Possible values: Pvp,Pve,PlayerChoice."));
                pvpRuleInBlackForest = config("2 - PvP Settings", "Biome 2 - Black Forest Rule", PvPBiomeRule.PlayerChoose, new ConfigDescription("Set up the pvp rule in Black Forest. Possible values: Pvp,Pve,PlayerChoice."));
                pvpRuleInSwamp = config("2 - PvP Settings", "Biome 3 - Swamp Rule", PvPBiomeRule.PlayerChoose, new ConfigDescription("Set up the pvp rule in Swamp. Possible values: Pvp,Pve,PlayerChoice."));
                pvpRuleInMountain = config("2 - PvP Settings", "Biome 4 - Mountain Rule", PvPBiomeRule.PlayerChoose, new ConfigDescription("Set up the pvp rule in Mountain. Possible values: Pvp,Pve,PlayerChoice."));
                pvpRuleInPlains = config("2 - PvP Settings", "Biome 5 - Plains Rule", PvPBiomeRule.PlayerChoose, new ConfigDescription("Set up the pvp rule in Plains. Possible values: Pvp,Pve,PlayerChoice."));
                pvpRuleInMistlands = config("2 - PvP Settings", "Biome 6 - Mistlands Rule", PvPBiomeRule.PlayerChoose, new ConfigDescription("Set up the pvp rule in Mistlands. Possible values: Pvp,Pve,PlayerChoice."));
                pvpRuleInAshlands = config("2 - PvP Settings", "Biome 7 - Ashlands Rule", PvPBiomeRule.PlayerChoose, new ConfigDescription("Set up the pvp rule in Ashlands. Possible values: Pvp,Pve,PlayerChoice."));
                pvpRuleInDeepNorth = config("2 - PvP Settings", "Biome 8 - Deep North Rule", PvPBiomeRule.PlayerChoose, new ConfigDescription("Set up the pvp rule in Deep North. Possible values: Pvp,Pve,PlayerChoice."));
                pvpRuleInOcean = config("2 - PvP Settings", "Biome 9 - Ocean Rule", PvPBiomeRule.PlayerChoose, new ConfigDescription("Set up the pvp rule in Ocean. Possible values: Pvp,Pve,PlayerChoice."));
                waitingTimeBeforeUpdatingBiomePvPStatus = config("2 - PvP Settings", "Waiting Time Before Updating Biome PvP Status (seconds)", 0f, new ConfigDescription("Set up the waiting time before swapping to PvE or PvP area and take effect"));
                waitingTimeAfterDyingToFightPlayersAgain = config("2 - PvP Settings", "Waiting Time After Dying To Fight Players Again (minutes)", 5f, new ConfigDescription("Grant a grace period before people can kill you or you can kill them again"));
                
                positionAdminExempt = config("3 - Map Position", "Admin Exempt", Toggle.On, new ConfigDescription("If on, server admins can bypass the 'Position Always On' rules.")); 
                positionRuleInWards = config("3 - Map Position", "Position Rule In Wards (override biome)", PositionSharingWardRule.FollowBiomeRule, new ConfigDescription("Set up the position sharing in wards, overriding biome rules if it's needed. Possible values: HidePlayer,ShowPlayer,PlayerChoice,FollowBiomeRule"));
                positionRuleInMeadows = config("3 - Map Position", "Biome 1 - Meadows Rule", PositionSharingBiomeRule.ShowPlayer, new ConfigDescription("Set up the position sharing rule in Meadows. Possible values: HidePlayer,ShowPlayer,PlayerChoice."));
                positionRuleInBlackForest = config("3 - Map Position", "Biome 2 - Black Forest Rule", PositionSharingBiomeRule.ShowPlayer, new ConfigDescription("Set up the position sharing in Black Forest. Possible values: HidePlayer,ShowPlayer,PlayerChoice."));
                positionRuleInSwamp = config("3 - Map Position", "Biome 3 - Swamp Rule", PositionSharingBiomeRule.ShowPlayer, new ConfigDescription("Set up the position sharing in Swamp. Possible values: HidePlayer,ShowPlayer,PlayerChoice."));
                positionRuleInMountain = config("3 - Map Position", "Biome 4 - Mountain Rule", PositionSharingBiomeRule.ShowPlayer, new ConfigDescription("Set up the position sharing in Mountain. Possible values: HidePlayer,ShowPlayer,PlayerChoice."));
                positionRuleInPlains = config("3 - Map Position", "Biome 5 - Plains Rule", PositionSharingBiomeRule.ShowPlayer, new ConfigDescription("Set up the position sharing in Plains. Possible values: HidePlayer,ShowPlayer,PlayerChoice."));
                positionRuleInMistlands = config("3 - Map Position", "Biome 6 - Mistlands Rule", PositionSharingBiomeRule.ShowPlayer, new ConfigDescription("Set up the position sharing in Mistlands. Possible values: HidePlayer,ShowPlayer,PlayerChoice."));
                positionRuleInAshlands = config("3 - Map Position", "Biome 7 - Ashlands Rule", PositionSharingBiomeRule.ShowPlayer, new ConfigDescription("Set up the position sharing in Ashlands. Possible values: HidePlayer,ShowPlayer,PlayerChoice."));
                positionRuleInDeepNorth = config("3 - Map Position", "Biome 8 - Deep North Rule", PositionSharingBiomeRule.ShowPlayer, new ConfigDescription("Set up the position sharing in Deep North. Possible values: HidePlayer,ShowPlayer,PlayerChoice."));
                positionRuleInOcean = config("3 - Map Position", "Biome 9 - Ocean Rule", PositionSharingBiomeRule.ShowPlayer, new ConfigDescription("Set up the position sharing in Ocean. Possible values: HidePlayer,ShowPlayer,PlayerChoice."));
                
                pvpRuleInCustomBiomes = config("4 - Mods integration", "Custom Biomes - PvP Rules", "", new ConfigDescription("Semicolon-separated list of custom biome pvp rules. Use colon to indicate the rule. Examples: Wonderland:Pve;Warland:Pvp;Doubtland:PlayerChoose"));
                positionRuleInCustomBiomes = config("4 - Mods integration", "Custom Biomes - Position Sharing Rules", "", new ConfigDescription("Semicolon-separated list of position sharing custom biome rules. Use colon to indicate the rule. Examples: Wonderland:ShowPlayer;Warland:HidePlayer;Doubtland:PlayerChoice"));
                wardCreationForbiddenInCustomBiomes = config("4 - Mods integration", "Custom Biomes - Ward forbidden", "", new ConfigDescription("Comma-separated list of custom biomes where wards are forbidden. Example: Warland,AmazoniaLand"));
                forbiddenEquipmentInCustomBiomes = config("4 - Mods integration", "Custom Biomes - Forbidden Equipment Rules", "", new ConfigDescription("Semicolon-separated list of forbidden equip to use in custom biome rules. Use colon to separate the biome name and the comma-separated list of equip names. Example: Wonderland:StaffRedTroll,StaffSkeleton;Quietland:StaffRedTroll,StaffSkeleton"));
                forbiddenAttackInCustomBiomes = config("4 - Mods integration", "Custom Biomes - Forbidden Attack Rules", "", new ConfigDescription("Semicolon-separated list of forbidden weapons to use in attacks in custom biome rules. Use colon to separate the biome name and the comma-separated list of equip names. Example: Wonderland:StaffRedTroll,StaffSkeleton;Quietland:StaffRedTroll,StaffSkeleton"));

                serverAdminText = config("5 - Translations", "Server Admin Text", "SERVER ADMIN", new ConfigDescription("Tooltip text for server admin icon in the map players list."));
                playersListPanelButtonText = config("5 - Translations", "Players List Panel Button Text", "Show/Hide list", new ConfigDescription("Button name used to show/hide the players panel list in the minimap."));
                playersListSizeArrangeButtonText = config("5 - Translations", "Players List Size Arrange Button Text", "Arrange list size", new ConfigDescription("Button name used to arrange the players panel list size in the minimap."));
                playersMapListTitle = config("5 - Translations", "Players Map List Title", "Players", new ConfigDescription("Title of the map players list with connected count."));
                wardCreationNotAllowed = config("5 - Translations", "Ward Creation Not Allowed", "Ward Creation is not allowed in this biome", new ConfigDescription("Title of the map players list with connected count."));
                pvpSpawnProtection = config("5 - Translations", "PvP Spawn Protection", "PvP Spawn Protection", new ConfigDescription("Title of the pvp protection buff text after dying by a player."));
                pvpSpawnProtectionDescription = config("5 - Translations", "PvP Spawn Protection Description", "You are temporarily immune to PvP damage.", new ConfigDescription("Description of the pvp protection buff text after dying by a player."));
                greenSkullPlayersMapList = config("5 - Translations", "Players Map List Green Skull Tooltip", "Number of times you killed this player.", new ConfigDescription("Tooltip text of the green skull icon in the map players list."));
                redSkullPlayersMapList = config("5 - Translations", "Players Map List Red Skull Tooltip", "Number of times you were killed by this player.", new ConfigDescription("Tooltip text of the red skull icon in the map players list."));
                tombstoneLootAlertMessage = config("5 - Translations", "Tombstone Looting Alert Message", "<color=red>{0} is looting your tombstone!</color>", new ConfigDescription("Shows alert on tombstone owner screen when being looted by a different player"));
                tombstoneDestroyAlertMessage = config("5 - Translations", "Tombstone Destroy Alert Message", "<color=red>{0} sacked and destroyed your tombstone!</color>", new ConfigDescription("Shows alert on tombstone owner screen when destroyed by a different player"));
                forbidLootOtherTombstonesMessage = config("5 - Translations", "Forbid Loot Other Tombstones Message", "Looting other tombstones is <color=red>FORBIDDEN</color> in this biome!", new ConfigDescription("Message to show when tombstones cannot be looted in the current biome."));
                inviteToJoinPartyText = config("5 - Translations", "Invite to Join Party Text", "Invite to Join Party", new ConfigDescription("Button name used to invite a player directly from the map players list."));
                inviteSentToText = config("5 - Translations", "Invite Sent to Text", "Invite Sent to ", new ConfigDescription("Text at the top left screen when joining a party with the map players list button."));
                disbandPartyText = config("5 - Translations", "Disband Party Text", "Disband Party", new ConfigDescription("Button name used to disband party from the map players list."));
                disbandedPartyText = config("5 - Translations", "Disbanded Party Text", "Disbanded party", new ConfigDescription("Text at the top left screen when leaving a party with the map players list button."));
                maxWardsReachedText = config("5 - Translations", "Max Wards Reached Text", "You have reached the maximum number of wards allowed ({0}) in this biome!", new ConfigDescription("Text at the center screen when trying to place a ward and the player has reached the maximum number of wards allowed in this biome. {0} is the maximum amount."));
                
                wardCreationInMeadows = config("6 - Ward Creation", "Ward Creation 1 - Meadows Rule", Toggle.On, new ConfigDescription("Enable/disable if the player can place wards in Meadows."));
                wardCreationInBlackForest = config("6 - Ward Creation", "Ward Creation 2 - Black Forest Rule", Toggle.On, new ConfigDescription("Enable/disable if the player can place wards in Black Forest."));
                wardCreationInSwamp = config("6 - Ward Creation", "Ward Creation 3 - Swamp Rule", Toggle.On, new ConfigDescription("Enable/disable if the player can place wards in Swamp."));
                wardCreationInMountain = config("6 - Ward Creation", "Ward Creation 4 - Mountain Rule", Toggle.On, new ConfigDescription("Enable/disable if the player can place wards in Mountains."));
                wardCreationInPlains = config("6 - Ward Creation", "Ward Creation 5 - Plains Rule", Toggle.On, new ConfigDescription("Enable/disable if the player can place wards in Plains."));
                wardCreationInMistlands = config("6 - Ward Creation", "Ward Creation 6 - Mistlands Rule", Toggle.On, new ConfigDescription("Enable/disable if the player can place wards in Mistlands."));
                wardCreationInAshlands = config("6 - Ward Creation", "Ward Creation 7 - Ashlands Rule", Toggle.On, new ConfigDescription("Enable/disable if the player can place wards in Ashlands."));
                wardCreationInDeepNorth = config("6 - Ward Creation", "Ward Creation 8 - Deep North Rule", Toggle.On, new ConfigDescription("Enable/disable if the player can place wards in Deep North."));
                wardCreationInOcean = config("6 - Ward Creation", "Ward Creation 9 - Ocean Rule", Toggle.On, new ConfigDescription("Enable/disable if the player can place wards in Ocean."));
                wardModsPrefabIds = config("6 - Ward Creation", "Ward Creation Mods PrefabIds", "Thorward", new ConfigDescription("Comma-separated list of extra ward pieces from other mods to include in the ward creation check (default = Thorward)."));

                maxWardsInMeadows = config("6.1 - Wards per player", "Max Wards 1 - Meadows", -1, "Maximum guardian stones per character in Meadows. -1 = unlimited.");
                maxWardsInBlackForest = config("6.1 - Wards per player", "Max Wards 2 - BlackForest", -1, "Maximum guardian stones per character in Black Forest. -1 = unlimited.");
                maxWardsInSwamp = config("6.1 - Wards per player", "Max Wards 3 - Swamp", -1, "Maximum guardian stones per character in Swamp. -1 = unlimited."); 
                maxWardsInMountain = config("6.1 - Wards per player", "Max Wards 4 - Mountain", -1, "Maximum guardian stones per character in Mountain. -1 = unlimited.");
                maxWardsInPlains = config("6.1 - Wards per player", "Max Wards 5 - Plains", -1, "Maximum guardian stones per character in Plains. -1 = unlimited.");
                maxWardsInMistlands = config("6.1 - Wards per player", "Max Wards 6 - Mistlands", -1, "Maximum guardian stones per character in Mistlands. -1 = unlimited.");
                maxWardsInAshlands = config("6.1 - Wards per player", "Max Wards 7 - AshLands", -1, "Maximum guardian stones per character in Ashlands. -1 = unlimited.");
                maxWardsInDeepNorth = config("6.1 - Wards per player", "Max Wards 8 - DeepNorth", -1, "Maximum guardian stones per character in Deep North. -1 = unlimited.");
                maxWardsInOcean = config("6.1 - Wards per player", "Max Wards 9 - Ocean", -1, "Maximum guardian stones per character in Ocean. -1 = unlimited.");
                maxWardsInCustomBiomes = config("6.1 - Wards per player", "Max Wards in Custom Biomes", "", "Comma separated list of custom biomes with their ward limits. Use semicolon to separate the biome name and the limit. Example: Wonderland:3;Warland:0;Doubtland:1");

                showMessageWhenLootingYourTombstone = config("7 - Tombstones", "Show Message When Looting Your Tombstone", Toggle.On, new ConfigDescription("Enable/disable showing alert in your screen when your tombstone is being looted."));
                pveAllowLootOtherTombstones = config("7.1 - Tombstones PvE", "PvE - Allow Loot Other Tombstones", Toggle.On, new ConfigDescription("If on, in PvE areas all tombstones can be looted."));
                pveNoItemLoss = config("7.1 - Tombstones PvE", "PvE - No Items Loss On Death", Toggle.Off, new ConfigDescription("If on, in PvE areas no items will be lost upon death by all means whatsoever and hence tombstone won't be created."));
                pveKeepEquipped = config("7.1 - Tombstones PvE", "PvE - Keep Equipped Items On Death", Toggle.Off, new ConfigDescription("If on, in PvE areas equipped items such as armors, weapons, utilities... will keep with the dead player and won't go to the tombstone."));
                pveKeepHotbar = config("7.1 - Tombstones PvE", "PvE - Keep Hotbar Items On Death", Toggle.Off, new ConfigDescription("If on, in PvE areas items in the hotbar from slot 1 to 8 will keep with the dead player and won't go to the tombstone."));
                pveExceptionPrefabIds = config("7.1 - Tombstones PvE", "PvE - Exception PrefabIds", "", new ConfigDescription("Comma-separated list with prefab ids of items that will still go to the tombstone despite the set rules in PvE areas."));
                pveDeathPinMapRule = config("7.1 - Tombstones PvE", "Death Pin Map Rule in PvE", DeathPinMapRule.Default, new ConfigDescription("Enable/disable how to remove your death pin in the map automatically in pve biomes."));
                pvpAllowLootOtherTombstones = config("7.2 - Tombstones PvP", "PvP - Allow Loot Other Tombstones", Toggle.On, new ConfigDescription("If on, in PvP areas all tombstones can be looted."));
                pvpNoItemLoss = config("7.2 - Tombstones PvP", "PvP - No Items Loss On Death", Toggle.Off, new ConfigDescription("If on, in PvP areas no items will be lost upon death by all means whatsoever and hence tombstone won't be created."));
                pvpKeepEquipped = config("7.2 - Tombstones PvP", "PvP - Keep Equipped Items On Death", Toggle.Off, new ConfigDescription("If on, in PvP areas equipped items such as armors, weapons, utilities... will keep with the dead player and won't go to the tombstone."));
                pvpKeepHotbar = config("7.2 - Tombstones PvP", "PvP - Keep Hotbar Items On Death", Toggle.Off, new ConfigDescription("If on, in PvP areas items in the hotbar from slot 1 to 8 will keep with the dead player and won't go to the tombstone."));
                pvpExceptionPrefabIds = config("7.2 - Tombstones PvP", "PvP - Exception PrefabIds", "", new ConfigDescription("Comma-separated list with prefab ids of items that will still go to the tombstone despite the set rules in PvP areas."));
                pvpDeathPinMapRule = config("7.2 - Tombstones PvP", "Death Pin Map Rule in PvP", DeathPinMapRule.Default, new ConfigDescription("Enable/disable how to remove your death pin in the map automatically in pvp biomes."));
                
                logoutInChatMessage = config("8 - Communication", "Logout In Chat Message", Toggle.Off, new ConfigDescription("Decide when the player must send the welcome message automatically in the chat for everyone when logging out."));
                logoutMessage = config("8 - Communication", "Logout Message", "{0} said bye for now.", new ConfigDescription("Message to show in the chat when a player leaves the world."));
                welcomeInChatMessage = config("8 - Communication", "Welcome In Chat Message", Toggle.On, new ConfigDescription("Decide when the player must send the welcome message automatically in the chat for everyone when logging in."));

                scareEffect = config("9 - Forbidden Rules", "Scare Effect", ScareEffect.Lightning, "Set up the effect when trying doing a forbidden action (default = Lightning)");
                scareEffectDuration = config("9 - Forbidden Rules", "Scare Effect Duration", 3, "Duration in seconds of the scare effect (default = 3)");

                forbiddenEquipmentAdminExempt = config("9.1 - Forbidden Equipment", "Admin Exempt", Toggle.On, new ConfigDescription("If on, server admins can bypass the 'Forbidden equipment' rules.")); 
                forbiddenEquipmentIgnoreInWards = config("9.1 - Forbidden Equipment", "Ignore In Wards (override biome)", Toggle.Off, new ConfigDescription("If on, biome rule is ignored inside wards."));
                forbiddenEquipmentRuleInAllBiomes = config("9.1 - Forbidden Equipment", "All Biomes Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in any biomes."));
                forbiddenEquipmentRuleInMeadows = config("9.1 - Forbidden Equipment", "Biome 1 - Meadows Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in Meadows."));
                forbiddenEquipmentRuleInBlackForest = config("9.1 - Forbidden Equipment", "Biome 2 - Black Forest Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in Black Forest."));
                forbiddenEquipmentRuleInSwamp = config("9.1 - Forbidden Equipment", "Biome 3 - Swamp Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in Swamp."));
                forbiddenEquipmentRuleInMountain = config("9.1 - Forbidden Equipment", "Biome 4 - Mountain Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in Mountain."));
                forbiddenEquipmentRuleInPlains = config("9.1 - Forbidden Equipment", "Biome 5 - Plains Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in Plains."));
                forbiddenEquipmentRuleInMistlands = config("9.1 - Forbidden Equipment", "Biome 6 - Mistlands Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in Mistlands."));
                forbiddenEquipmentRuleInAshlands = config("9.1 - Forbidden Equipment", "Biome 7 - Ashlands Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in Ashlands."));
                forbiddenEquipmentRuleInDeepNorth = config("9.1 - Forbidden Equipment", "Biome 8 - Deep North Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in Deep North."));
                forbiddenEquipmentRuleInOcean = config("9.1 - Forbidden Equipment", "Biome 9 - Ocean Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to equip in Ocean."));
                
                forbiddenAttackAdminExempt = config("9.2 - Forbidden Attack", "Admin Exempt", Toggle.On, new ConfigDescription("If on, server admins can bypass the 'Forbidden Attack' rules.")); 
                forbiddenAttackIgnoreInWards = config("9.2 - Forbidden Attack", "Ignore In Wards (override biome)", Toggle.Off, new ConfigDescription("If on, biome rule is ignored inside wards."));
                forbiddenAttackRuleInAllBiomes = config("9.2 - Forbidden Attack", "All Biomes Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in any biomes."));
                forbiddenAttackRuleInMeadows = config("9.2 - Forbidden Attack", "Biome 1 - Meadows Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in Meadows."));
                forbiddenAttackRuleInBlackForest = config("9.2 - Forbidden Attack", "Biome 2 - Black Forest Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in Black Forest."));
                forbiddenAttackRuleInSwamp = config("9.2 - Forbidden Attack", "Biome 3 - Swamp Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in Swamp."));
                forbiddenAttackRuleInMountain = config("9.2 - Forbidden Attack", "Biome 4 - Mountain Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in Mountain."));
                forbiddenAttackRuleInPlains = config("9.2 - Forbidden Attack", "Biome 5 - Plains Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in Plains."));
                forbiddenAttackRuleInMistlands = config("9.2 - Forbidden Attack", "Biome 6 - Mistlands Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in Mistlands."));
                forbiddenAttackRuleInAshlands = config("9.2 - Forbidden Attack", "Biome 7 - Ashlands Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in Ashlands."));
                forbiddenAttackRuleInDeepNorth = config("9.2 - Forbidden Attack", "Biome 8 - Deep North Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in Deep North."));
                forbiddenAttackRuleInOcean = config("9.2 - Forbidden Attack", "Biome 9 - Ocean Rule", "", new ConfigDescription("Comma-separated list of forbidden prefab ids to use in attacks in Ocean."));
                
                SetupWatcher();
            }
        }

        private static void SetupWatcher()
        {
            FileSystemWatcher watcher = new FileSystemWatcher(Paths.ConfigPath, ConfigFileName);
            watcher.Changed += ReadConfigValues;
            watcher.Created += ReadConfigValues;
            watcher.Renamed += ReadConfigValues;
            watcher.IncludeSubdirectories = true;
            watcher.SynchronizingObject = ThreadingHelper.SynchronizingObject;
            watcher.EnableRaisingEvents = true;
        }

        private static void ReadConfigValues(object sender, FileSystemEventArgs e)
        {
            if (!File.Exists(ConfigFileFullPath)) return;
            try
            {
                Logger.Log("Attempting to reload configuration...");
                configFile.Reload();
                SettingsChanged(null, null);
            }
            catch (Exception ex)
            {
                Logger.LogError($"There was an issue loading {ConfigFileName}. {ex}");
            }
        }

        private static void SettingsChanged(object sender, EventArgs e)
        {
            // Immediate Refresh elements
            if (MinimapUpdatePatch.panel != null)
            {
                MinimapUpdatePatch.panel.showHidePanelButton.GetComponentInChildren<TextMeshProUGUI>().text = playersListPanelButtonText.Value;
                MinimapUpdatePatch.panel.movePanelButton.GetComponentInChildren<TextMeshProUGUI>().text = playersListSizeArrangeButtonText.Value;
                MinimapUpdatePatch.panel.panelRT.anchoredPosition = mapPlayersListPosition.Value;
                MinimapUpdatePatch.panel.panelRT.sizeDelta = mapPlayersListSize.Value;
                MinimapUpdatePatch.panel.panelRoot.GetComponent<Image>().color = new Color(0, 0, 0, mapPlayersListTransparency.Value);
            }
            ImageManager.getSpriteAdminImage(true);
            
            //Refresh PvP Buff text
            if (Player.m_localPlayer != null)
            {
                if (waitingTimeAfterDyingToFightPlayersAgain.Value > 0)
                {
                    foreach (var se in Player.m_localPlayer.GetSEMan().GetStatusEffects())
                    {
                        if (se.name.Equals(nameof(SE_PvPSpawnImmunity)))
                        {
                            se.m_name = pvpSpawnProtection.Value;
                            se.m_tooltip = pvpSpawnProtectionDescription.Value;
                            se.m_ttl = Math.Max(0.01f, waitingTimeAfterDyingToFightPlayersAgain.Value * 60f);
                        }
                    }
                }
                else
                {
                    foreach (var se in Player.m_localPlayer.GetSEMan().GetStatusEffects())
                    {
                        if (se.name.Equals(nameof(SE_PvPSpawnImmunity)))
                        {
                            se.m_ttl = 0.01f;
                        }
                    }
                }
            }
        }

        private static ConfigEntry<T> config<T>(string group, string name, T value, string description,
            bool synchronizedSetting = true)
        {
            return config(group, name, value, new ConfigDescription(description), synchronizedSetting);
        }

        private static ConfigEntry<T> config<T>(string group, string name, T value, ConfigDescription description,
            bool synchronizedSetting = true)
        {
            ConfigDescription extendedDescription =
                new ConfigDescription(
                    description.Description +
                    (synchronizedSetting ? " [Synced with Server]" : " [Not Synced with Server]"),
                    description.AcceptableValues, description.Tags);
            ConfigEntry<T> configEntry = configFile.Bind(group, name, value, extendedDescription);
            //var configEntry = Config.Bind(group, name, value, description);

            SyncedConfigEntry<T> syncedConfigEntry = ConfigSync.AddConfigEntry(configEntry);
            syncedConfigEntry.SynchronizedConfig = synchronizedSetting;

            return configEntry;
        }
    }
}
