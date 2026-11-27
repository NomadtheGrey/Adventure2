using UnityEngine;
using System.Collections;

public class Magnet : MonoBehaviour
{

	public float pullSpeed = 1.0f;  //meters per second 
	public float pullRange = 20.0f;
	public Collider magnetism;
	public Item baseItem;
	public Item[] allItems;
	// Use this for initialization
	void Start ()
	{
		magnetism.enabled = false;
		allItems = FindObjectsOfType<Item>();		
	}
	
	// Update is called once per frame
	void Update ()
	{

		baseItem = gameObject.GetComponent<Item>();
		magnetism.enabled = baseItem.isSelected;
		if (!magnetism.enabled) return;
		
		Vector3 magnetPosition = transform.position;
		foreach (Item thisItem in allItems)
		{
			float itemDistance = Vector3.Distance(thisItem.gameObject.transform.position, transform.position);
			if (itemDistance <= pullRange)
			{
				
				Vector3 itemPosition = thisItem.gameObject.transform.position;
				Vector3 newPosition = Vector3.MoveTowards(itemPosition, magnetPosition, Time.deltaTime * pullSpeed);
				thisItem.gameObject.transform.position = newPosition;
			}
		}
	}

	/*
	void OnTriggerEnter(Collider other)
	{
		GameObject otherGameObject = other.gameObject;
		Item otherItem = otherGameObject.GetComponent<Item>();
		

		if (otherItem != null)
		{
			Debug.Log("triggered by magnet: " + otherGameObject.name);
			

			otherGameObject
		}
	}
	 * */

	void OnTriggerStay(Collider other)
	{
		/*
		GameObject otherGameObject = other.gameObject;
		Item otherItem = otherGameObject.GetComponent<Item>();

		
		if (otherItem != null)
		{
			Debug.Log("triggered by magnet: " + otherGameObject.name);
			Vector3 magnetPosition = transform.position;
			Vector3 itemPosition = otherGameObject.transform.position;
			Vector3 newPosition = Vector3.MoveTowards(itemPosition, magnetPosition, Time.deltaTime*pullSpeed);

			otherGameObject.transform.position = newPosition;
		}
		 * */
	}

	void OnCollisionStay(Collision coll)
	{
		/*
		Collider other = coll.collider;
		GameObject otherGameObject = other.gameObject;
		Item otherItem = otherGameObject.GetComponent<Item>();


		if (otherItem != null)
		{
			Debug.Log("triggered by magnet: " + otherGameObject.name);
			Vector3 magnetPosition = transform.position;
			Vector3 itemPosition = otherGameObject.transform.position;
			Vector3 newPosition = Vector3.MoveTowards(itemPosition, magnetPosition, Time.deltaTime * pullSpeed);

			otherGameObject.transform.position = newPosition;
		}
		 * */
	}
}
