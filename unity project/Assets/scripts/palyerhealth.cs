using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class palyerhealth : MonoBehaviour {
    public int playerHealth;
    public int damage;
    public string test;
    public Text renderdHealth;
    public GameObject Healthpanel;
    public GameObject gameOver;
    
    
	void Start () {
    }
	
	// Update is called once per frame
	void Update () {
        print(playerHealth);     
       
        renderdHealth.text = playerHealth.ToString();

        if (playerHealth < 0)
        {
            Debug.Log("End Game");
            Healthpanel.SetActive(false);
            gameOver.SetActive(true);
        }

    }

    public void OnCollisionEnter(Collision hit)
    {
        if (hit.collider.tag=="enemy")
        {
             
             playerHealth -=damage;
            
        }
    }
}
