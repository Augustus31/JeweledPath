using System.Collections;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public int savedState; //0 for stopped, 1 for walking, 2 for sprinting
    float[] speeds; //walking and sprinting speed
    float[] fovs;
    Vector3[] startpositions;
    float jumpvel;
    Rigidbody rb;
    public LayerMask groundMask;
    private bool jump;
    private bool jump2;
    private bool dash;
    private bool trampoline;

    public bool doubleJumpFlag;
    public bool dashFlag;
    public bool trampolineFlag;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speeds = new float[] { 3f, 5f };
        fovs = new float[] { 60, 50 };
        rb = GetComponent<Rigidbody>();
        jumpvel = 5f;
        jump = true;

        startpositions = new Vector3[] { new Vector3(-9.28f, 2.02f, -23.505f), new Vector3(28.363f, 4.466f, -5.35f) };

        doubleJumpFlag = false;
        dashFlag = false;
        trampolineFlag = false;
        jump2 = false;
        dash = true;
        trampoline = true;
    }

    // Update is called once per frame
    void Update()
    { 
        if(transform.position.y < -3.0f)
        {
            if (!doubleJumpFlag)
            {
                transform.position = startpositions[0];
            }
            else
            {
                transform.position = startpositions[1];
            }
        }
    }

    private void FixedUpdate()
    {
        bool w_inp = Input.GetKey(KeyCode.W);
        bool s_inp = Input.GetKey(KeyCode.S);
        bool a_inp = Input.GetKey(KeyCode.A);
        bool d_inp = Input.GetKey(KeyCode.D);

        float x = System.Convert.ToInt32(a_inp) - System.Convert.ToInt32(d_inp);
        float z = System.Convert.ToInt32(w_inp) - System.Convert.ToInt32(s_inp);

        bool sprint = Input.GetKey(KeyCode.LeftControl);
        int currState = 0;
        if (x != 0 || z != 0)
        {
            if (sprint)
            {
                currState = 2;
            }
            else
            {
                currState = 1;
            }
        }

        bool grounded = false;
        bool jumpgrounded = false;
        RaycastHit hit;
        Vector3 surfaceNormal;
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        float rayDistance = capsule.height * 0.5f * capsule.transform.localScale.y + 0.05f;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, rayDistance, groundMask))
        {
            surfaceNormal = hit.normal;
            grounded = true;
        }
        else
        {
            surfaceNormal = Vector3.up; // fallback if nothing hit
        }

        if (currState == 0)
        {
            //slow down
            Vector3 vel = rb.linearVelocity;
            float reducer = Mathf.Exp(3.0f * Time.fixedDeltaTime * Mathf.Log(0.25f));
            Vector3 ret = vel * reducer;
            //Debug.Log(grounded);
            if (!grounded)
            {
                ret.y = vel.y;
            }

            if (ret.magnitude < 1)
            {
                ret.x = 0;
                ret.z = 0;

                if (grounded)
                {
                    ret.y = 0;
                }
            }

            rb.linearVelocity = ret;
        }
        else if (currState == 1)
        {
            Vector3 currvel = rb.linearVelocity;
            Vector3 cameraForward = Camera.main.transform.forward;

            Vector3 moveDirection = Vector3.ProjectOnPlane(cameraForward, surfaceNormal);
            moveDirection.Normalize();
            Vector3 right = Vector3.Cross(moveDirection, surfaceNormal).normalized;
            Vector3 moveVector = (z * moveDirection + x * right).normalized;

            Vector3 diffvecxyz = speeds[0] * (speeds[0] * moveVector - currvel);
            Vector3 diffvecproj = Vector3.ProjectOnPlane(diffvecxyz, surfaceNormal);
            Vector3 newVelocity = currvel + Time.fixedDeltaTime * diffvecproj;
            rb.linearVelocity = newVelocity;
        }
        else
        {
            Vector3 currvel = rb.linearVelocity;
            Vector3 cameraForward = Camera.main.transform.forward;

            Vector3 moveDirection = Vector3.ProjectOnPlane(cameraForward, surfaceNormal);
            moveDirection.Normalize();
            Vector3 right = Vector3.Cross(moveDirection, surfaceNormal).normalized;
            Vector3 moveVector = (z * moveDirection + x * right).normalized;

            Vector3 diffvecxyz = speeds[1] * (speeds[1] * moveVector - currvel);
            Vector3 diffvecproj = Vector3.ProjectOnPlane(diffvecxyz, surfaceNormal);
            Vector3 newVelocity = currvel + Time.fixedDeltaTime * diffvecproj;
            rb.linearVelocity = newVelocity;
        }

        if (currState != savedState)
        {
            savedState = currState;
            if (currState == 0 || currState == 1)
            {
                Camera.main.fieldOfView = fovs[0];
            }
            else
            {
                Camera.main.fieldOfView = fovs[1];
            }

        }

        if (Physics.Raycast(transform.position, Vector3.down, out hit, rayDistance * 1.5f, groundMask))
        {
            jumpgrounded = true;
        }

        if (Input.GetKey(KeyCode.Space) && jumpgrounded && jump)
        {
            Vector3 vel = rb.linearVelocity;
            vel.y = jumpvel;
            rb.linearVelocity = vel;
            jump = false;
            jump2 = true;
            StartCoroutine(cooldown(0.5f, 0));
        }

        if (Input.GetKey(KeyCode.Space) && doubleJumpFlag && jump2 && jump && !jumpgrounded)
        {
            Vector3 vel = rb.linearVelocity;
            vel.y = jumpvel * 1.3f;
            rb.linearVelocity = vel;
            jump2 = false;
        }

        if (Input.GetMouseButton(1) && dashFlag && dash && (a_inp || d_inp))
        {
            if(a_inp && !d_inp)
            {
                Vector3 vel = Camera.main.transform.right * -50.0f;
                rb.linearVelocity = vel;
            }
            else if(d_inp && !a_inp)
            {
                Vector3 vel = Camera.main.transform.right * 50.0f;
                rb.linearVelocity = vel;
            }

            dash = false;
            StartCoroutine(endDash(0.5f));
            StartCoroutine(cooldown(1.5f, 1));
        }

        if(Input.GetMouseButton(0) && trampolineFlag && trampoline && !grounded)
        {
            Vector3 vel = rb.linearVelocity;
            vel.y = -0.95f * vel.y;
            rb.linearVelocity = vel;
            trampoline = false;
            StartCoroutine(cooldown(3f, 2));
        }
    }

    private IEnumerator cooldown(float seconds, int rcode)
    {
        yield return new WaitForSeconds(seconds);
        switch (rcode)
        {
            case 0:
                jump = true;
                break;
            case 1:
                dash = true;
                break;
            case 2:
                trampoline = true;
                break;
        }
        
    }

    private IEnumerator endDash(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        Vector3 vel = rb.linearVelocity;
        vel.x = 0;
        vel.z = 0;
        rb.linearVelocity = vel;

    }
}
