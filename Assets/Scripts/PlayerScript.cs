using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
   [SerializeField] float speed = 10f;
    float dir;
    Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
       dir = Input.GetAxis("Horizontal");
        if(Camera.main.transform.position.y - transform.position.y > 7f)
        {
             FindObjectOfType<GameController>().GameOver();

        }
    }
    
    private void FixedUpdate()
    {
       Vector2 velocity = rb.velocity;
        velocity.x = dir * speed;
        rb.velocity = velocity;
    }
}
