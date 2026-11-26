using UnityEngine;
using System.Collections;

[ExecuteInEditMode]
public class SayNorth : MonoBehaviour
{
    private string displayText = "--^--" + "\n" + "--|--" + "\n" + "NORTH";
	// Use this for initialization
	void Start ()
	{
	    gameObject.GetComponent<TextMesh>().text = displayText;
	}
	
	// Update is called once per frame
	void Update () {
	    
	}
}
