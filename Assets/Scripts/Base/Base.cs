using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private ResourceCounter _resourceCounter;
    [SerializeField] private FlagController _flagController;

    [SerializeField] private Transform _dropResourcePoint;
    [SerializeField] private SpawnPoint _botSpawnPoint;

    [SerializeField] private int _minBotsToBuildNewBase = 2;
    [SerializeField] private float _taskDelay = 0.5f;

    [SerializeField] private int _resourcesToNewBot = 3;
    [SerializeField] private int _resourcesToNewBase = 5;

    private ResourceDispatcher _resourceDispatcher;
    private BotSpawner _botSpawner;
    private BaseSpawner _baseSpawner;

    private List<Bot> _bots = new();

    private bool _isBuildingNewBase = false;

    public FlagController FlagController => _flagController;
    public SpawnPoint BotSpawnPoint => _botSpawnPoint;

    private void Start()
    {
        StartCoroutine(AssignTaskBotRoutine());
    }

    public void Initialize(ResourceDispatcher resourceDispatcher, BotSpawner botSpawner, BaseSpawner baseSpawner)
    {
        _resourceDispatcher = resourceDispatcher;
        _botSpawner = botSpawner;
        _baseSpawner = baseSpawner;
    } 

    public void ReceiveBot(Bot bot)
    {
        _bots.Add(bot);

        bot.ResourceDelivered += OnBotDeliveredResource;
        bot.BaseReachedForBuild += OnBotBaseReached;
    }

    private void RemoveBot(Bot bot)
    {
        bot.ResourceDelivered -= OnBotDeliveredResource;
        bot.BaseReachedForBuild -= OnBotBaseReached;

        _bots.Remove(bot);
    }

    private void TransferBotToNewBase(Base newBase, Bot bot)
    {
        RemoveBot(bot);

        newBase.ReceiveBot(bot);
    }

    private void OnBotDeliveredResource(Bot bot, Resource resource)
    {
        if (resource == null) 
            return;

        _resourceDispatcher.RemoveResource(resource);
        _resourceCounter.Add();
        resource.Release();

        if (_resourceCounter.Count >= _resourcesToNewBot
            && (!_flagController.IsFlagBuilded || _bots.Count < _minBotsToBuildNewBase))
        {
            _resourceCounter.Spend(_resourcesToNewBot);
            SpawnBot();
        }
    }

    private void OnBotBaseReached(Bot bot, Vector3 position)
    {
        CreateNewBase(position, bot);
    }

    public void CreateNewBase(Vector3 position, Bot bot)
    {
        Base newBase = _baseSpawner.Spawn(position);
        newBase.Initialize(_resourceDispatcher, _botSpawner, _baseSpawner);

        TransferBotToNewBase(newBase, bot);

        _flagController.ClearFlag();

        _isBuildingNewBase = false;
    }

    private IEnumerator AssignTaskBotRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_taskDelay);

        while (enabled)
        {
            foreach (Bot bot in _bots)
            {
                if (bot.IsAssigned)
                    continue;

                if (_flagController.IsFlagBuilded 
                    && _isBuildingNewBase == false 
                    && _bots.Count >= _minBotsToBuildNewBase 
                    && _resourceCounter.Count >= _resourcesToNewBase)
                {
                    _isBuildingNewBase = true;
                    _resourceCounter.Spend(_resourcesToNewBase);

                    bot.AssignTaskBuildNewBase(_flagController.FlagPosition);

                    break;
                }

                Resource targetResurce = _resourceDispatcher.GetClosestResource(bot.transform.position);

                if (targetResurce != null)
                {
                    bot.AssignTaskCollectResource(targetResurce, _dropResourcePoint);
                }
            }

            yield return wait;
        }
    }

    private void SpawnBot()
    {
        Bot bot = _botSpawner.Spawn(_botSpawnPoint);

        ReceiveBot(bot);
    }
}