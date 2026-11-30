using System.Collections.Generic;
using UnityEngine;

public class EntityDrops : MonoBehaviour
{
    [SerializeField] private List<DropEntry> dropTable = new();
    [SerializeField] private List<DropEquipment> equipmentDropTable = new();
    [SerializeField] private GameObject pickupPrefab;

    private ICombatSource combatSource;

    private void Awake()
    {
        combatSource = GetComponent<ICombatSource>();
    }
    private void OnEnable()
    {
        if (combatSource != null)
            combatSource.OnDied += DropItems;
    }
    private void OnDisable()
    {
        combatSource.OnDied -= DropItems;
    }
    public void DropItems(DamageContext context)
    {
        foreach (var entry in dropTable)
        {
            if (entry.Item == null) continue;
            if (Random.value > entry.DropChance) continue;

            int qty = Random.Range(entry.MinQuantity, entry.MaxQuantity + 1);

            SimpleItem newItem = new(entry.Item);
            SpawnPickup(newItem, qty);
        }
        foreach (var entry in equipmentDropTable)
        {
            if (entry.Item == null) continue;
            if (Random.value > entry.DropChance) continue;

            int qty = Random.Range(entry.MinQuantity, entry.MaxQuantity + 1);

            Equipment newItem = new(entry.Item);
            SpawnPickup(newItem, qty);
        }
    }

    private void SpawnPickup(IItem item, int quantity)
    {
        Vector3 spawnPos = transform.position + Vector3.forward;

        var pickup = Instantiate(pickupPrefab, spawnPos, Quaternion.identity);
        pickup.GetComponent<WorldPickup>().Setup(item, quantity);
    }
}
