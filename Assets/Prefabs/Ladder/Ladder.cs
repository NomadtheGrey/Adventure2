using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Ladder : MonoBehaviour
{

	public Item baseItem;
	
	public GameObject portalPrefab1;
	public GameObject portalPrefab2;
	
	public GameObject portalInstance1;
	public GameObject portalInstance2;

	private RaycastHit[] hitInfo;// = new RaycastHit[];
	private RaycastHit hitInfoSingle;
	private Ray lookRay;
	public string pointInfo = "";

	public GameObject debugHitToken;
	public List<Ray> debugRays = new List<Ray>();
	// Use this for initialization
	void Start ()
	{
		baseItem = gameObject.GetComponent<Item>();
	}
	
	// Update is called once per frame
	void Update()
	{
		if (!baseItem.isSelected) return;
		Transform startRayLoc = Camera.main.transform;
		Debug.DrawRay(startRayLoc.position , startRayLoc.position + startRayLoc.forward * 150);
		DrawDebugRays();
		if (Input.GetMouseButtonUp(0))
		{
			
			
			lookRay = new Ray(startRayLoc.position, startRayLoc.position + startRayLoc.forward * 150);
			Physics.Raycast(lookRay,out hitInfoSingle);
            hitInfo = Physics.RaycastAll(hitInfoSingle.point, -hitInfoSingle.normal *40);

			Vector3 direction = (hitInfoSingle.point -hitInfoSingle.normal *40);//startRayLoc.position - hitInfoSingle.point).normalized;
			//hitInfo = Physics.RaycastAll(straightRay);
			RaycastHit? goodExitSpot = ValidPortalLocation(hitInfo,direction);
			
			if (goodExitSpot==null) return;
			//if (destinationHit.point) return;
			Destroy(portalInstance1);
			Destroy(portalInstance2);
			
			portalInstance1 = (GameObject) Instantiate(portalPrefab1, hitInfoSingle.point + (.15f *hitInfoSingle.normal), Quaternion.identity);
			portalInstance2 =
				(GameObject)Instantiate(portalPrefab1, ((RaycastHit)goodExitSpot).point, Quaternion.LookRotation(((RaycastHit)goodExitSpot).normal));

			Portal portal1= portalInstance1.GetComponent<Portal>();
			Portal portal2 = portalInstance2.GetComponent<Portal>();
			portal1.remoteDestination = portal2.localDestination;
			portal2.remoteDestination = portal1.localDestination;
			//portalInstanceEntry1.transform.position = hitInfoSingle.point;
			//portalInstanceEntry1 = portalInstance.transform.GetChild(0).gameObject;
			Vector3 lookatPoint = hitInfoSingle.normal;//(hitInfoSingle.point + hitInfoSingle.normal - portalInstanceEntry1.transform.position).normalized;
			Quaternion lookRotation = Quaternion.LookRotation(lookatPoint);

			portalInstance1.transform.rotation= lookRotation;
			
			//portalInstanceEntry1.transform.localRotation.SetLookRotation(hitInfo[0].point + hitInfo[0].normal);
			//portalInstanceEntry1.transform.LookAt(hitInfo[0].point + hitInfo[0].normal);
			
		   // portalInstanceEntry2 = portalInstance.transform.GetChild(1).gameObject;
			//portalInstanceEntry2.transform.localRotation.SetLookRotation(hitInfoSingle.point + hitInfoSingle.normal);

			pointInfo = "hitInfoSingle.point: " + hitInfoSingle.point.ToString() + "\n" +
						"hitInfoSingle.normal: " + hitInfoSingle.normal.ToString();
			//Destroy(portalExit);
			//Destroy(portalEntry);


		}
		//portalInstanceEntry1.transform.Rotate(Vector3.up,15.0f * Time.deltaTime);
	}

	private void DrawDebugRays()
	{

		foreach (var debugRay in debugRays)
		{
			Debug.DrawRay(debugRay.origin,debugRay.direction, Color.green,30);
		}
	}

	private RaycastHit? ValidPortalLocation(RaycastHit[] hitInfo, Vector3 direction)
	{
		if (hitInfo.Length <= 0) return null;
		Vector3 tempOrigin = hitInfo[0].point + 40.0f*Vector3.up;
		debugRays.Clear();
		//try to ensure that the exit portal has a floor
	    Vector3 randomPoint = Random.insideUnitSphere;
        Color colorFromPoint = new Color(randomPoint.x, randomPoint.y, randomPoint.z);
		for (int i = 1; i < hitInfo.Count(); i++)
		{
			Vector3 testPoint = hitInfo[i].point + direction;
		    GameObject tempHitToken = (GameObject) Instantiate(debugHitToken, hitInfo[i].point, Quaternion.identity);
            tempHitToken.renderer.material.SetColor("_Color", colorFromPoint);
			debugRays.Add(new Ray(new Vector3(0,40,0),hitInfo[i].point));
			if (Physics.Raycast(testPoint, Vector3.down, 3)) return hitInfo[i];
		}
		return null;
	}

	void OnGUI()
	{
		if (hitInfo == null) return;
		string ladderHits = "";
		
		foreach (RaycastHit eachHit in hitInfo)
		{
			ladderHits += "Collider: " + eachHit.collider.name + " Distance: " + eachHit.distance.ToString() + "\n";	        
		}

		string rays = "";
		foreach (Ray ray in debugRays)
		{
			rays += "Origin: " + ray.origin.ToString() + " Direction: " + ray.direction.ToString() + "\n";
		}
		GUIContent ladderMessage = new GUIContent(ladderHits);        
		var textDimensions = GUI.skin.label.CalcSize(ladderMessage);
		GUI.Label(new Rect(Screen.width- textDimensions.x, 0,textDimensions.x,textDimensions.y), ladderHits);

		GUIContent portalInfo = new GUIContent(pointInfo);
		textDimensions = GUI.skin.label.CalcSize(portalInfo);
		GUI.Label(new Rect(Screen.width - textDimensions.x,200,textDimensions.x,textDimensions.y), portalInfo );

		GUIContent rayInfo = new GUIContent(rays);
		textDimensions = GUI.skin.label.CalcSize(rayInfo);
		GUI.Label(new Rect(Screen.width - textDimensions.x, 400, textDimensions.x, textDimensions.y), rayInfo);
	}
}
