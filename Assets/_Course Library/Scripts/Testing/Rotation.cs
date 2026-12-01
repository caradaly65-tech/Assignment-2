using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class reticle : MonoBehaviour
{
    //set the object rotation speed visibly instead of in code
    [SerializeField]
    //1.0f rotations/sec
    private float rotateSpeed = 1.0f;

    //called before the first frame
    //to spin the object Coroutines must have a return Type
    void Start()
    {
        //starts the Coroutine
        StartCoroutine(Spin());
    }
  
    //IEnumerator is an interface that allows you to iterate over a collection of items one by one
    private IEnumerator Spin()
    {
        //to rotate smootly on each frame
        while (true)
        {
            //transform.Rotate - transform function from Rotate class
            //transform.up- along y axis
            //Time.deltaTime - how much time since last frame
            //360 * rotateSpeed * Time.deltaTime - how much needed to rotate each frame
            transform.Rotate(transform.up, 360 * rotateSpeed * Time.deltaTime);

            // restarts the loop over so it does not break the code
            yield return 0;
        }
    }
}