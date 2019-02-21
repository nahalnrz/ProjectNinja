using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VitaminDrop : MonoBehaviour {


    public bool isHit;



	void Start () {
		
	}
	

	void Update () {


        //testing for creating a spawining behavior for vitamins when fruits are slashed.
        if (Input.GetKey(KeyCode.Space)) { }
	}

    public void OnCollisionEnter(Collision collision)
    {
        
    }
}
