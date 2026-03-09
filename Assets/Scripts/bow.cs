using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bow : MonoBehaviour
{
public float sensitivity = 200f; // 鼠标灵敏度
public Transform playerBody; // 玩家角色

float xRotation = 0f;
public KeyCode 前,后,左,右;
public float movespeed=4;//移动速度
public Controller con;
public Transform shootpoint;//发射点
public float power;//蓄力强度
public AnimationCurve powercurve;//蓄力曲线
public Animator 射箭动画;
public Arrow arrow;//箭矢模型

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!con.isshow)
        {
            float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -60f, 30f); // 限制抬头低头的角度 原为-90f,90f

            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);

            if(Input.GetKey(前))
            {
                playerBody.Translate(Vector3.forward*Time.deltaTime*movespeed);
            }
            if(Input.GetKey(后))
            {
                playerBody.Translate(Vector3.back*Time.deltaTime*movespeed);
            }
            if(Input.GetKey(左))
            {
                playerBody.Translate(Vector3.left*Time.deltaTime*movespeed);
            }
            if(Input.GetKey(右))
            {
                playerBody.Translate(Vector3.right*Time.deltaTime*movespeed);
            }
            if(con.arrow_num>0)
            {
                if(Input.GetKeyDown(KeyCode.Mouse0))
                {
                    power=0;
                    射箭动画.SetBool("Fire",true);
                    con.arrow_num--;
                }
                if(Input.GetKey(KeyCode.Mouse0))
                {
                    power+=Time.deltaTime;
                }
                if(Input.GetKeyUp(KeyCode.Mouse0))
                {
                    Arrow ar=Instantiate(arrow,shootpoint.position,shootpoint.rotation);
                    ar.Emissivity=powercurve.Evaluate(power);
                    射箭动画.SetBool("Fire",false);
                }
            }
        }
    }
}

//使用鼠标右键调整视角
    // public float speed_t=0.1f;//云台速度
    // public float speed_fy=0.1f;//俯仰速度
    // public Vector3 mou1;//上一帧的鼠标位置
        // if(Input.GetKeyDown(KeyCode.Mouse1))
        // {
        //     mou1=Input.mousePosition;
        // }
        // if(Input.GetKey(KeyCode.Mouse1))
        // {
        //     boar_t.Rotate(Vector3.up*( mou1-Input.mousePosition).x*speed_t);
        //     boar.Rotate(Vector3.right*( mou1-Input.mousePosition).y*speed_fy);
        // }
        // mou1=Input.mousePosition;