using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test : MonoBehaviour {

	void Start () {
		
	}
	

	void Update () {
		
	}

    public void OnCollisionEnter(Collision collision)
    {
        collision.collider.name.Equals("Cube");
        Debug.Log("this happened");
        Debug.Log(collision.contacts[0].point.ToString());
    }
}
