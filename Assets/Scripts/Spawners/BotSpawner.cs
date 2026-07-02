using UnityEngine;

public class BotSpawner : MonoBehaviour
{
    [SerializeField] private Bot _botPrefab;

    private const float SpawnOffset = 2;

    public Bot Spawn(SpawnPoint spawnPoint)
    {
        Bot bot = Instantiate(_botPrefab);

        Vector3 randomOffset = new Vector3(Random.Range(-SpawnOffset, SpawnOffset), 0, Random.Range(-SpawnOffset, SpawnOffset));

        bot.transform.position = spawnPoint.transform.position + randomOffset;

        return bot;
    }
}