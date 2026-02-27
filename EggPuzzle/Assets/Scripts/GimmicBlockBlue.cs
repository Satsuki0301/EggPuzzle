using UnityEngine;

public class ClearBlockBlue : MonoBehaviour
{
    private Rigidbody2D rigid2D;
    private GameObject gimmickBlock;
    private SpriteRenderer SpriteRenderer { get; set; }
    private BoxCollider2D BoxCollider2D;
    private bool gimmickFlg;


    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        gimmickBlock = GameObject.Find("gimmickBlockBlue");
        //collider = gimmickBlock.GetComponent<BoxCollider2D>();
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {

        // 押している間だけ通る・押していない間だけ通るは collider.istrigger を逆にするといい


        gimmickFlg = GameObject.Find("buttonBlue").GetComponent<ButtonBlue>().buttonFlg2();

        if (gimmickFlg == true)
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            GetComponent<SpriteRenderer>().color = new Color32(0, 0, 255, 0);
        }
        else
        {
            GetComponent<BoxCollider2D>().isTrigger = false;
            GetComponent<SpriteRenderer>().color = new Color32(0, 0, 255, 255);
        }

    }
}
