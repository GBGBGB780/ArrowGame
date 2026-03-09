using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    public Rigidbody rigid;
    public float Emissivity;//发射力
    public Vector3 箭矢上个位置;
    public bool 未命中物体=true;
    public TrailRenderer 拖尾;
    public Collider 弓箭头碰撞;
    public float 时间;
    public void OnCollisionEnter(Collision collision)
    {
        foreach(ContactPoint fFor in collision.contacts)
        {
            if(rigid.constraints != RigidbodyConstraints.FreezeAll)
            {
                if(fFor.thisCollider==弓箭头碰撞)
                {

                    if(!collision.gameObject.GetComponent<Arrow>())
                    {
                        transform.parent = collision.transform;
                        rigid.constraints = RigidbodyConstraints.FreezeAll;//去掉刚体
                        未命中物体=false;
                    }

                    if(collision.gameObject.GetComponent<target1>())
                    {
                        collision.gameObject.GetComponentInParent<target1>().hit(Emissivity*2);
                    }
                    if(collision.gameObject.GetComponentInParent<target2动>())
                    {
                        collision.gameObject.GetComponentInParent<target2动>().hit(Emissivity*2);
                        print("1");
                    }
                }
            }
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        rigid.AddForce(transform.forward*Emissivity*2);//蓄力射击
    }

    // Update is called once per frame
    void Update()
    {
        if(未命中物体)
        {
            if(transform.position != 箭矢上个位置)//让箭矢掉落时箭头朝下
            {
                transform.forward = transform.position - 箭矢上个位置;
            }
            箭矢上个位置 = transform.position;
        }

        if(!未命中物体)
        {
            this.时间 += (Time.deltaTime);
            if(时间>=1)
            {
                this.拖尾.enabled = false;
            }
        }

    }
}
