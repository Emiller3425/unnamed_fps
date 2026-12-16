using System;
using UnityEngine;

public class Drop: MonoBehaviour
{
    [SerializeField] private LootTable lootTable;
    private int parentInstanceId;
    private EntityStatsManager statsManager;

    private void OnEnable()
    {
        GameEvents.current.OnEntityDeath += HandleDrop;
    }

    private void Start()
    {
        statsManager = GetComponentInParent<EntityStatsManager>();
        parentInstanceId = statsManager.gameObject.GetInstanceID();
    }

    private void HandleDrop(int instanceId)
    {
        if (instanceId != parentInstanceId || lootTable == null) return;
        
        GameObject chosenDrop = lootTable.GetRandomDrop();

        if (chosenDrop != null)
        {
            Instantiate(chosenDrop, transform.position + new Vector3(0f, 5f, 0f), transform.rotation);
        }

    }

    private void OnDisable()
    {
        GameEvents.current.OnEntityDeath -= HandleDrop;
    }

}