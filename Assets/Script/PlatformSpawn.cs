using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawn : MonoBehaviour
{

    //Variable 
   
    [SerializeField] private GameObject _Platform;  // pLATFORM pREFAB
    [SerializeField] private Transform _LastPlatfromTrasform;


   
    Vector3 lastPos;
    Vector3 Newpos;

   public bool isStop;
    



    // Start is called before the first frame update
    void Start()
    {
        lastPos = _LastPlatfromTrasform.position;
        StartCoroutine(spawnplatfrom());


    }

    // Update is called once per frame
    void Update()
    {
       
    }

    void genrateplatfrom()
    {
        Newpos = lastPos;

        int RandomVale = Random.Range(0, 2);

        if (RandomVale > 0)
        {
            Newpos.x += 2f;
        }
        else
        {
            Newpos.z += 2f;
        }

      
    }

    IEnumerator spawnplatfrom()
    {
        while (!isStop)
        {
         
            
                genrateplatfrom();
                Instantiate(_Platform, Newpos, Quaternion.identity);
                lastPos = Newpos;
                yield return new WaitForSeconds(0.2f);
            
        }
    }
}
