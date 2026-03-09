using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirLightRotation : MonoBehaviour
{
    public float UpDownSpeed = 1.5f;
    public float EastWestSpeed = 1.0f;
    public float darkAndClearSpeed = 0.5f;
    void Update()
    {
        transform.Rotate(new UnityEngine.Vector3(Time.deltaTime * UpDownSpeed * 10.0f, 0,  0), Space.Self);
        transform.Rotate(new UnityEngine.Vector3(0, Time.deltaTime * EastWestSpeed * 10.0f, 0), Space.Self);
        if (GetComponent<Light>().intensity <= 1.0f)
        {
            GetComponent<Light>().intensity += Time.deltaTime * darkAndClearSpeed * 0.1f;
            GetComponent<Light>().color -= new Color(-Time.deltaTime * darkAndClearSpeed * 0.01f, -Time.deltaTime * darkAndClearSpeed * 0.01f, Time.deltaTime * darkAndClearSpeed * 0.1f, 0.0f);
        }
        if (GetComponent<Light>().intensity > 1.0f)
        {
            GetComponent<Light>().intensity = 1.0f;
        }
    }
}
