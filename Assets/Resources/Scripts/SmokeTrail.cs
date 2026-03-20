using UnityEngine;

public class SmokeTrail : MonoBehaviour
{
    public GameObject player;
    public float minSpeed = 4.8f;

    private ParticleSystem ps;
    private ParticleSystem.EmissionModule emission;
    private Rigidbody rb;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        emission = ps.emission;
        rb = player.GetComponent<Rigidbody>();
    }

    void Update()
    {
        transform.position = player.transform.position - rb.linearVelocity.normalized * 0.5f;

        Vector3 velocity = rb.linearVelocity;
        float speed = velocity.magnitude;
        PlayerScript ps = player.GetComponent<PlayerScript>();
        int playerstate = ps.savedState;

        if (playerstate == 2)
        {
            emission.enabled = true;
            Vector3 dir = -velocity.normalized;
            if (dir != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(dir);
            }
        }
        else
        {
            emission.enabled = false;
        }
    }
}