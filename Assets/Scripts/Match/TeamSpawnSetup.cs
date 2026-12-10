using UnityEngine;

/// <summary>
/// Scene setup helper for a 5v5 prototype. Assign five spawn transforms per side
/// and a bot prefab containing BotBrain, NavMeshAgent and Health.
/// This does not create a finished match system or team-aware target selection.
/// </summary>
public class TeamSpawnSetup : MonoBehaviour
{
    [Header("Bot prefab")]
    [SerializeField] private GameObject botPrefab;

    [Header("Five Terrorist spawn points")]
    [SerializeField] private Transform[] terroristSpawns = new Transform[5];

    [Header("Five Counter-Terrorist spawn points")]
    [SerializeField] private Transform[] counterTerroristSpawns = new Transform[5];

    [Header("Optional player spawn")]
    [SerializeField] private Transform playerSpawn;

    [SerializeField] private bool spawnOnStart;

    private void Start()
    {
        if (spawnOnStart) SpawnTeams();
    }

    [ContextMenu("Spawn 5v5 Bots")]
    public void SpawnTeams()
    {
        if (botPrefab == null)
        {
            Debug.LogError("TeamSpawnSetup: assign a bot prefab first.", this);
            return;
        }

        SpawnSide(terroristSpawns, "T_Bot_");
        SpawnSide(counterTerroristSpawns, "CT_Bot_");

        if (playerSpawn != null)
            Debug.Log("Player spawn configured at " + playerSpawn.position);
    }

    private void SpawnSide(Transform[] points, string prefix)
    {
        if (points == null || points.Length < 5)
        {
            Debug.LogError(prefix + " requires five assigned spawn transforms.", this);
            return;
        }

        for (int i = 0; i < 5; i++)
        {
            if (points[i] == null)
            {
                Debug.LogError(prefix + "spawn " + i + " is not assigned.", this);
                continue;
            }

            GameObject bot = Instantiate(botPrefab, points[i].position, points[i].rotation);
            bot.name = prefix + (i + 1);
        }
    }
}
