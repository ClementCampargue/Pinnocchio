using System.Collections;
using UnityEngine;

public class SC_Player_controller : MonoBehaviour
{
    private Rigidbody rb;
    public float Move_speed;
    public float Max_speed;
    public float Dash_speed;
    public float Damage_speed;
    public float Jump_speed;

    private bool can_jump = true;

    public float decrease_hold_speed;
    private float nerf_speed = 1;

    private Vector3 stored_velocity;

    public GameObject ground_shadow;
    public float tilt_force;
    public float maxInclinaisonAngle = 15f;

    public float turbulenceAmplitude = 2f; 
    public float turbulenceVitesse = 1f;

    private float noiseOffsetX;
    private float noiseOffsetZ;
    public Animator anim;
    public SC_Player controller;

    void Start()
    {
        Camera.main.depthTextureMode = DepthTextureMode.Depth;

        rb = GetComponent<Rigidbody>();
        Application.targetFrameRate = 120;
    }





    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse2) && controller !=null)
        {
            controller.enabled = true;
            this.enabled = false;
        }
        Shader.SetGlobalVector("_Player", transform.position);

        Movement(); 
        
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);

        float tiltX = Mathf.Clamp(-localVelocity.z, -1f, 1f) * maxInclinaisonAngle;
        float tiltZ = Mathf.Clamp(localVelocity.x, -1f, 1f) * maxInclinaisonAngle;

        float turbulenceX = (Mathf.PerlinNoise(Time.time * turbulenceVitesse + noiseOffsetX, 0f) - 0.5f) * 2f * turbulenceAmplitude;
        float turbulenceZ = (Mathf.PerlinNoise(Time.time * turbulenceVitesse + noiseOffsetZ, 1f) - 0.5f) * 2f * turbulenceAmplitude;

        tiltX += turbulenceX;
        tiltZ += turbulenceZ;

        Quaternion targetTilt = Quaternion.Euler(tiltX, transform.eulerAngles.y, tiltZ);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetTilt, Time.deltaTime * turbulenceAmplitude);

        RaycastHit hit;
        if(Physics.Raycast(transform.position, -transform.up, out hit, 1000))
        {
            ground_shadow.transform.position = hit.point;
        }
    }

    void Movement()
    {
    
        if (Input.GetAxis("Vertical") != 0 || Input.GetAxis("Horizontal") != 0) 
        {
            rb.AddForce(new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")) * Move_speed * nerf_speed);
        }
 
        if (Input.GetButton("Fire2") && can_jump ) 
        {
            anim.SetTrigger("jump");
            can_jump = false;
            rb.linearVelocity =new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * Jump_speed);

          
        }
        if (Input.GetButton("Fire1"))
        {
            rb.angularVelocity = rb.angularVelocity * decrease_hold_speed; 
            
            if (nerf_speed >0.5)
            {
                nerf_speed = nerf_speed * decrease_hold_speed;
            }
        }
        if (Input.GetButtonUp("Fire1"))
        {
            nerf_speed = 1;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.AddForce(new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")).normalized * Dash_speed);
        }
        Vector3 magnitude = rb.linearVelocity;
        if (magnitude.x > Max_speed)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x - decrease_hold_speed, rb.linearVelocity.y, rb.linearVelocity.z);
        }
        if (magnitude.z > Max_speed)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, rb.linearVelocity.z - decrease_hold_speed);
        }
        if (magnitude.x < -Max_speed)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x + decrease_hold_speed, rb.linearVelocity.y, rb.linearVelocity.z);
        }
        if (magnitude.z < -Max_speed)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, rb.linearVelocity.z + decrease_hold_speed);
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Ground")
        {
            can_jump = true;
        }
        if(other.tag == "Damage")
        {
            stored_velocity = rb.linearVelocity;
            rb.constraints = RigidbodyConstraints.FreezePosition; 
            Debug.Log(stored_velocity);
            Invoke("damage",0.1f);
        }
        if(other.tag == "Enemy")
        {
            stored_velocity = rb.linearVelocity;
            rb.constraints = RigidbodyConstraints.FreezeAll; 
            Debug.Log(stored_velocity);
            other.GetComponent<enemy_ai>().stored_velocity = -stored_velocity;
            other.GetComponent<enemy_ai>().Impact();
            Invoke("Impact", 0.1f);
        }
    }

    void Impact()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.AddForce(-stored_velocity * Damage_speed);
    }

    void damage()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.AddForce(-stored_velocity * Damage_speed);
    }

}
