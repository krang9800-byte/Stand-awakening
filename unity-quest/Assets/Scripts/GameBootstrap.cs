using System.Collections;
using UnityEngine;

/// <summary>
/// Drop-in bootstrap: runs automatically when the scene loads, builds the arena from primitives,
/// wires up the Stand and HUD to the XR rig, and runs the waves. No prefabs or models required.
/// Requirement: the scene contains an XR Origin with a camera tagged MainCamera.
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    public string Banner { get; private set; } = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStart()
    {
        if (FindFirstObjectByType<GameBootstrap>() != null) return;
        new GameObject("GameBootstrap").AddComponent<GameBootstrap>();
    }

    IEnumerator Start()
    {
        // wait a couple of frames so the XR rig has initialised
        yield return null;
        yield return null;

        if (Camera.main == null)
        {
            Debug.LogError("No MainCamera found. Add an XR Origin (Action-based) to the scene.");
            yield break;
        }

        TimeWarp.EnemyScale = 1f;
        Enemy.AliveCount = 0;
        BuildArena();
        SetupPlayer();

        Banner = "Defeat the Hollow Thugs";
        yield return new WaitForSeconds(4f);
        Banner = "";

        yield return RunWave(3, false, "WAVE 1");
        yield return RunWave(6, false, "WAVE 2");
        yield return RunBossWave();

        Banner = "THE MIRROR WARDEN FALLS\nYou win!";
    }

    // ------------- waves -------------

    IEnumerator RunWave(int count, bool _, string title)
    {
        Banner = title;
        yield return new WaitForSeconds(2f);
        Banner = "";
        for (int i = 0; i < count; i++)
        {
            Enemy.Spawn(RandomRingPoint(9f), false);
            yield return new WaitForSeconds(1.2f);
        }
        while (Enemy.AliveCount > 0) yield return null;
        yield return new WaitForSeconds(2f);
    }

    IEnumerator RunBossWave()
    {
        Banner = "BOSS: THE MIRROR WARDEN\nIts mirror shield blocks the front.\nStrike it from behind!";
        yield return new WaitForSeconds(4f);
        Banner = "";
        Enemy.Spawn(RandomRingPoint(9f), true);
        for (int i = 0; i < 2; i++)
        {
            yield return new WaitForSeconds(2f);
            Enemy.Spawn(RandomRingPoint(9f), false);
        }
        while (Enemy.AliveCount > 0) yield return null;
        yield return new WaitForSeconds(1f);
    }

    static Vector3 RandomRingPoint(float radius)
    {
        float a = Random.value * Mathf.PI * 2f;
        return new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
    }

    // ------------- player wiring -------------

    void SetupPlayer()
    {
        var cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.02f, 0.12f);

        if (cam.GetComponent<PlayerHealth>() == null) cam.gameObject.AddComponent<PlayerHealth>();

        var stand = gameObject.AddComponent<StandController>();
        stand.leftHand = FindHand(true);
        stand.rightHand = FindHand(false);
        if (stand.leftHand == null || stand.rightHand == null)
            Debug.LogWarning("Could not find controller transforms. Assign them on StandController manually.");

        var hud = gameObject.AddComponent<GameHud>();
        hud.stand = stand;
        hud.game = this;
    }

    /// <summary>Finds the left/right controller transform in the XR rig by name, shallowest match wins.</summary>
    static Transform FindHand(bool left)
    {
        string side = left ? "left" : "right";
        string[] banned = { "ray", "teleport", "direct", "poke", "grab", "anchor", "interactor", "model", "visual", "attach" };
        Transform best = null;
        int bestDepth = int.MaxValue;

        foreach (var t in FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            string n = t.name.ToLowerInvariant();
            if (!n.Contains(side)) continue;
            if (!n.Contains("controller") && !n.Contains("hand")) continue;
            bool bad = false;
            foreach (var b in banned) if (n.Contains(b)) { bad = true; break; }
            if (bad) continue;

            int depth = 0;
            for (var p = t.parent; p != null; p = p.parent) depth++;
            if (depth < bestDepth) { bestDepth = depth; best = t; }
        }
        return best;
    }

    // ------------- arena -------------

    void BuildArena()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.25f, 0.2f, 0.35f);

        var floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        floor.name = "ArenaFloor";
        floor.transform.localScale = new Vector3(26f, 0.1f, 26f);
        floor.transform.position = new Vector3(0, -0.05f, 0);
        floor.GetComponent<Renderer>().material.color = new Color(0.12f, 0.1f, 0.16f);

        // ring of pillars with coloured lights
        int pillars = 16;
        for (int i = 0; i < pillars; i++)
        {
            float a = i / (float)pillars * Mathf.PI * 2f;
            var pos = new Vector3(Mathf.Cos(a) * 12f, 0f, Mathf.Sin(a) * 12f);

            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.transform.position = pos + Vector3.up * 3f;
            pillar.transform.localScale = new Vector3(0.9f, 3f, 0.9f);
            pillar.GetComponent<Renderer>().material.color = new Color(0.3f, 0.25f, 0.4f);

            var lightGo = new GameObject("PillarLight");
            lightGo.transform.position = pos + Vector3.up * 5.5f;
            var l = lightGo.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 9f;
            l.intensity = 1.2f;
            l.color = i % 2 == 0 ? new Color(1f, 0.4f, 0.7f) : new Color(0.4f, 0.6f, 1f);
        }

        // slim directional fill so enemies are readable on Quest (keeps lighting cheap)
        var dir = new GameObject("Fill").AddComponent<Light>();
        dir.type = LightType.Directional;
        dir.intensity = 0.6f;
        dir.shadows = LightShadows.None;
        dir.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }
}
