using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class ButtonBlue : MonoBehaviour
{

    private Rigidbody2D rigid2D;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite on;
    [SerializeField] private Sprite off;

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

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "Tile")
        {
            spriteRenderer.sprite = on;
            if (buttonFlg == false)
            {
                transform.Translate(0, (float)-0.07, 0);
                buttonFlg = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "Tile")
        {
            spriteRenderer.sprite = off;
            if (buttonFlg == true)
            {
                transform.Translate(0, (float)0.07, 0);
                buttonFlg = false;
            }
        }
    }

    public bool buttonFlg2()
    {
        return buttonFlg;
    }

 }
