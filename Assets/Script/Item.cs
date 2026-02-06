using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public GameObject starblast, DimondBlast;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if(gameObject.tag== "Star")
            {
                GameManger.Instance.getStar();
                Instantiate(starblast, transform.position, Quaternion.identity);
            }

            if (gameObject.tag == "Dimond")
            {
                GameManger.Instance.getDiamon();
                Instantiate(DimondBlast, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }

     
    }


   
}
