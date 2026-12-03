using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Background : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(0, -0.3f, 0) * Time.deltaTime * 3f);
        if (transform.position.y < -12.87f)
        {
            transform.position = new Vector3(transform.position.x, 10.53f, transform.position.z);
        }
    }
}
