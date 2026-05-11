using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WEPONFOLLOW : MonoBehaviour {

    public Transform player;
    public Vector3 wepoPosition;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
        transform.position = player.position + wepoPosition;
	}
}
