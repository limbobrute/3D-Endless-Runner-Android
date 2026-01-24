using UnityEngine;

[CreateAssetMenu(fileName = "DataHolder", menuName = "ScriptableObjects/DataHolder", order = 1)]
public class DataHolder : ScriptableObject
{
    [Tooltip("Total coins held by the Player. This is saved between runs")]public int SavedCoins = 0;
    [Tooltip("Percent chance increase for coins to spawn.")]public int CoinSpawnIncrease = 0;
    [Tooltip("Used to determine how much it cost the Player to increase the spawn rate of coins.")]public int CoinSpawnCost = 10;
}
