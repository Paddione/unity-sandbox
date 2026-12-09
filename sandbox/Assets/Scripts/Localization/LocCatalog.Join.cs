/// <summary>Player text, domain 'join' (sloplike-deutsch-story).</summary>
public static partial class LocCatalog
{
    static readonly Entry[] Join =
    {
        E("join.btn.server", "Server beitreten", "Join server"),
        E("join.btn.host", "Leiten", "Host"),
        E("join.btn.join", "Beitreten", "Join"),
        E("join.btn.close", "Schließen", "Close"),
        E("join.btn.hostrelay", "Relay leiten", "Host relay"),
        E("join.btn.joincode", "Per Code beitreten", "Join by code"),
        E("join.status.offline", "Offline (kein NetworkManager)", "Offline (no NetworkManager)"),
        E("join.status.leaving", "Sitzung wird verlassen …", "Leaving session…"),
        E("join.status.servererror", "Server: {0}", "Server: {0}"),
        E("join.status.searching", "Server: Suche läuft …", "Server: searching…"),
        E("join.status.serverconnected", "Mit dem Sloplike-Server verbunden", "Connected to the Sloplike server"),
        E("join.status.serverdown", "Server nicht erreichbar ({0}), es geht allein weiter", "Server unavailable ({0}), playing solo"),
        E("join.status.relayconnecting", "Relay-Code {0}: Verbindung wird aufgebaut …", "Relay code {0}: connecting…"),
        E("join.status.relaycreating", "Relay: Sitzung wird erstellt …", "Relay: creating session…"),
        E("join.status.notconnected", "Nicht verbunden", "Not connected"),
        E("join.status.relaywaiting", "Relay-Code {0}, warte auf Mitspieler", "Relay code {0}, waiting for players"),
        E("join.status.relayjoined", "Relay-Code {0}, {1} beigetreten", "Relay code {0}, {1} joined"),
        E("join.status.hostwaiting", "Leite auf Port {0}, warte auf Mitspieler", "Hosting on port {0}, waiting for players"),
        E("join.status.hostjoined", "Leite auf Port {0}, {1} beigetreten", "Hosting on port {0}, {1} joined"),
        E("join.status.joinedrelay", "Über Relay {0} beigetreten", "Joined via relay {0}"),
        E("join.status.joined", "{0}:{1} beigetreten", "Joined {0}:{1}"),
        E("join.status.connecting", "Verbinde mit {0}:{1} …", "Connecting to {0}:{1}…"),
        E("join.hint", "Auf einem Port leiten, IP:Port beitreten oder einen Relay-Code nutzen", "Host on a port, join ip:port — or use a relay code"),
        E("join.codelabel", "Relay-Beitrittscode", "Relay join code"),
        E("join.server.title", "SLOPLIKE-SERVER", "SLOPLIKE SERVER"),
        E("join.server.hint", "Ein Klick, kein Code, keine Adresse.", "One click, no code, no address."),
        E("join.direct.title", "DIREKT", "DIRECT"),
        E("join.direct.hint", "Auf einem Port leiten oder IP:Port beitreten", "Host on a port or join ip:port"),
        E("join.relay.title", "RELAY", "RELAY"),
        E("join.code.placeholder", "z. B. 4FQ9ZK", "e.g. 4FQ9ZK"),
    };
}
