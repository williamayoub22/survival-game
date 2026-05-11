using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fpscon : MonoBehaviour {

    //gravity and jump
    Vector3 moveVector;

    //look and move
    public float speed = 200f;
    private CharacterController player;
    public float sens = 10f;
    float moveFB;
    float moveLR;
    float rotx;
    float roty;
    public GameObject eyes;


    void Start () {
        player = GetComponent<CharacterController>();
	}
	
	void Update () {

        //gravity and jump


        moveVector = Vector3.zero;
        if (player.isGrounded == false)
        {
            moveVector += Physics.gravity;
        }

        player.Move(moveVector * Time.deltaTime);

        //look and move
        moveFB = Input.GetAxis("Vertical") * speed;
        moveLR = Input.GetAxis("Horizontal") * speed;

        rotx = Input.GetAxis("Mouse X") * sens;
        roty = Input.GetAxis("Mouse Y") * sens;
        transform.Rotate(0, rotx * Time.deltaTime, 0);
        eyes.transform.Rotate(-roty * Time.deltaTime,0,0);

        Vector3 movement = new Vector3(moveLR, 0,moveFB);
        movement = transform.rotation * movement;
        player.Move(movement * Time.deltaTime);
	}
}
