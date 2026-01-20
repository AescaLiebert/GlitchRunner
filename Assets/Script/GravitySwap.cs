using UnityEngine;

public class GravitySwap : MonoBehaviour
{
    Rigidbody2D rb;
    bool gravityDown = true;

    public float gravityStrength = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G)) // กด G เพื่อสลับ
        {
            SwapGravity();
        }
    }

    void SwapGravity()
    {
        gravityDown = !gravityDown;

        if (gravityDown)
        {
            rb.gravityScale = gravityStrength;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            rb.gravityScale = -gravityStrength;
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
        rb.WakeUp();
    }
}