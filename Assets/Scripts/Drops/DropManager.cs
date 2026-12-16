using UnityEngine;

public class DropManager : MonoBehaviour
{
    private Vector3 dropOffset = new Vector3(0f, 2f, 0f);
    private void OnEnable()
    {
        GameEvents.current.OnSpawnDrop += TriggerDrop;
    }

    private void TriggerDrop(LootTable table, Vector3 position)
    {
        GameObject chosenDrop = table.GetRandomDrop();
        
        if (chosenDrop != null)
        {
            Instantiate(chosenDrop, position + dropOffset, transform.rotation);
        }
    }

    private void OnDisable()
    {
        GameEvents.current.OnSpawnDrop -= TriggerDrop;
    }
}