using UnityEngine;
using UnityEngine.SceneManagement;

public class Needle : MonoBehaviour
{

    private Rigidbody2D rigid2D;
    private GameObject player;

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            //Destroy(player);
            //player.transform.position = Vector3.zero;
        }
    }

}
