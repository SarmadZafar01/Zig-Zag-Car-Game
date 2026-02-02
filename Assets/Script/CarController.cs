using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CarController : MonoBehaviour
{

    [SerializeField]private float moveSpeed;

    bool faceLeft, firstTab;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManger.Instance.isGameStarted) {
            Move();
            checkInput();
        }

        if (transform.position.y <= -2)
        {
            GameManger.Instance.GameEnd();
        }
    
    }


    void Move()
    {
        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }

    void checkInput()
    {
        if (Input.GetMouseButtonDown(0))
        {


            chnageDirection();

        }
    }

    void chnageDirection()
    {

        if (faceLeft)
        {
            faceLeft = false;
            transform.rotation = Quaternion.Euler(0, 90, 0);
        }
        else
        {
            faceLeft = true;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
}
