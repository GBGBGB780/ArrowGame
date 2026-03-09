using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
// using UnityEditor.SceneManagement; 希望实现的逻辑不要使用UnityEditor，否则打包的时候会报错

public class ground : MonoBehaviour
{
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
    }
    public void OnTriggerExit(Collider player)
    {
        if(player.tag=="Player")
            SceneManager.LoadScene("SampleScene");
    }
}
