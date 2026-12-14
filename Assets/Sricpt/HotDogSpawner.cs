using UnityEngine;

public class HotDogSpawner : MonoBehaviour
{
    public GameObject itemPrefab;
    [SerializeField] private Transform spawner;
    [SerializeField] private int AmountToSpawn = 5;
    private GameObject[] spawnedItems;
    [SerializeField] private float checkInterval = 10f;
    private float timer;

    private void Start()
    {
        Refill();
    }
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer < checkInterval) return;

        timer = 0f;
        TopUp();
    }

    public void Refill()
    {
        if (spawnedItems != null)
        {
            foreach (GameObject item in spawnedItems)
            {
                if (item != null) Destroy(item);
            }
        }

        spawnedItems = new GameObject[AmountToSpawn];

        if (itemPrefab == null) return;

        for (int i = 0; i < AmountToSpawn; i++)
        {
            GameObject item = Instantiate(itemPrefab, spawner.position, spawner.rotation, spawner);
            spawnedItems[i] = item;
        }
    }
    private void TopUp()
    {
        if (itemPrefab == null || spawnedItems == null) return;

        for (int i = 0; i < spawnedItems.Length; i++)
        {
            if (spawnedItems[i] == null)
            {
                spawnedItems[i] = Instantiate(itemPrefab, spawner.position, spawner.rotation, spawner);
            }
        }
    }
}
