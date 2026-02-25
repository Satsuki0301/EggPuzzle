using UnityEngine;

public class HayatoS : MonoBehaviour
{
    [SerializeField] private GameObject box;
    [SerializeField] private float speed;
    private Rigidbody2D rigid2D;
    private int cnt = 0;

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space) && rigid2D.linearVelocityY == 0)
        {
            rigid2D.AddForce(transform.up * 300);
        }
    }

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-speed, 0, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(speed, 0, 0);
        }
    }
}
