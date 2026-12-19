### CHANGELOG

## 1.8.6

Little tweak to map players list:
  * Added admin icon to admin players on the left side of the player row. The icon and the visibility can be changed in the config file (enabled by default)
  * TODO: Added button in each player row to invite them to your party or disband if you are already in one.
  * TODO: Translate "admin" y "invite to party"

## 1.8.5

* Fixed log error when opening map and some player level is being calculated (sorry again!)

## 1.8.4

* Fixed level tooltip in map players list. Sorry!

## 1.8.3

* Added new options to block equipping or attacking equipment globally in any biome
* Forbidden equipment is now removed after changing biomes if any is forbidden in the new biome
* Added option in .cfg file to regulate transparency of the map players list (default = 0.5, from 0 to 1)
* Player level with max level reached will be colored in yellow

## 1.8.2

* Fix for red messages about equipping rules

## 1.8.1

* Fixed issue when equipping/attacking in wards with ignore wards off.

## 1.8.0

New section "9 - Forbidden Rules" with list of prefab ids per biome:
  * block equipping certain items in "9.1 - Forbidden Equipment" section (example: block feather cape in mountains, just an example!)
  * block attacking with certain weapons in "9.2 - Forbidden Attack" section (example: block trollstav in meadows, poor newbies!)
  * choose if the rules are ignored in wards
  * select the scare effect when a player attempts to violate the rule: None, Burning, Frost, Lightning or Poison

Others:
  * "Turn off Day Message" moved to new section "1.1 - Miscellaneous" 
  * Added option to decide how much water impact damage ships receive when sailing to section "1.1 - Miscellaneous"
  * Added labels and tooltips to width/position arrange buttons in map player list
  
## 1.7.9

* Fixed issue with sorting button by level

## 1.7.7

* Fixed: vanilla icon not loading correctly sometimes and flooding the log with warnings when loading into a game
* Changed: when installing the mod for first time the initial values of pvp rules in all biomes will be "PlayerChoose" (as in vanilla by default) instead of "Pvp". Change them as you wish once installed.

## 1.7.7

* Fixed black screen when dying

## 1.7.6

* Fixed ServerSync

## 1.7.5

* ServerSync upgrade for version 1.0 compatibility

## 1.7.4

* Recompiled for compatibility with version 1.0

## 1.7.3

* Additions to map players list:
  * Added small buttons around the list box to manually adjust the position (first row) and size (second row) in-game for your convenience.
  * Added tooltip to shortened names at the beginning of each row
  * Added button to sort players list by level (only visible when WackyEpicMMOSystem is installed)

## 1.7.2

* Fixed some UI items in the map players list and added some exception protections.
* Sort list button now shown/hidden along players list when clicking the show/hide list button

## 1.7.1

* Fixed logout message to only print it when the logout option is enabled and the logout message is not blank in the configuration

## 1.7.0

* Added new section "8 - Communication" to decide if an automatic message should be sent when logging in or out:
  * The welcome message is the vanilla one (enabled by default), the logout message is a new option in the .cfg file (disabled by default)
  * The logout message can be customized with player name using the wildcard "{0}".
  * both messages can be enabled or disabled
* Removed EpicMMOLevelDifference options (better use the native options in that mod)

## 1.6.7

* Added controller support fur UI map buttons.

## 1.6.6

* Reorganized section "Tombstones" into "Tombstones (General)", "Tombstones PvE" and "Tombstones PvP" (delete and recreate .cfg file if any confusion)

* Added two new config options under Tombstone management section for PvE and PvP death map pin rules to manage the behavior:
  * Default → no changes (behaves like vanilla: always added to the map)
  * Remove When Looting Or Empty → pin is removed when player removes the whole content of the tombstone plus if he dies with inventory empty no pin is created
  * No Pins → no pins are created in the map regardless the player inventory

## 1.6.5

* Fixed issue with tombstone looting rules when the player inventory is not empty before looting his own tombstone

## 1.6.4

* Fixed tombstone rules to apply only to tombstones (it was applying to all containers by mistake)

## 1.6.3

* Custom biome pvp/position configurations are separated by semicolon, and wards by comma. Fixed configuration notes (they were wrong but the mod was working as intended)

## 1.6.2

* Fixed issue with pve/pvp icon color introduced in previous version, sorry! 

## 1.6.1

* Added config options to set up pvp, position sharing and ward rules in custom biomes with Expand World mods under "Mods integration" config file section
* Small code refactoring

## 1.6.0

New tombstone configuration features:
* Added new section to configure the items that will go into tombstones when the player dies. You can choose any combination of the next options (all disabled by default):
  * no item loss (will override the rest)
  * keep equipped
  * keep hotbar (slot 1 to 8)
* These options can be configured for PvE and PvP areas separately. For example: you can configure to keep all your items if dying in PvE but losing all but armor in PvP.
* Added new option to handle a list of prefabNames of items to exclude from all selected tombstone rules. For example: you can enable "keep equipped" to keep your armor but add exception for BeltStrength, Demister, Wishbone, any backpack id from mods... which will always drop.
* Added new option to allow looting the tombstones of other players depending on the PvE/PvP player status (by default you can loot everything everywhere)

Others:
* Added tooltip to guild icons with guild names and green/red skull icons for clarification
* Added option to hide "day x" message at the beginning of each day (default = false, activate manually in the .cfg file)

Fixed:
* temporary white square in guild icon until this is loaded
* console issue first time a player logs in into a world

## 1.5.0

Added:
* GuildsAPI integration. Now guild icons of each player are shown at the end of each data player row.
* new option to configure a small delay between biomes when PvP status changes (to avoid abusing running to PvE area to be safe). Delay is zero by default (disabled). Adjust as you need.
* new option to give a pvp immunity buff for some minutes before being able to engage in pvp battle after dying (disabled by default). Damage done and received is zero while this buff is active.

Changed some configurations:
* Added translations for pvp immunity buff
* "Show Message When Looting Your Tombstone" moved to "2 - PvP Settings" category
* "Map Players List Refresh" moved to "1 - General"

Fixed:
* some console issues when showing some UI elements for first time

## 1.4.1

* Fixed log error when using "die" console command

## 1.4.0

Added:
* number of times a player has killed (green) to and has been killed (red) by each player connected in the server in the map players list
* new button to sort map players list by name

Fixed:
* Removed configuration for players panel size (it was useless) but you can still reposition it.
* Removed warnings when opening map

IMPORTANT: delete config file and let the mod recreate it to resize the panel properly (if you feel confident, change values manually after update)

## 1.3.2

* Fix for white squares in icons not showing sometimes the corresponding sprite in map window when not loaded correctly

## 1.3.1

* Fixed issue when opening map with players of the same name in the same world (there was a disabled feature for future interfering)

## 1.3.0

* Added new rules in config for wards placement in each biome to decide if it can be placed by the player (default = true)
* Included an extra option to consider different wards from other mod pieces by adding their prefabIds (initiated with value for WoL mod)

## 1.2.3

* Map players list position and size configuration changes apply immediately now
* Fixed issue showing the map players list if admins are exempt of position sharing
* Attempt to fix position sharing issue when player spawns into a world

## 1.2.2

* End of player name replaced by "..." if too long (configurable in .cfg)
* Added toggle to enable/disable the alerts sent to the tombstone owners
* Fixed issue in compendium to hide unnecessary custom entries

## 1.2.1

* Group members are now shown at the top of the map players list and then the rest of the connected players in the server
* Added protection against some exceptions until UI components are loaded

## 1.2.0

* Added to the map players list:
  * title header with connected players count
  * re-position from configuration file if playing with different screen sizes
  * epicMMO level (if installed)
* Added option to enable/disable the map player pins coloring according to their pvp status (enabled by default)
* Fixed tombstone alerts when the owner is far away from the player who opens the tombstone
* Fixed translation of the button to show/hide map players list

## 1.1.1

* Fix for Pinnacle mod player pins, they don't turn blue anymore.
* Added GroupsAPI integration.
* Fixed some colouring maps, but still some known issues to be resolved.

## 1.1.0

* New: added panel on the minimap with a list of connected players and their pve/pvp status. It can be hidden with a new button in the bottom left corner of the map.
* New: if WackyEpicMMOSystem mod from WackyMole is installed, set up the maximum difference in levels that players can fight between them in pvp areas.
  * Disabled by default
  * Default by 100. Use lower number in the configuration file to make it more effective.
  * Tip: If this is enabled and you still want to have friendly battles at someone's house, choose the option "PlayerChoose" in "PvP Rule In Wards (override biome)" to let the owner set up pvp and use wooden weapons!
* Changed minimap player pin colors: blue if they are in pve areas and red if they are in pvp areas (when their positions are visible)
* Added option to refresh config for sync issues when showing players position (default = 30 seconds)

## 1.0.2

* Added alerts to tombstone owner screen when the tomb is looted or destroyed by a different player. Leave blank in config file for not sending anything.
* Modified position sharing icon to be blue in pve areas and red in pvp areas.

## 1.0.1

Something went wrong with the packaging and the dll didn't want to load. Now it will. So sorry!!! Big apologies!

## 1.0.0

Initial version featuring PvP and Position Sharing management