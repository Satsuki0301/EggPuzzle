using UnityEngine;

public class BoxControll : MonoBehaviour
{
    private int cnt = 0;
    private int count = 0;
    private PlayerControll playerControll;


    void Start()
    {
        playerControll = GameObject.Find("Player").GetComponent<PlayerControll>();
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
                break;
            //オタマジャクシ
            case 2:
                Debug.Log(2);
                break;
            //変える
            case 3:
                Debug.Log(3);
                break;

            case 4:
                Destroy(gameObject);
                break;
        }
        
        

        
    }
}
