using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour
{
    public bool gameState=false;
    public bool isshow=false;//鼠标显示
    public int arrow_num=0;
    public float score=0;
    public UnityEngine.UI.Text 第一行;
    public UnityEngine.UI.Text 第二行;
    public Animator 瞄准;
    public Animator 取消瞄准;
   
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyUp(KeyCode.Tab))
        {
            if(isshow)
            {
                isshow=false;
                Cursor.lockState = CursorLockMode.Locked;
            }
            else
            {
                isshow=true;
                Cursor.lockState = CursorLockMode.None;
            }
        }

        if(gameState)
        {//文本的显示
            第一行.text = "剩余箭矢： "+arrow_num;
            第二行.text = "得分： "+score;
        }
        else
        {
            第一行.text = "";
            第二行.text = "";
        }

        if(Input.GetKeyDown(KeyCode.Mouse1))
        {
            瞄准.Play("瞄准");
        }
        if(Input.GetKeyUp(KeyCode.Mouse1))
        {
            取消瞄准.Play("取消瞄准");
        }

    }
    public void addscore(float sc)
    {
        score+=sc;
    }
}

        // if(一.是否射击)
        // {
        //     静态目标计数器.text = "剩余数量:"+一.个数;
        //     静态目标计分器.text = "得分:"+一.分数;
        // }
        // if(!一.是否射击)
        // {
        //     静态目标计数器.text = "";
        //     静态目标计分器.text = "";

        // if (GUI.Button(new Rect(20, 95, 60, 30), "变天！"))
        // {
        //     if(sky%2==1)  //sky为我自己设置的一个参数，以便进行切换
        //     {
        //         RenderSettings.skybox=nightsky;  //nightsky和moringsky是天空盒的名字，材质为Material
        //         sky++;
        //     }
        //     else
        //     {
        //         RenderSettings.skybox=moringsky;
        //         sky++;
        //     }
        // }