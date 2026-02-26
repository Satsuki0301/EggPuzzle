using UnityEngine;

public class ClearBlock : MonoBehaviour
{
    private Rigidbody2D rigid2D;
    private GameObject gimmickBlock;
    private new SpriteRenderer renderer;
    private new BoxCollider2D collider;
    private bool gimmickFlg;


    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        gimmickBlock = GameObject.Find("gimmickBlock");
        collider = gimmickBlock.GetComponent<BoxCollider2D>();
        collider.isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {

        // 押している間だけ通る・押していない間だけ通るは collider.istrigger を逆にするといい


        gimmickFlg = GameObject.Find("button").GetComponent<Button>().buttonFlg2();

        if (gimmickFlg == true)
        {
            collider.isTrigger = true;
            renderer.color = new Color32(0, 0, 0, 255);
        }
        else
        {
            collider.isTrigger = false;
            renderer.color = new Color32(0, 0, 0, 0);
        }

    }
}
