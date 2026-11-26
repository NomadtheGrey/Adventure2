using UnityEngine;
using System.Collections;

public class Temporary : MonoBehaviour {
    public float duration = 10.0f;

	// Use this for initialization
	void Start () {
	    Destroy(gameObject,duration);
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
