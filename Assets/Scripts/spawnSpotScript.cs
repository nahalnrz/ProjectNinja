using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnSpotScript : MonoBehaviour {

    public GameObject[] fruit;


    public GameObject[] spot;


    private int[] fruitCnt = {0,0,0,0,0};
    public int fruitLim = 5;

    //This script is attached to circle rotating spawn spot and instantiates the prefabs with its own tag.
    //It will check for the 5 fruits with tag tag and reinstatiates each fruit when it no longer exists in 
    //the hierarchy anymore for a limited number of times

    void Start () {
		
	}
	

	void Update () {

        //fruit 1
        if (!GameObject.Find(fruit[0].name.ToString()+"(Clone)") && fruitCnt[0]<= fruitLim) {
            for (int i = 0; i < 1; i++) {
                Instantiate(fruit[0], spot[0].transform.position, Quaternion.identity);
            }
            fruitCnt[0]++;
        }
        //fruit 2
        if (!GameObject.Find(fruit[1].name.ToString() + "(Clone)") && fruitCnt[1] <= fruitLim) {
            for (int i = 0; i < 1; i++) {
                Instantiate(fruit[1], spot[1].transform.position, Quaternion.identity);
            }
            fruitCnt[1]++;
        }
        //fruit 3
        if (!GameObject.Find(fruit[2].name.ToString() + "(Clone)") && fruitCnt[2] <= fruitLim) {
            for (int i = 0; i < 1; i++) {
                Instantiate(fruit[2], spot[2].transform.position, Quaternion.identity);
            }
            fruitCnt[2]++;
        }
        //fruit 4
        if (!GameObject.Find(fruit[3].name.ToString() + "(Clone)") && fruitCnt[3] <= fruitLim) {
            for (int i = 0; i < 1; i++) {
                Instantiate(fruit[3], spot[3].transform.position, Quaternion.identity);
            }
            fruitCnt[3]++;
        }
        //fruit 5
        if (!GameObject.Find(fruit[4].name.ToString() + "(Clone)") && fruitCnt[4] <= fruitLim) {
            for (int i = 0; i < 1; i++) {
                Instantiate(fruit[4], spot[4].transform.position, Quaternion.identity);
            }
            fruitCnt[4]++;
        }
    }
}
