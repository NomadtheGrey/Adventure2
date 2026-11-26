using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

[ExecuteInEditMode]
public class HideShowCeilings : MonoBehaviour
{
    public GameObject Maze;
    public GameObject theMaze;
    public bool doHideCeilings = false;
    private bool didHideCeilings = false;
    public List<GameObject> AllCeilings = new List<GameObject>();
    public List<MeshCollider> allColliders = new List<MeshCollider>(); 
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update ()
	{
        ShowHideCeilings();
	}
    void ShowHideCeilings()
    {
        bool tDo = doHideCeilings;
        bool tDid = didHideCeilings;
        GameObject tMaze = GameObject.Find("EntireMaze");
        theMaze = tMaze;

        allColliders = GetComponentsInChildren<MeshCollider>().ToList();

        AllCeilings = (from Transform a in GetComponentsInChildren<Transform>()
                                     // where a.gameObject.name == "Ceiling"
                                      select a.gameObject).ToList();

        foreach (var ceiling in AllCeilings)
        {
            ceiling.SetActive(!doHideCeilings);
        }     
    }

}
