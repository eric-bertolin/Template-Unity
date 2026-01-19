using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointMover : MonoBehaviour
{
    public Transform waypointParent;
    public float moveSpeed = 2f;
    public float waitTime = 2f;
    public bool loopWaypoints = true;

    private Transform[] waypoints;
    private int currentWaypointIndex;
    private bool isWaiting;
    private Animator animator;
      //ativar isso se o NPC deve ficar virado pra ultima posição que estava
    //private float lastInputX;
    //private float lastInputY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        waypoints = new Transform[waypointParent.childCount];
        for(int i = 0; i < waypointParent.childCount; i++)
        {
            waypoints[i] = waypointParent.GetChild(i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseController.IsGamePaused || isWaiting)
        {
            animator.SetBool("IsWalking", false);
              //ativar isso se o NPC deve ficar virado pra ultima posição que estava
               //animator.SetFloat("LastInputX", lastInputX);
               //animator.SetFloat("LastInputY", lastInputY);
            return;
        }
        MoveToWaypoint();
    }

    void MoveToWaypoint()
    {
        Transform target = waypoints[currentWaypointIndex];
        Vector2 direction = (target.position - transform.position).normalized;
          //ativar isso se o NPC deve ficar virado pra ultima posição que estava
        //if(direction.magnitude > 0f)
        //{
        //    lastInputX = direction.x;
        //    lastInputY = direction.y;
        //}
        transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
        animator.SetFloat("InputX",direction.x);
        animator.SetFloat("InputY",direction.y);
        animator.SetBool("IsWalking", direction.magnitude > 0f);
        if(Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            StartCoroutine(WaitAtWaypoint());
        }
    }

    IEnumerator WaitAtWaypoint()
    {
        isWaiting = true;
        animator.SetBool("IsWalking", false);
        //ativar isso se o NPC deve ficar virado pra ultima posição que estava
        //animator.SetFloat("LastInputX", lastInputX);
        //animator.SetFloat("LastInputY", lastInputY);
        yield return new WaitForSeconds(waitTime);
        currentWaypointIndex = loopWaypoints ? (currentWaypointIndex + 1) % waypoints.Length : Mathf.Min(currentWaypointIndex+ 1, waypoints.Length - 1);
        isWaiting = false;
    }
}
