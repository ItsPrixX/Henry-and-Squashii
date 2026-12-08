using UnityEngine;

public class PlayerMovement : MonoBehaviour

{
    private Vector2 movement;
    private Animator animator;

    [SerializeField]
    private float speed = 1;

    


    void Start()
    {
        animator = GetComponent<Animator>();
    }


    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement.x !=0 || movement.y !=0)
        {
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);
        }

        animator.SetBool("IsMoving", movement.x != 0 ||  movement.y != 0);

        movement = movement.normalized;
        transform.Translate(movement * speed * Time.deltaTime);

        



    }
}
