using System;
using UnityEngine;

public class BoxControll : MonoBehaviour
{
    private int cnt = 0;
    private int count = 0;
    //横移動
    private float speed = 0.05f;
    //縦移動
    private float speedup = 0.05f;
    private PlayerControll playerControll;
    private Rigidbody2D Rigidbody2D;
    private SpriteRenderer image;
    [SerializeField] Sprite TadpoleImage;
    [SerializeField] Sprite FrogImage;
    private Boolean flag = true;
    private Boolean flag2 = true;


    void Start()
    {
        playerControll = GameObject.Find("Player").GetComponent<PlayerControll>();
        Rigidbody2D = GetComponent<Rigidbody2D>();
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
            pos.x -= 0.1f;
            gameObject.transform.position = pos;
            flag = false;
        }
        Rigidbody2D.constraints = RigidbodyConstraints2D.FreezeAll;
        gameObject.tag = "tadpole";
        transform.Translate(speed, 0, 0);
    }

    private void Frog() {
        image.sprite = FrogImage;
        Rigidbody2D.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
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
        if (cnt >= 3)
        {
            //カエルにプレイヤーが当たったら
            if (collision.gameObject.tag == "Player")
            {
                if (flag2)
                {
                    //カエルとプレイヤーを同時に上にあげる
                    transform.Translate(0, speedup, 0);
                    collision.gameObject.transform.Translate(0, speedup, 0);
                    speedup += 0.005f;
                    if (speedup >= 0.14)
                    {
                        flag2 = false;
                    }
                }
                else
                {
                    //カエルとプレイヤーを同時に上にあげる
                    transform.Translate(0, speedup, 0);
                    collision.gameObject.transform.Translate(0, speedup, 0);
                    speedup -= 0.005f;
                    if (speedup <= 0.14)
                    {
                        flag2 = true;
                    }
                }
            }
            if (collision.gameObject.tag == "frog")
            {
                if (flag2)
                {
                    //カエルとプレイヤーを同時に上にあげる
                    transform.Translate(0, speedup, 0);
                    collision.gameObject.transform.Translate(0, speedup, 0);
                    speedup += 0.005f;
                    if (speedup >= 0.05)
                    {
                        flag2 = false;
                    }
                }
                else
                {
                    //カエルとプレイヤーを同時に上にあげる
                    transform.Translate(0, speedup, 0);
                    collision.gameObject.transform.Translate(0, speedup, 0);
                    speedup -= 0.005f;
                    if (speedup <= 0.05)
                    {
                        flag2 = true;
                    }
                }
            }


        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (cnt >= 3)
        {
            if (collision.gameObject.tag == "Player")
            {
                speedup = 0.05f;
            }
        }
    }
}
