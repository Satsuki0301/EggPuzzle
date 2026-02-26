using System;
using UnityEngine;

public class BoxControll : MonoBehaviour
{
    private int cnt = 0;
    private int count = 0;
    private float speed = 0.05f;
    private PlayerControll playerControll;
    private Rigidbody2D rigidbody2D;
    private SpriteRenderer image;
    [SerializeField] Sprite TadpoleImage;
    [SerializeField] Sprite FrogImage;
    private float maxwalkSpeed = 1000f;
    private Boolean flag = true;


    void Start()
    {
        playerControll = GameObject.Find("Player").GetComponent<PlayerControll>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        image = gameObject.GetComponent<SpriteRenderer>();
        
    }

    void Update()
    {
        int value = playerControll.Setter();
        if (count != value)
        {
                count = value;
                cnt++;
        }
        switch (cnt)
        {
            //卵
            case 1:
                break;
            //オタマジャクシ
            case 2:
                Tadpole();
                break;
            //変える
            case 3:
                Frog();
                break;
            default:
                break;
        }
    }

    private void Tadpole() {
        image.sprite = TadpoleImage;
        //ちょっと高さ上げる
        if (flag)
        {
            Vector3 pos = gameObject.transform.position;
            pos.y += 0.1f;
            gameObject.transform.position = pos;
            flag = false;
        }
        
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeAll;
        gameObject.tag = "tadpole";
        transform.Translate(speed, 0, 0);
    }

    private void Frog() {
        image.sprite = FrogImage;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        gameObject.tag = "frog";

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (cnt == 2)
        {
            if(collision.gameObject.tag != "Player")
            {
                speed *= -1;
            }
            
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (cnt == 2)
        {
            if (collision.gameObject.tag == "Player")
            {
                collision.gameObject.transform.Translate(speed *1.2f, 0, 0);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (cnt >= 3)
        {
            //カエルにプレイヤーが当たったら
            if (collision.gameObject.tag == "Player" )
            {
                //ジャンプ
                if (rigidbody2D.linearVelocityY < maxwalkSpeed)
                {
                    rigidbody2D.AddForce(transform.up * 900);
                }
            //カエルがカエルの頭に当たったら
            }else if (collision.gameObject.tag == "frog")
            {
                collision.GetComponent<Rigidbody2D>().AddForce(transform.up * 500);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(cnt >= 3)
        {
            if(collision.gameObject.tag == "Player")
            {
                rigidbody2D.AddForce(transform.up * -200);
            }
        }
    }
}
