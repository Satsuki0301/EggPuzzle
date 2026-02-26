using UnityEngine;
using UnityEditor.SearchService;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{

    private Rigidbody2D rigid2D;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite open;

    // find key のせいで、keyオブジェクトをDestroy できません
    private bool goalFlg;

    void Start()
    {
        //goalFlg = GameObject.Find("key").GetComponent<Key>().keyFlg2();
        rigid2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        goalFlg = GameObject.Find("key").GetComponent<Key>().keyFlg2();

        if (collision.gameObject.tag == "Player")
        {
            if (goalFlg == true)
            {
                spriteRenderer.sprite = open;
                goalFlg = false;
                Debug.Log("ゴール");
                // ここでシーン遷移
                SceneManager.LoadScene("StartScene");
            }
            else
            {
                Debug.Log("鍵がありません");
            }
        }
    }
}
