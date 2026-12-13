using System;
using UnityEngine;

public class Drop: MonoBehaviour
{
    [SerializeField] private GameObject pickup;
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
        if (instanceId == parentInstanceId)
        {
            // Handle Drop Percentage
            System.Random rng = new System.Random((int)DateTime.Now.Ticks);
            int randomInt = rng.Next(0, 100);

            Debug.Log(randomInt);
            if (randomInt <= 100)
            {
                Instantiate(pickup, transform.position + new Vector3(0, 5f, 0), transform.rotation);
            }
        }
    }

    private void OnDisable()
    {
        GameEvents.current.OnEntityDeath -= HandleDrop;
    }

}