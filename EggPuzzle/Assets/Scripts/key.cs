using UnityEngine;

public class Key : MonoBehaviour
{

    private Rigidbody2D rigid2D;

    private bool keyFlg = false;

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "Tile")
        {
            transform.Translate(0, 30, 0);
            keyFlg = true;
        }
    }

    public bool keyFlg2()
    {
        return keyFlg;
    }

}
