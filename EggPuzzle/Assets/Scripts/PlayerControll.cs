using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControll : MonoBehaviour
{

    [SerializeField] private GameObject box;
    //歩くスピード
    [SerializeField] private float speed;

    private Rigidbody2D rigid2D;
    private SpriteRenderer spriteRenderer;

    private int cnt = 0;
    private float workcnt = 0;

    [SerializeField] private Sprite[] work;
    [SerializeField] private Sprite stop;
    [SerializeField] private Sprite spon;

    [SerializeField ]private int eggMax;
    private int eggSum = 0;

    [SerializeField] private TextMeshProUGUI eggSumText;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        rigid2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space) && rigid2D.linearVelocityY <= 0.001 && rigid2D.linearVelocityY >= -0.001)
        {
            rigid2D.AddForce(transform.up * 250);
        }
    }

    void Update()
    {
        //テキスト
        eggSumText.text = (eggMax - eggSum).ToString();
        if (this.gameObject.transform.position.y <= -10)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        //横移動
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-speed, 0, 0);
            spriteRenderer.flipX = true;
            workMosyon();

        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(speed, 0, 0);
            spriteRenderer.flipX = false;
            workMosyon();
        }
        else
        {
            spriteRenderer.sprite = stop;
        }

        if (eggMax > eggSum)
        {
            //box生成
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                CreateBox(-1, 0);
            }
            else
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                CreateBox(1, 0);
            }
            else
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                Vector3 pos = gameObject.transform.position;
                pos.y += 1;
                Instantiate(box, pos, Quaternion.identity);
                cnt++;
                spriteRenderer.sprite = spon;
                eggSum++;

            }
            else
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                CreateBox(0, -1);
            }        }
        
    }

    private void workMosyon()
    {
        spriteRenderer.sprite = work[(int)workcnt % 4];
        workcnt += 0.03f;
    }

    private void CreateBox(int chooseX, int chooseY)
    {
        Vector3 pos = gameObject.transform.position;
        Vector3 vector3 = new Vector3(pos.x + -chooseX, pos.y + -chooseY, pos.z);
        gameObject.transform.position = vector3;
        Instantiate(box, pos, Quaternion.identity);
        cnt++;
        spriteRenderer.sprite = spon;
        eggSum++;
    }

    public int Setter()
    {
        return cnt;
    }
}
