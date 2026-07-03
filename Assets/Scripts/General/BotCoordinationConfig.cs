using UnityEngine;

[System.Serializable]
public class BotCoordinationConfig
{
    [field: SerializeField] public int MinBotsToBuildNewBase { get; private set; } = 2;
    [field: SerializeField] public int ResourcesToNewBot { get; private set; } = 3;
    [field: SerializeField] public int ResourcesToNewBase { get; private set; } = 5;
    [field: SerializeField] public float TaskDelay { get; private set; } = 0.5f;
}