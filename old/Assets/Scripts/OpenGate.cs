using UnityEngine;
using System.Collections;

public class OpenGate : MonoBehaviour
{

	public GameObject gate;
	public GameObject key;
	public const string TRIGGER_STAY_GENERIC = "Something is in the trigger zone.";
	public const string TRIGGER_STAY_PLAYER = "A player is in the trigger zone.";
	public const string TRIGGER_STAY_KEY = "A player is holding a key in the trigger zone.";
	public const string TRIGGER_STAY_KEY_CORRECT = "A player is holding the correct key in the trigger zone.";
	public const string TRIGGER_STAY_EMPTY = "";
	public string triggerMessageCurrent = "";

	public int triggerEntryCount = 0;
	public bool isOpen = false;

	// Use this for initialization
	void Start ()
	{
		triggerMessageCurrent = TRIGGER_STAY_EMPTY;
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnGUI()
	{
		if (triggerEntryCount == 0)
		{
			triggerMessageCurrent = TRIGGER_STAY_EMPTY;
		}

		GUI.Label(new Rect(0,400,200,40),triggerMessageCurrent );
	}

	void OnTriggerEnter(Collider other)
	{
		triggerEntryCount++;
	}
	void OnTriggerExit(Collider other)
	{
		triggerEntryCount--;
	}
	void OnTriggerStay(Collider other)
	{
		if (isOpen)
		{
			triggerMessageCurrent = gate.name + " already opened with the " + key.name + ".";
			return;
		}
		triggerMessageCurrent = TRIGGER_STAY_GENERIC;
		Inventory inv = other.gameObject.GetComponent<Inventory>();
		if (inv == null || inv.items.Count <= 0 || !inv.items.Contains(key))
		{
			triggerMessageCurrent = "You must first acquire the " + key.name + " to open the " + gate.name;
			return;
		}
		
		GameObject currentItem = inv.GetCurrentItem();

		if (inv.items.Contains(key) && currentItem != key)
		{
			triggerMessageCurrent = "You must equip the " + key.name + " with the mouse wheel!";
			return;
		}
			
		if (currentItem == key)
		{            
			DoOpen();
		}
	}

	private void DoOpen()
	{
		isOpen = true;
		triggerMessageCurrent = "You opened the " + gate.name + " with the " + key.name + ".";
		Animation anim = gate.GetComponent<Animation>();
		if (anim == null) return;
		anim.wrapMode = WrapMode.Once;
		anim.Play();        
	}
}
