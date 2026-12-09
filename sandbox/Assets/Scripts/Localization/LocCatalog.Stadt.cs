/// <summary>Player text, domain 'stadt' (sloplike-ui-stadt: town panel redesign).</summary>
public static partial class LocCatalog
{
    static readonly Entry[] Stadt =
    {
        E("town.filter.all", "Alles", "All"),
        E("town.filter.weapons", "Waffen", "Weapons"),
        E("town.filter.armor", "Rüstung", "Armor"),
        E("town.filter.consumables", "Verbrauch", "Consumables"),
        E("town.key.close", "schließt", "closes"),
        E("town.close.plain", "Schließen", "Close"),
        E("town.key.closesave", "schließt und speichert", "closes and saves"),

        E("vendor.buy.pick", "Gegenstand wählen", "Pick an item"),
        E("vendor.resale", "Verkauf: 25 % des Preises", "Resale: 25 % of the price"),
        E("vendor.key.toggle", "öffnet und schließt", "opens and closes"),
        E("vendor.key.flask", "Energy-Shot", "Energy shot"),
        E("vendor.bag.hint", "Anklicken verkauft (25 %). Überfahren vergleicht mit der Ausrüstung.", "Click sells (25 %). Hover compares with your gear."),

        E("stash.bag.hint", "Anklicken legt den Gegenstand ins Schließfach.", "Click puts the item into the locker."),

        E("smith.gold", "GOLD", "GOLD"),
        E("smith.material", "MATERIAL", "MATERIAL"),
        E("smith.costlabel", "UMBAU KOSTET", "MOD COSTS"),
        E("smith.cost", "{0} Material + {1} Gold", "{0} material + {1} gold"),
        E("smith.step.item", "1 · GEGENSTAND", "1 · ITEM"),
        E("smith.step.affix", "2 · STAT", "2 · STAT"),
        E("smith.step.replacement", "3 · ERSATZ UND SPANNE", "3 · REPLACEMENT AND RANGE"),
        E("smith.yield.hint", "Zahl = Material beim Zerlegen", "Number = material from salvaging"),
        E("smith.locked", "gelockt", "locked"),
        E("smith.range", "{0:0.##}–{1:0.##} · St. {2}", "{0:0.##}–{1:0.##} · T{2}"),
        E("smith.btn.salvage", "Zerlegen (+{0} Material)", "Salvage (+{0} material)"),
        E("smith.btn.salvage.none", "Zerlegen", "Salvage"),
        E("smith.btn.reforge.cost", "Umbauen ({0} Material + {1} Gold)", "Mod ({0} material + {1} gold)"),

        E("contract.title", "AUFTRAGSBRETT", "CONTRACT BOARD"),
        E("contract.active", "AKTIVER AUFTRAG", "ACTIVE CONTRACT"),
        E("contract.offers", "ANGEBOTE", "OFFERS"),
        E("contract.offers.locked", "ANGEBOTE (erst den aktiven Auftrag abschließen oder aufgeben)", "OFFERS (finish or abandon the active contract first)"),
        E("contract.type.hunt", "Jagd", "Hunt"),
        E("contract.type.recovery", "Bergung", "Recovery"),
        E("contract.gold", "{0} Gold", "{0} gold"),
        E("contract.btn.accept", "Annehmen", "Accept"),
        E("contract.btn.abandon", "Aufgeben", "Abandon"),
        E("contract.btn.claim", "Belohnung abholen", "Claim reward"),
        E("contract.hint", "Ein Auftrag zur Zeit. Die Belohnung holst du hier am Brett ab.", "One contract at a time. Claim the reward here at the board."),
        E("contract.notice.accepted", "Auftrag angenommen: {0}.", "Contract accepted: {0}."),
        E("contract.notice.busy", "Du hast schon einen Auftrag.", "You already hold a contract."),
        E("contract.notice.abandoned", "Auftrag aufgegeben. Die Angebote stehen wieder offen.", "Contract abandoned. The offers are open again."),
        E("contract.notice.cannotabandon", "Nur ein offener Auftrag lässt sich aufgeben.", "Only an open contract can be abandoned."),
        E("contract.notice.claimed", "Belohnung abgeholt.", "Reward claimed."),
        E("contract.notice.claimfailed", "Abholen gerade nicht möglich. Die Belohnung bleibt.", "Claim failed. The reward stays."),

        E("shrine.risk.heal.title", "Voll-Repair", "Full repair"),
        E("shrine.risk.heal.body", "Sofort volles Leben. Der Deal ist danach durch.", "Full life right now. The deal is done afterwards."),
        E("shrine.risk.face.title", "Wächter fordern", "Challenge the warden"),
        E("shrine.risk.face.body", "Ein übertakteter Wächter mit {0} Leben erscheint. Fällt er, wartet hier ein seltener Gegenstand.", "An overclocked warden with {0} life appears. When it falls, a rare item waits here."),
        E("shrine.risk.reward.title", "Seltener Drop", "Rare drop"),

        E("waypoint.key.click", "Klick", "Click"),
        E("waypoint.key.travel", "Transfer", "Transfer"),
    };
}
