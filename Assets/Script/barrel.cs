using UnityEngine;

public class barrel : InteractSystem
{
    public GameObject[] possibleDrops;
    public GameObject InteractFrame;
    public Transform spawnPoint;

    public int minQuantity = 1;
    public int maxQuantity = 2;

    public override void OnInteract()
    {
        if (possibleDrops.Length > 0)
        {
            int randomIndex = Random.Range(0, possibleDrops.Length);
            GameObject itemToSpawn = possibleDrops[randomIndex];

            int quantity = Random.Range(minQuantity, maxQuantity + 1);

            for (int i = 0; i < quantity; i++)
            {
                Instantiate(itemToSpawn, spawnPoint.position, spawnPoint.rotation);
            }
        }

            gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            InteractFrame.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            InteractFrame.SetActive(false);
        }
    }
}