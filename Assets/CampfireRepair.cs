using UnityEngine;

public class CampfireRepair : MonoBehaviour
{
    [Header("Korjauksen asetukset")]
    public int coinCost = 10;
    public int healAmount = 25;
    public float repairRange = 3f;
    public KeyCode repairKey = KeyCode.R;

    private CampfireHealth campfireHealth;
    private Transform playerTransform;

    void Start()
    {
        campfireHealth = GetComponent<CampfireHealth>();
        if (campfireHealth == null)
        {
            campfireHealth = GetComponentInParent<CampfireHealth>();
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        if (!Input.GetKeyDown(repairKey)) return;
        if (campfireHealth == null || playerTransform == null) return;

        float dist = Vector2.Distance(playerTransform.position, transform.position);
        if (dist > repairRange) return;

        // Vaihda tämä omaan coin-laskuriisi / inventoryysi
        Inventory inventory = playerTransform.GetComponent<Inventory>();
        if (inventory == null)
        {
            inventory = FindFirstObjectByType<Inventory>();
        }

        if (inventory != null && inventory.coins >= coinCost)
        {
            inventory.coins -= coinCost;
            campfireHealth.Repair(healAmount);
            Debug.Log($"Nuotio korjattiin (+{healAmount} HP). Coineja jäljellä: {inventory.coins}");
        }
        else
        {
            Debug.Log("Ei tarpeeksi coineja nuotion korjaamiseen!");
        }
    }
}