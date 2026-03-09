using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class target1 : MonoBehaviour//固定靶
{
    public Controller con;
    public Animator 重伤倒地;
    public Animator 满血复活;
    public bool gameState=false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void hit(float em)
    {
        em=em/1000;//射箭的力度越大分数越高
        con.addscore(em);
        重伤倒地.SetBool("hit",true);

    }
    public void restart()
    {
        重伤倒地.SetBool("hit",false);
    }
}

//this.击中时间1 += (Time.deltaTime);记录击中的时间