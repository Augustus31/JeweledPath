using UnityEngine;

public class PickupScript : MonoBehaviour
{
    public GameObject player;
    public int type = 0; // 0 = trampoline, 1 = dash, 2 = double jump

    public float floatAmplitude = 0.25f;
    public float floatFrequency = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = startPos + new Vector3(0f, yOffset, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            var playerScript = player.GetComponent<PlayerScript>();

            if (playerScript != null)
            {
                switch (type)
                {
                    case 0:
                        playerScript.trampolineFlag = true;
                        break;
                    case 1:
                        playerScript.dashFlag = true;
                        break;
                    case 2:
                        playerScript.doubleJumpFlag = true;
                        break;
                }
            }

            Destroy(gameObject);
        }
    }
}