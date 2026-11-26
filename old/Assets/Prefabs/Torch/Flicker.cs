using UnityEngine;
using System.Collections;

[ExecuteInEditMode]
public class Flicker : MonoBehaviour
{
    public float frequency = .2f;
    public Vector3 basicPosition;
    public float elapsed = 0;
    public float now;
	// Use this for initialization
	void Start () {
	    basicPosition = transform.parent.position;
	    now = Time.time;
	}
	
	// Update is called once per frame
	void Update ()
	{
	    elapsed += Time.deltaTime;
        if (elapsed >=frequency)
        {
            DoFlicker();
            elapsed -= frequency;
        }	    
	}

    public void DoFlicker()
    {        
        Vector3 offsetPosition = Random.insideUnitSphere;
        transform.position = basicPosition + offsetPosition;        
    }


}
