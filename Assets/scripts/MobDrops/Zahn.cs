using UnityEngine;

public class Zahn : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Inventory inventory = other.GetComponent<Inventory>();

            inventory.zaehne++;
            inventory.UpdateZahnUi();

            Destroy(gameObject);



        }
    }
}
