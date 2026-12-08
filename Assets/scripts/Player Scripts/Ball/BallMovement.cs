using UnityEngine;

public class BallMovement : MonoBehaviour
{

    [SerializeField] private float speed = 5f;
    private Transform ziel;
    private Vector3 richtung;

    void Start()
    {
        ziel = GameObject.FindGameObjectWithTag("Enemy").transform;
        richtung = ziel.position - transform.position;
        richtung = richtung.normalized;
    }
    
    void Update()
    {
        transform.position += richtung * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Enemy"))
        {
            SquashEyeHealth hp = other.GetComponent<SquashEyeHealth>();

            hp.takeDamage(5);

            Destroy(gameObject);
        }
    }

}
