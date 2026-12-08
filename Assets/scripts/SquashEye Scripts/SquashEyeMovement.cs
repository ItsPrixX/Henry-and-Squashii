using UnityEngine;

public class SquashEyeMovement : MonoBehaviour
{

    GameObject henry;

    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float followRange = 5f;

    enum State
    {
        Idle,
        Follow
    }

    State currentState = State.Idle;


    void Start()
    {
        henry = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        switch(currentState)
        {
            case State.Idle:
                break;

            case State.Follow:
                Follow();
                break;
            default:
                break;

        }

        if (Vector3.Distance(transform.position, henry.transform.position) < followRange)
        {
            currentState = State.Follow;
        }
        
    }

    void Follow()
    {
        Vector3 direction = (henry.transform.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
    }
}
