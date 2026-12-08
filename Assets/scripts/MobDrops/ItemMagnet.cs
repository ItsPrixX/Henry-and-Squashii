using UnityEngine;

public class ItemMagnet : MonoBehaviour
{

    private Transform player;
    [SerializeField] private float magnetSpeed = 4f;
    [SerializeField] private float magnetRange = 5f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        Magnet();
    }

    void Magnet()
    {
        Vector3 direction = player.position - transform.position;
        Vector3 move = direction.normalized * magnetSpeed * Time.deltaTime;
        float distance = Vector3.Distance(transform.position, player.position);

        if(distance <= magnetRange)
        {
            transform.position += move;

        }

    }

}
