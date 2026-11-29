using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CamController : MonoBehaviour
{
    public Transform target;
    public float speed;
    public float distance;


    // Update is called once per frame
    void Update()
    {


        //Move the camera towards the location
        transform.position = new Vector3(target.position.x, transform.position.y, target.position.z);



    }
}
