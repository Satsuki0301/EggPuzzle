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
        transform.Translate(-speed, 0, 0);
    }

    private void Frog() {
        image.sprite = FrogImage;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezePositionX;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(cnt == 3)
        {

        }
    }
}
