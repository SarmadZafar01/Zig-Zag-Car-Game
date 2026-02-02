using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform traget;
    Vector3 distance;
    public float FolloSpeed;


    // Start is called before the first frame update
    void Start()
    {
        distance = traget.position - transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (traget.position.y >= 0)
        {
            follow();
        }


    }

    void follow()
    {
        Vector3 currentPOS = transform.position;
        Vector3 targetPos = traget.position - distance;

        transform.position = Vector3.Lerp(currentPOS, targetPos, FolloSpeed * Time.deltaTime);
    }
}
