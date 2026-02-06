using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    public GameObject pltformBlaster;
    public GameObject Dimond;
    public GameObject star;

    // Start is called before the first frame update
    void Start()
    {
        int randomNumber = Random.Range(1, 21);

        Vector3 tempPos= transform.position;
        tempPos.y += 1.2f;

        if (randomNumber < 4)
        {
            Instantiate(star, tempPos, star.transform.rotation);
        }
        if (randomNumber == 7)
        {
            Instantiate(Dimond, tempPos, Dimond.transform.rotation);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Invoke("FallDown", 0.2f);
        }
    }

    void FallDown()
    {
        Instantiate(pltformBlaster, transform.position, Quaternion.identity);
        GetComponent<Rigidbody>().isKinematic = false;
        Destroy(gameObject, 0.5f);
    }
}
