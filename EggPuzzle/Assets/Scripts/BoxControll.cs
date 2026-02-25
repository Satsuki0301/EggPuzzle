using UnityEngine;
using UnityEngine.UI;

public class BoxControll : MonoBehaviour
{
    private int cnt = 0;
    private int count = 0;
    private PlayerControll playerControll;
    private Rigidbody2D rigidbody2D;
    private Image image;
    public Sprite newimage;


    void Start()
    {
        playerControll = GameObject.Find("Player").GetComponent<PlayerControll>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        image = GetComponent<Image>();
        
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
                frog();
                break;

            case 4:
                Destroy(gameObject);
                break;
        }
        
        

        
    }

    private void egg() {
        image.sprite = newimage;
        //rigidbody2D.constraints = RigidbodyConstraints2D.FreezePositionX;
    }

    private void Tadpole() {
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    private void frog() {
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezePositionX;
    }

}
