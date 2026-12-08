/// <summary>
/// sloplike-combat-feel: every enemy attack that damages the hero, with the
/// time from its visible warning to the impact. The EditMode guard
/// (TelegraphCatalogTests) keeps this list complete against the sources
/// and every wind-up at or above <see cref="MinWindup"/>.
/// </summary>
public static class TelegraphCatalog
{
    /// <summary>Shortest wind-up a player can still react to (Goal D1/K1).</summary>
    public const float MinWindup = 0.4f;

    public struct Entry
    {
        /// <summary>Source file under Assets/Scripts that applies the hero damage.</summary>
        public string file;
        public string attack;
        public float windup;
        /// <summary>How the warning shows (ground ring, lane, orb, field ...).</summary>
        public string marker;

        public Entry(string file, string attack, float windup, string marker)
        {
            this.file = file;
            this.attack = attack;
            this.windup = windup;
            this.marker = marker;
        }
    }

    public static readonly Entry[] All =
    {
        new Entry("EnemyAttack.cs", "husk-strike", EnemyAttack.Windup, "attack-telegraph-ring"),
        new Entry("EnemyAttack.cs", "moorbrut-strike", 13f / 24f, "attack-telegraph-ring"),
        new Entry("DiabloProjectile.cs", "warden-fireball", RangedCaster.Telegraph, "growing-orb"),
        new Entry("Enemies/AshLancer.cs", "lancer-charge", AshLancer.Telegraph, "lane"),
        new Entry("Enemies/CinderThrall.cs", "thrall-blast", CinderThrall.BlastDelay, "blast-ring"),
        new Entry("Enemies/DuneAugur.cs", "shard-field", ShardField.Telegraph, "field-ring"),
        new Entry("Enemies/IndustrialRobot.cs", "robot-work-cycle", IndustrialRobot.Warning, "warning-light"),
        new Entry("Enemies/BossController.cs", "abbot-slam", BossController.SlamWindup, "boss-telegraph"),
        new Entry("Enemies/GlasswrightController.cs", "shard-lance", ShardLance.Telegraph, "lane"),
        new Entry("Enemies/GlasswrightController.cs", "shatter-nova", GlasswrightController.NovaWindup, "nova-ring"),
        new Entry("Bosses/MuskBossController.cs", "robot-ram", MuskBossController.RobotTelegraph, "lane"),
        new Entry("Bosses/MuskBossController.cs", "car-ram", MuskBossController.CarTelegraph, "lane"),
        new Entry("Bosses/AltmanBossController.cs", "ram", AltmanBossController.RamTelegraph, "attack-telegraph-line"),
        new Entry("Bosses/MaudeBossController.cs", "ram", MaudeBossController.RamTelegraph, "attack-telegraph-line"),
        new Entry("Enemies/Leaper.cs", "leap-landing", Leaper.Telegraph, "attack-telegraph-ring"),
        new Entry("Enemies/EliteAffix.cs", "volatile-blast", EliteAffix.BlastDelay, "attack-telegraph-ring"),
    };
}
