using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform traget;
    Vector3 distance;
    public float FolloSpeed;

    [SerializeField]
    [Range(0f, 1f)] float lerpTime;
    [SerializeField] Color[] myColor;

    int colorIndex;
    float chnage;
    int lenm;


    // Start is called before the first frame update
    void Start()
    {
        distance = traget.position - transform.position;
        lenm = myColor.Length;
    }

    // Update is called once per frame
    void Update()
    {
        if (traget.position.y >= 0)
        {
            follow();
        }

        Camera.main.backgroundColor = Color.Lerp(Camera.main.backgroundColor, myColor[colorIndex],lerpTime*Time.deltaTime);

        chnage = Mathf.Lerp(chnage, 1f, lerpTime * Time.deltaTime);
        if (chnage > 0.9f)
        {
            chnage = 0f;
            colorIndex++;
            colorIndex = (colorIndex >= lenm) ? 0 : colorIndex;
        }


    }

    void follow()
    {
        Vector3 currentPOS = transform.position;
        Vector3 targetPos = traget.position - distance;

        transform.position = Vector3.Lerp(currentPOS, targetPos, FolloSpeed * Time.deltaTime);
    }
}
