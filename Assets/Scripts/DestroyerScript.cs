using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyerScript : MonoBehaviour
{ 
    Camera camera;
    float deadZone = 10f;

    // Start is called before the first frame update
    void Start()
    {
        camera =Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if(camera.transform.position.y - transform.position.y > deadZone)
        {
            Destroy(gameObject);
        }
    }
}
