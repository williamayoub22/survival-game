using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyMovment : MonoBehaviour {

    public Transform player;
    public Transform[] patrolPoints;
    public int nowPoint;
    public float moveSpeed;
	void Start () {
        transform.position = patrolPoints[0].position;
        nowPoint = 0;
	}
	
	// Update is called once per frame
	void Update () {
        transform.LookAt(player);

        if (transform.position == patrolPoints[nowPoint].position)
        {
            nowPoint++;
        }

        if (nowPoint >= patrolPoints.Length)
        {
            nowPoint = 0;
        }

        transform.position = Vector3.MoveTowards(transform.position , patrolPoints[nowPoint].position, moveSpeed* Time.deltaTime);
	}
}
