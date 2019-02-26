using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fruitBasicBehavior : MonoBehaviour {

    public float verticalSpeed;
    public float rotationSpeed;
    public float dropTime;
    public float splashTime;
    public float scaleTime;

    private GameObject centerR;
    private GameObject centerC;
	

    //This script covers basic capabilities of all fruits and depending on which fruit this is attached to a subset of the methods are called

    /// <summary>
    /// note to self: depending on how many of spawn spots you have, you need to have seperate prefabs for fruits, e.g. 3 different apple tags
    /// </summary>
	void Start () {
		
	}
	
	void Update () {
		
	}
}
