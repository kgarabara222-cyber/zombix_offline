using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        if (SceneManager.GetActiveScene().name != "Game") return;
        var mv = Object.FindFirstObjectByType<Player.Movement>();
        if (mv == null) return;

        if (Object.FindFirstObjectByType<MapGenerator>() == null)
            new GameObject("MapGenerator").AddComponent<MapGenerator>();
        if (Object.FindFirstObjectByType<ZombieSpawner>() == null)
            new GameObject("ZombieSpawner").AddComponent<ZombieSpawner>();
        if (Object.FindFirstObjectByType<HUD>() == null)
            new GameObject("HUD").AddComponent<HUD>();
    }
}
