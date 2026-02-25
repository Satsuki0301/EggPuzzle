using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerControll : MonoBehaviour
{

    [SerializeField]private GameObject box;
    [SerializeField]private float speed;
    private Rigidbody2D rigid2D;
    private int cnt = 0;

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space) && rigid2D.linearVelocityY == 0)
        {
            rigid2D.AddForce(transform.up*300);
        }
    }

    void Update()
    {
        //横移動
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-speed,0,0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(speed,0,0);
        }

        //box生成
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            CreateBox(-1,0);
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            CreateBox(1,0);
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            CreateBox(0,1);
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            CreateBox(0,-1);
        }
    }

    private void CreateBox(int chooseX,int chooseY)
    {
        Vector3 pos = gameObject.transform.position;
        pos.x += chooseX;
        pos.y += chooseY;
        Instantiate(box,pos,Quaternion.identity);
        cnt++;
    }

    public int Setter()
    {
        return cnt;
    }
}
