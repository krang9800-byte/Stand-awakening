using UnityEngine;

/// <summary>Tiny world-space HUD parked in front of the player's view (no UI packages needed).</summary>
public class GameHud : MonoBehaviour
{
    public StandController stand;
    public GameBootstrap game;

    TextMesh text;
    Transform cam;

    void Start()
    {
        cam = Camera.main.transform;

        var go = new GameObject("HUD");
        go.transform.SetParent(cam, false);
        go.transform.localPosition = new Vector3(0f, -0.28f, 1.1f);

        text = go.AddComponent<TextMesh>();
        Font f = null;
        try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (f == null) { try { f = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { } }
        if (f != null)
        {
            text.font = f;
            go.GetComponent<MeshRenderer>().material = f.material;
        }
        text.anchor = TextAnchor.UpperCenter;
        text.alignment = TextAlignment.Center;
        text.fontSize = 64;
        text.characterSize = 0.012f;
        text.color = Color.white;
    }

    void Update()
    {
        if (text == null || stand == null || PlayerHealth.Instance == null) return;

        var p = PlayerHealth.Instance;
        string s = $"HP {Mathf.CeilToInt(p.Health)}   ENERGY {Mathf.CeilToInt(stand.Energy)}\n";
        s += stand.Summoned ? "VESPER ACTIVE" : "Hands up + both grips: summon";
        if (stand.Combo > 2) s += $"\nCOMBO x{stand.Combo}";
        if (stand.TimeWarpRemaining > 0f) s += "\nTIME WARP";
        else if (stand.TimeWarpCooldown > 0f) s += $"\nTime Warp {Mathf.CeilToInt(stand.TimeWarpCooldown)}s";
        else s += "\nX: Time Warp";
        if (stand.TimeStopRemaining > 0f) s += "\nTIME STOPPED";
        else if (stand.TimeStopCooldown > 0f) s += $"\nTime Stop {Mathf.CeilToInt(stand.TimeStopCooldown)}s";
        else s += "\nB: Time Stop";
        if (game != null && !string.IsNullOrEmpty(game.Banner)) s += $"\n\n{game.Banner}";
        if (p.Dead) s = "YOU FELL\nrestarting...";
        text.text = s;
    }
}
