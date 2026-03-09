using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class target2动 : MonoBehaviour
{
    public Controller con;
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
        em=em/300;//射箭的力度越大分数越高
        con.addscore(em);
    }
}
