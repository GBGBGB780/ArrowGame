using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 射击点 : MonoBehaviour
{
    public Controller con;
    public target1 t1;
    public target1 t2;
    public target1 t3;
    public target1 t4;
    public target1 t5;
    public target1 t6;
    public target1 t7;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter()
    {
        con.gameState=true;
        gamestart();
    }
    public void OnTriggerExit()
    {
        con.gameState=false;
        t1.restart();
        t2.restart();
        t3.restart();
        t4.restart();
        t5.restart();
        t6.restart();
        t7.restart();
        con.arrow_num=0;
        con.score=0;
    }
    public void gamestart()
    {
        con.arrow_num=10;
    }
}
