using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class button : MonoBehaviour
{

    private Rigidbody2D rigid2D;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite push;

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            spriteRenderer.sprite = push;
            //transform.localPosition = new Vector3(0, (float)-0.07, 0);
        }
            //vect.y -= (float)100;
    }

}
