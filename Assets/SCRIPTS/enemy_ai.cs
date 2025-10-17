using UnityEngine;

public class enemy_ai : MonoBehaviour
{
    private SC_Player_controller PC;
    public int speed;
    public Rigidbody rb;
    public Vector3 stored_velocity;
    public float Damage_speed;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Damage")
        {
            Invoke("damage", 0.1f);

        }

    }

    public void Impact()
    {
        rb.constraints = RigidbodyConstraints.FreezeAll;

        Invoke("Restore_speed", 0.1f);

    }

    void Restore_speed()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.AddForce(-stored_velocity * Damage_speed);
    }
    void damage()
    {
        Destroy(gameObject);
    }
}
