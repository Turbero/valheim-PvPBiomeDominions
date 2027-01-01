using JetBrains.Annotations;

namespace PvPBiomeDominions.PositionManagement.PlayersDatabase
{
    public class PlayerDataEntry
    {
        public string playerName { get; set; }
        public int level { get; set; }
        [CanBeNull] public string guildName { get; set; }
        public int guildIconId { get; set; }
        public string lastSeen { get; set; }
    }
}