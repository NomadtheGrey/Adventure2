using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Inventory : MonoBehaviour
{
	public List<GameObject> items = new List<GameObject>();
	//public int currentItemIndex;
	public GameObject myPlayer;
	private int itemIndex = 0;

	// Use this for initialization
	void Start ()
	{
		myPlayer = gameObject;
	}
	
	// Update is called once per frame
	void Update () {
		if (items.Count == 0) return;
		if (Input.GetAxis("Mouse ScrollWheel") < 0)
		{
			itemIndex--;
			if (itemIndex <0)
			{
				itemIndex = items.Count + itemIndex;
			}
		}
		if (Input.GetAxis("Mouse ScrollWheel") > 0)
		{
			itemIndex++;
			itemIndex = itemIndex % items.Count;    
		}

		foreach (GameObject itemGO in items)
		{		
			Item currentItem = itemGO.GetComponent<Item>();
			currentItem.isSelected = (currentItem.gameObject == GetCurrentItem());
			if (currentItem.isSelected)
			{
				currentItem.meshRenderer.enabled = true;
				currentItem.transform.position = transform.position + transform.forward;
				currentItem.transform.rotation = transform.rotation;
				continue;                
			}
			currentItem.meshRenderer.enabled = false;
				  //if (child.gameObject == GetCurrentItem())
		/*
			foreach (Transform child in transform)
			{
				if (child.gameObject.GetComponent<Camera>()!=null) continue;
		  
				{
					child.gameObject.SetActive(true);
					foreach (Transform  grandchild in transform)
					{
						grandchild.gameObject.SetActive(true);
					}
					continue;                    
				}
				child.gameObject.SetActive(false);
			}
			*/
			/*
				itemGO.renderer.enabled = true;
				foreach (Transform child in transform)
				{
					
				}
			 * */
				//itemGO.SetActive(true);
				//renderer.enabled = true;
			
		}
		
	}

	public GameObject GetCurrentItem()
	{
		if (items.Count <= 0) return null;
		return (items[itemIndex]);
	}
	
	void OnGUI()
	{
		
		var textDimensions = GUI.skin.label.CalcSize(new GUIContent("This is a very, very long string and we don't care how long it is"));
		
		int textMaxWidth = (int)textDimensions.x;
		int textHeight = (int)textDimensions.y;

		//GUI.Box(new Rect(0, (0 + 1) * textHeight, textMaxWidth, textHeight), "Hello");                

		GUI.Label(new Rect(0,0,textMaxWidth,textHeight),"Items Collected: " );
		if (items.Count == 0)
		{
			GUI.Label(new Rect(0, textHeight, textMaxWidth, textHeight), "None");
			return;            
		}

		
		GUI.Label(new Rect(400,0,textMaxWidth,textHeight),items[itemIndex].name + itemIndex.ToString() );
		GUI.Label(new Rect(400,textHeight,textMaxWidth,textHeight),GetCurrentItem().name);
		for (int i = 0; i < items.Count; i++ )
		{
			int textWidth = (int)GUI.skin.label.CalcSize(new GUIContent(items[i].name + " " + i.ToString())).x;
			GUI.Label(new Rect(0, (i + 1) * textHeight, textWidth, textHeight), items[i].name + " " + i.ToString()  );
			if (i==itemIndex)
			{
				GUI.Box(new Rect(0, (i+1)*textHeight, textWidth, textHeight), items[i].name + " " + i.ToString() );                
			}
		}

	}
	public void AddItem(Item itemToAdd)
	{
		items.Add(itemToAdd.gameObject);
		//itemToAdd.gameObject.transform.parent = myPlayer.transform;
		//itemToAdd.gameObject.rigidbody.useGravity = false;
		//itemToAdd.gameObject.collider.enabled = false;
		
	}


	public void OnControllerColliderHit(ControllerColliderHit hit)
	{
		Item hitItem = hit.collider.gameObject.GetComponent<Item>();
		if (hitItem != null)
		{
			AddItem(hitItem);
			hitItem.PickMeUp(transform); 
		}
	}
	public void RemoveItem()
	{
		if (items.Count == 0) return;
		RemoveItem(itemIndex);
	}

	public void RemoveItem(int itemIndex)
	{
		GameObject i = items[itemIndex];
		RemoveItem(i);

	}

	public void RemoveItem(GameObject itemToRemove)
	{
		items.Remove(itemToRemove);
		itemToRemove.SetActive(true);
		itemToRemove.transform.parent = null;
		itemToRemove.transform.position = myPlayer.transform.position + myPlayer.transform.forward;
	}
	
	public bool ContainsItem(GameObject whatItem)
	{
		return (items.Contains(whatItem));
	}
}
