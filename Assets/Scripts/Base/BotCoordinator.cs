using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotCoordinator
{
    private readonly MonoBehaviour _coroutineHost;
    private readonly ResourceDispatcher _resourceDispatcher;
    private readonly BotSpawner _botSpawner;
    private readonly ResourceCounter _resourceCounter;
    private readonly FlagSetter _flagSetter;
    private readonly Transform _dropResourcePoint;
    private readonly SpawnPoint _botSpawnPoint;
    private readonly BotCoordinationConfig _config;

    private List<Bot> _bots = new();
    private bool _isBuildingNewBase = false;
    private Coroutine _assignTasksRoutine;

    public event Action<Vector3, Bot> NewBaseRequested;

    public BotCoordinator(
        MonoBehaviour coroutineHost,
        ResourceDispatcher resourceDispatcher,
        BotSpawner botSpawner,
        ResourceCounter resourceCounter,
        FlagSetter flagController,
        Transform dropResourcePoint,
        SpawnPoint botSpawnPoint,
        BotCoordinationConfig config)
    {
        _coroutineHost = coroutineHost;
        _resourceDispatcher = resourceDispatcher;
        _botSpawner = botSpawner;
        _resourceCounter = resourceCounter;
        _flagSetter = flagController;
        _dropResourcePoint = dropResourcePoint;
        _botSpawnPoint = botSpawnPoint;
        _config = config;

        _assignTasksRoutine = _coroutineHost.StartCoroutine(AssignTaskBotRoutine());
    }

    public void ReceiveBot(Bot bot)
    {
        _bots.Add(bot);
        bot.ResourceDelivered += OnBotResourceDelivered;
        bot.BaseReachedForBuild += OnBotBaseReached;
    }

    public void RemoveBot(Bot bot)
    {
        if (bot == null)
            return;

        bot.ResourceDelivered -= OnBotResourceDelivered;
        bot.BaseReachedForBuild -= OnBotBaseReached;
        _bots.Remove(bot);
    }

    private void OnBotResourceDelivered(Bot bot, Resource resource)
    {
        if (resource == null) return;

        _resourceDispatcher.RemoveResource(resource);
        _resourceCounter.Add();
        resource.Release();

        if (_resourceCounter.Count >= _config.ResourcesToNewBot
            && (_flagSetter.IsFlagBuilded == false || _bots.Count < _config.MinBotsToBuildNewBase))
        {
            _resourceCounter.Spend(_config.ResourcesToNewBot);
            SpawnBot();
        }
    }

    private void OnBotBaseReached(Bot bot, Vector3 position)
    {
        _isBuildingNewBase = false;
        NewBaseRequested?.Invoke(position, bot);
    }

    private void SpawnBot()
    {
        Bot bot = _botSpawner.Spawn(_botSpawnPoint);
        ReceiveBot(bot);
    }

    private IEnumerator AssignTaskBotRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_config.TaskDelay);

        while (_coroutineHost.enabled)
        {
            foreach (Bot bot in _bots)
            {
                if (bot.IsAssigned)
                    continue;

                if (_flagSetter.IsFlagBuilded
                    && _isBuildingNewBase == false
                    && _bots.Count >= _config.MinBotsToBuildNewBase
                    && _resourceCounter.Count >= _config.ResourcesToNewBase)
                {
                    _isBuildingNewBase = true;
                    _resourceCounter.Spend(_config.ResourcesToNewBase);
                    bot.AssignTaskBuildNewBase(_flagSetter.FlagPosition);
                    continue;
                }

                Resource targetResource = _resourceDispatcher.GetClosestResource(bot.transform.position);
                if (targetResource != null)
                {
                    bot.AssignTaskCollectResource(targetResource, _dropResourcePoint);
                }
            }

            yield return wait;
        }
    }
}