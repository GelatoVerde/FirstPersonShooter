using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
public float speed;
CharacterController cc;
public float gravity = -9.8f;
Vector3 velocity;
public float jumpHeight =1.5f;
bool playerGrounded;
    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        playerGrounded = cc.isGrounded;
        if ( playerGrounded && velocity.y < 0)
            velocity.y = -2f;
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        cc.Move(move * speed * Time.deltaTime);
        if (Input.GetButtonDown("Jump") && playerGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }
        velocity.y += gravity * Time.deltaTime;
        cc.Move(velocity*Time.deltaTime);
    }
}
