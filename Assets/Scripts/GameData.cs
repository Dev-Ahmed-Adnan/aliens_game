using System.Collections.Generic;
using UnityEngine;

// static class = one shared copy for the whole game. It lives as long as the game runs,
// so the data inside it survives when we move from level to level.
public static class GameData
{
    // One PlayerData per player, by player index (0 = first player, 1 = second, ...).
    static readonly List<PlayerData> _players = new List<PlayerData>();

    // Returns the data for this player index, creating it the first time it is asked for.
    public static PlayerData GetPlayerData(int playerIndex)
    {
        while (_players.Count <= playerIndex)
            _players.Add(new PlayerData());

        return _players[playerIndex];
    }

    // Forget all players' data (used when a new game starts from the menu).
    public static void Reset()
    {
        _players.Clear();
    }

    // Unity calls this every time Play is pressed, so old data from the
    // previous Play session in the Editor never leaks into the new one.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        Reset();
    }
}
