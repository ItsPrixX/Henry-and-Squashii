using UnityEditor;
using UnityEngine;

public class HenryHpBar : MonoBehaviour
{
    int maxHP = 100;
    int aktuelleHP;

    [SerializeField] private SpriteRenderer healthBarRenderer;
    [SerializeField] private Sprite[] healthBarSprites;
    [SerializeField] private Transform spawnPoint;

    void Start()
    {
        aktuelleHP = maxHP;
    }

    
    void Update()
    {
        
    }

    public void takeDamage(int damage)
    {
        if(aktuelleHP > 0)
        {
            aktuelleHP -= damage;

        } if(aktuelleHP < 0)
        {
            aktuelleHP = 0;

        } if (aktuelleHP <= 0)
        {
            respawn();
        }

        updateHealthBar();
    }

    void updateHealthBar()
    {
        int index = aktuelleHP / 10;
        healthBarRenderer.sprite = healthBarSprites[index];
    }

    void respawn()
    {
        aktuelleHP = maxHP;
        transform.position = spawnPoint.position;
    }
}
