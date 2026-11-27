using UnityEngine;
using System.Collections;

public class Portal : MonoBehaviour
{
	public Transform remoteDestination;
	public Transform localDestination;

	public bool didHit = false;
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnCollisionEnter(Collision collision)
	{
		didHit = true;	
	}

	void OnGUI()
	{
		if (didHit)
		{
			GUI.Label(new Rect(400,400,200,40),"Yay, I was hit by something!" );
		}
	}
	void OnTriggerEnter(Collider other)
	{
		Debug.Log ("I've been hit!");
		didHit = true;
		other.gameObject.transform.position = remoteDestination.position;
	}
}
