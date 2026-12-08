using UnityEngine;

public class SquashEye_Damage : MonoBehaviour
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
            HenryHpBar hp = other.GetComponent<HenryHpBar>();
            hp.takeDamage(10);

        }


    }

}
