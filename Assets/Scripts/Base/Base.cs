using UnityEngine;

public class Base : MonoBehaviour
{
    [Header("Base Components")]
    [SerializeField] private ResourceCounter _resourceCounter;
    [SerializeField] private FlagSetter _flagSetter;
    [SerializeField] private Transform _dropResourcePoint;
    [SerializeField] private SpawnPoint _botSpawnPoint;

    [Header("Bot Coordination")]
    [SerializeField] private BotCoordinationConfig _botConfig;

    private ResourceDispatcher _resourceDispatcher;
    private BotSpawner _botSpawner;
    private BaseSpawner _baseSpawner;
    private BotCoordinator _botCoordinator;

    public FlagSetter FlagController => _flagSetter;
    public SpawnPoint BotSpawnPoint => _botSpawnPoint;
    public Transform DropResourcePoint => _dropResourcePoint;

    public void Initialize(ResourceDispatcher resourceDispatcher, BotSpawner botSpawner, BaseSpawner baseSpawner)
    {
        _resourceDispatcher = resourceDispatcher;
        _botSpawner = botSpawner;
        _baseSpawner = baseSpawner;

        _botCoordinator = new BotCoordinator(
            this,
            _resourceDispatcher,
            _botSpawner,
            _resourceCounter,
            _flagSetter,
            _dropResourcePoint,
            _botSpawnPoint,
            _botConfig);

        _botCoordinator.NewBaseRequested += OnNewBaseRequested;
    }

    public void ReceiveBot(Bot bot) => _botCoordinator.ReceiveBot(bot);

    private void OnNewBaseRequested(Vector3 position, Bot builderBot)
    {
        Base newBase = _baseSpawner.Spawn(position);
        newBase.Initialize(_resourceDispatcher, _botSpawner, _baseSpawner);

        _botCoordinator.RemoveBot(builderBot);
        newBase.ReceiveBot(builderBot);

        _flagSetter.ClearFlag();
    }

    private void OnDestroy()
    {
        if (_botCoordinator != null)
            _botCoordinator.NewBaseRequested -= OnNewBaseRequested;
    }
}