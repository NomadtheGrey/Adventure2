using UnityEngine;
using System.Collections;

public class PlayerInput : MonoBehaviour
{
    public PlayerMain player;
    
    // Use this for initialization
	void Start () {
	    player = gameObject.GetComponent<PlayerMain>();
	}
	
	// Update is called once per frame
	void Update () {
        //drop stuff...?
	    if (Input.GetAxis("Fire2") != 0.0f)
	    {
	        DropItem();
	    }
	}

    private void DropItem()
    {
        var myInventory = GetComponent<Inventory>();
        myInventory.RemoveItem();
    }
}
