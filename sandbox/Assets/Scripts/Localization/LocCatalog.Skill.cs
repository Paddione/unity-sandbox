/// <summary>Player text, domain 'skill': one effect/combo line per skill (sloplike-cyberpunk-world-quests).</summary>
public static partial class LocCatalog
{
    static readonly Entry[] Skill =
    {
        // Base set
        E("skill.desc.fireball", "Hitzepuls, der beim Aufprall im Umkreis explodiert.", "A thermal pulse that bursts on impact."),
        E("skill.desc.arrow", "Schneller Rail-Bolzen auf ein einzelnes Ziel.", "A fast rail bolt at a single target."),
        // Sektor-Tank
        E("skill.desc.cleave", "Rundumschlag. Zerschmettern: Betäubte Gegner nehmen 50 % mehr Schaden. Vergeltung: setzt die Ladung aus dem Firewall-Schild frei.", "A swing around you. Shatter: stunned foes take 50% more. Retribution: releases your Firewall Guard charge."),
        E("skill.desc.mirehook", "Kette auf den ersten Gegner in der Linie: zieht ihn vor dich, bremst ihn mit Kühlmittel und provoziert ihn.", "Chains the first foe in line: pulls it in front of you, slows it with coolant and taunts it."),
        E("skill.desc.seismicslam", "Rack-Beben betäubt alle Gegner um dich. Kurzschluss: Verlangsamte Gegner bleiben doppelt so lange betäubt.", "Stuns every foe around you. Short Circuit: slowed foes stay stunned twice as long."),
        E("skill.desc.bogcharge", "Ansturm bis 6 m: Jeder Gegner auf der Bahn nimmt Schaden und wird verlangsamt.", "Charge up to 6 m: every foe in the lane is struck and slowed."),
        E("skill.desc.mireground", "Öl-Lache zu deinen Füßen (6 s): verlangsamt Gegner und schadet ihnen jede Sekunde.", "A coolant spill at your feet (6 s): slows foes and hurts them every second."),
        E("skill.desc.ironvow", "Schild von 10 Leben, provoziert alle Gegner in 8 m. Erlittener Schaden lädt die Vergeltung deines nächsten Kabel-Schnitts.", "10 HP shield, taunts every foe within 8 m. Damage taken charges your next Cable Cleave's Retribution."),
        // Feed-Supporterin
        E("skill.desc.lanternbolt", "Signal-Puls, der ein Ziel durchbohrt.", "A signal bolt that pierces one target."),
        E("skill.desc.wisps", "Startet Micro-Drohnen, die an deiner Seite kämpfen.", "Deploys micro drones that fight beside you."),
        E("skill.desc.searinghalo", "Overheat-Ring um dich herum.", "An overheating ring around you."),
        E("skill.desc.veilstep", "Proxy-Blink durch den Sektor, bis zu 6 m.", "A proxy blink across the sector, up to 6 m."),
        E("skill.desc.mendinglight", "Heilt den nächsten verletzten Verbündeten.", "Patches the nearest injured ally."),
        E("skill.desc.renewingcircle", "Heilt dich und alle Verbündeten im Patch-Feld.", "Patches you and every ally in the field."),
        // Leaker
        E("skill.desc.quickshot", "Schneller Burst. Zündschuss: Trifft er eine Akku-Bombe, zündet sie sofort mit 50 % mehr Wucht.", "A fast burst. Spark Shot: through a Battery Bomb it sets it off at once, 50% harder."),
        E("skill.desc.bladeflurry", "Klingen im Frontkegel. Exploit: Geblendete Gegner nehmen 50 % mehr Schaden.", "Blades through the frontal cone. Exploit: blinded foes take 50% more."),
        E("skill.desc.smokepot", "Nebel-Ventil (5 s): Gegner im Dampf sind geblendet und verfehlen ihre Schläge.", "Vent cloud (5 s): foes inside are blinded and miss their swings."),
        E("skill.desc.shadowroll", "Ghost-Roll bis 5 m. Hinterhalt: Dein nächster Treffer ist kritisch.", "Roll up to 5 m. Ambush: your next hit is a critical hit."),
        E("skill.desc.venomvial", "Säure-Ampulle: 2 Säurestapel auf alle Getroffenen (je 1 Schaden pro Sekunde, bis 5 Stapel).", "Acid vial: 2 acid stacks on every foe hit (1 damage per second each, up to 5)."),
        E("skill.desc.powderkeg", "Akku-Bombe mit 1,5 s Zünder. Thermal-Runaway: verbrennt Säure für 2 Schaden pro Stapel.", "Battery bomb on a 1.5 s timer. Thermal Runaway: burns off acid for 2 damage per stack."),
    };
}
