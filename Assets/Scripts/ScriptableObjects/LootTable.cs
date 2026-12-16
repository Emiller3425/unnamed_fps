using System;
using System.Collections.Generic;
using UnityEngine;

// TODO: Use a hashmap for faster lootable lookups for finding the roll

[CreateAssetMenu(fileName = "LootTable", menuName = "ScriptableObjects/LootTable")]
public class LootTable : ScriptableObject
{
    [Serializable]
    public struct DropEntry
    {
        public GameObject prefab;
        [Range(0, 100)] public int weight;
    }

    [Header("Global Drop Chance")]
    [Range(0f, 100f)] public float dropChance = 75f;

    [Header("Possible Drops")]
    public List<DropEntry> possibleDrops = new List<DropEntry>();

    public GameObject GetRandomDrop()
    {
        if (UnityEngine.Random.Range(0f, 100f) > dropChance || possibleDrops.Count == 0) {
            return null;
        }

        int totalWeight = 0;
        foreach (var entry in possibleDrops)
        {
            totalWeight += entry.weight;
        }

        int roll = UnityEngine.Random.Range(0, totalWeight);
        int currentWeight = 0;

        foreach(var entry in possibleDrops)
        {
            currentWeight += entry.weight;
            if (roll < currentWeight)
            {
                return entry.prefab;
            }
        }

        return null;
    }
}