using UnityEngine;
using System.Collections.Generic;

public class Item : MonoBehaviour
{
	public Color originalColor;
	public Color mouseOverColorGood = Color.green;
	public Color mouseOverColorBad = Color.red;
	public float grabDistance = 2f;
	public string debugSelectItemText = "";
	
	public Renderer meshRenderer;
	public bool isSelected = false;
	
	public List<GameObject> CollidedObjects = new List<GameObject>();
	// Use this for initialization
	void Start ()
	{
		meshRenderer = GetComponentInChildren<MeshRenderer>();
		originalColor = meshRenderer.material.color;	    
	}
	
	// Update is called once per frame
	void Update () {
	   
	}

	void OnMouseOver()
	{   
	   /* RaycastHit hit;
		Ray ray= Camera.main.ScreenPointToRay (Input.mousePosition);
		* */
		
		if (IsWithinGrabDistance)
		{
			meshRenderer.material.SetColor("_Color",mouseOverColorGood);
			debugSelectItemText = "Can grab!";            
			return;
		}
		meshRenderer.material.SetColor("_Color",mouseOverColorBad);
		debugSelectItemText = "Too far";
	}

	void OnMouseExit()
	{
				
		meshRenderer.material.SetColor("_Color",originalColor);
		debugSelectItemText = "Nothing selected";
	}

	private bool IsWithinGrabDistance
	{
		get
		{
			if (Vector3.Distance(Camera.main.transform.position, transform.position) <= grabDistance)
			{
				return true;
			}
			return false;
		}
	}

	void OnMouseUpAsButton()
	{        
		//if (IsWithinGrabDistance)        
			//PickMeUp();        
	}

	
	void OnCollisionEnter(Collision collision)
	{
		
		if (CollidedObjects.Contains(collider.gameObject))
			return;
		CollidedObjects.Add(collider.gameObject);
		CollidedObjects.Add(rigidbody.gameObject);
		//collider.gameObject.GetComponent<Inventory>() != null)
	   // PickMeUp();
	}

	public void PickMeUp(Transform pickerUpper)
	{
		//if (!renderer==null) renderer.enabled = false;
		//if (!meshRenderer == null) 
		meshRenderer.enabled = false;
		collider.enabled = false;
		transform.parent = pickerUpper;
		/*
		foreach (Transform  child in transform )
		{
			child.gameObject.SetActive(false);
		}
		*/
		//gameObject.SetActive(false);
		/*
		GameObject currentPlayer = Camera.main.transform.parent.gameObject;
		Inventory currentPlayerInventory = currentPlayer.GetComponent<Inventory>();
		currentPlayerInventory.AddItem(this);
		 * */
	}
}
