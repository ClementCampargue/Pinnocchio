using UnityEngine;

public class SC_Player : MonoBehaviour
{
    private Rigidbody rb;
    public float Move_speed;
    public Animator anim;
    public SC_Player_controller controller;

    void Start()
    {
        Camera.main.depthTextureMode = DepthTextureMode.Depth;
        rb = GetComponent<Rigidbody>();
        Application.targetFrameRate = 120;
    }

    // Update is called once per frame
    void Update()
    {
        Movement();

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            attack();
        }

        if (Input.GetKeyDown(KeyCode.Mouse2))
        {
            controller.enabled = true;
            this.enabled = false;
        }
    }
    void attack()
    {
        anim.SetTrigger("attack");
    }

    void Movement()
    {
        if (rb.linearVelocity.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(rb.linearVelocity, Vector3.up);
            transform.rotation = targetRotation;
        }

        if (Input.GetAxis("Vertical") != 0 || Input.GetAxis("Horizontal") != 0)
        {
            anim.SetBool("walk", true);
            rb.linearVelocity = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")).normalized * Move_speed;
        }
        else
        {
            anim.SetBool("walk",false);
        }
    }
}
