using UnityEngine;

public class BoxControll : MonoBehaviour
{
    private int cnt = 0;
    private int count = 0;
    private float speed = 0.01f;
    private PlayerControll playerControll;
    private Rigidbody2D rigidbody2D;
    private SpriteRenderer image;
    [SerializeField] Sprite TadpoleImage;
    [SerializeField] Sprite FrogImage;
    private float maxwalkSpeed = 1000f;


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
                Debug.Log(1);
                egg();
                break;
            //オタマジャクシ
            case 2:
                Debug.Log(2);
                Tadpole();
                break;
            //変える
            case 3:
                Debug.Log(3);
                Frog();
                break;

            case 4:
                //Destroy(gameObject);
                break;
        }
        
        

        
    }

    private void egg() {
        
        //rigidbody2D.constraints = RigidbodyConstraints2D.FreezePositionX;
    }

    private void Tadpole() {
        image.sprite = TadpoleImage;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeAll;
        transform.Translate(speed, 0, 0);
    }

    private void Frog() {
        image.sprite = FrogImage;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        //rigidbody2D.constraints = RigidbodyConstraints2D.FreezePositionX;
        //rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {


        if (cnt == 2)
        {
            if (collision.gameObject.tag == "a") 
            {
                speed *= -1;
            }

        }

        //if (cnt >= 3)
        //{
        //    if(collision.gameObject.tag == "Player")
        //    {
        //        //for(int i = 0; i < 5; i++)
        //        //{
        //        //    //transform.Translate(0, 1, 0);
        //        //rigidbody2D.AddForce(transform.up * 100);

        //        //}
        //        if(rigidbody2D.linearVelocityY < maxwalkSpeed)
        //        {
        //            rigidbody2D.AddForce(transform.up * 1000);
        //        }
        //    }
        //}
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (cnt >= 3)
        {
            if (collision.gameObject.tag == "Player")
            {
                //for(int i = 0; i < 5; i++)
                //{
                //    //transform.Translate(0, 1, 0);
                //rigidbody2D.AddForce(transform.up * 100);

                //}
                if (rigidbody2D.linearVelocityY < maxwalkSpeed)
                {
                    rigidbody2D.AddForce(transform.up * 1000);
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        rigidbody2D.AddForce(transform.up * -100);
    }
}
