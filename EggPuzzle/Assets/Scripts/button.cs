using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Button : MonoBehaviour
{

    private Rigidbody2D rigid2D;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite push;

    private bool buttonFlg = false;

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
        if (collision.gameObject.tag != "Tile")
        {
            spriteRenderer.sprite = push;
            if (buttonFlg == false)
            {
                transform.Translate(0, (float)-0.07, 0);
                buttonFlg = true;
            }
        }
    }

}
