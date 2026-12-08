using UnityEngine;

public class SquashEyeHealth : MonoBehaviour
{
    [SerializeField] private SpriteRenderer healthBarRenderer;
    [SerializeField] private Sprite[] healthBarSprites;
    private SquashEyeSpawner squashiiSpawner;
    private bool isDead = false;

    int maxHp = 100;
    int aktuelleHp;

    void Start()
    {
        aktuelleHp = maxHp;
    }

    void Update()
    {
        
    }

    public void takeDamage(int damage)
    {
        if(isDead)
        {
            return;
        } 

        if (aktuelleHp > 0)
        {
            aktuelleHp -= damage;

        } 

        if (aktuelleHp <= 0)
        {
            isDead = true;

            aktuelleHp = 0;

            ZahnDrop tooth = GetComponent<ZahnDrop>();

            tooth.DropTooth();

            squashiiSpawner.respawn();

            Destroy(gameObject);

            


        }

        updateHealthBar();

    }

    void updateHealthBar()
    {
        int index = aktuelleHp / 10;
        healthBarRenderer.sprite = healthBarSprites[index];
    }

    public void SetSpawner(SquashEyeSpawner spawner)
    {
        squashiiSpawner = spawner;
    }

}
