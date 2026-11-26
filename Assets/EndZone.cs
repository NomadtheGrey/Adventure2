using UnityEngine;
using System.Collections;

public class EndZone : MonoBehaviour
{

    public string howToWin = "Bring the chalice here to win.";
    public string didWin = "The chalice has been returned.";
    public string currentMsg = "";
    public bool showGUI = false;
    public GameObject chalice;// = GameObject.FindGameObjectWithTag("Chalice").GetComponent<Item>();
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    void OnTriggerEnter(Collider c)
    {
        showGUI = true;
        currentMsg = c.gameObject.tag + " " + c.gameObject.name;
        if ((c.gameObject.tag == "Player") && (c.gameObject.GetComponent<Inventory>().ContainsItem(chalice)))
        {
            currentMsg = didWin;
            return;
        }
        //currentMsg = howToWin;
    }

    void OnGUI()
    {
        if (!showGUI) return;
        GUI.Label(new Rect(0,0,200,24),currentMsg );
    }
}
