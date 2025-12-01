using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    GameObject player;
    Vector3 targetDirection;
    public float dot;
    public float sidesDot;
    float dotFOV;
    float range;

    public bool suspicion;
    bool suspiciousCheck;
    bool cooldown;
    
    LayerMask playerMask;
    RaycastHit hit;

    void Start()
    {
        playerMask = LayerMask.GetMask("Player");
        suspicion = false;
        suspiciousCheck = false;
        cooldown = false;
        player = GameObject.FindGameObjectWithTag("Player");

        range = 10f;
        dotFOV = 0.75f;
    }

    
    void Update()
    {
        targetDirection = Vector3.Normalize(player.transform.position - transform.position);

        dot = Vector3.Dot(transform.forward, targetDirection);
        
        //solely used for GameManager. only for determining whether Player is left or right from the enemy.
        sidesDot = Vector3.Dot(transform.right, targetDirection);

        //Debug.Log(dot);
        //Debug.Log(player.transform.position);

        if (dot > dotFOV && !Physics.Raycast(transform.position, player.transform.position, out hit, Vector3.Distance(transform.position, player.transform.position), ~playerMask))
        {
            suspicion = true;
            //Debug.Log("I see you.");
        }

        if(suspiciousCheck && dot > dotFOV && !Physics.Raycast(transform.position, player.transform.position, out hit, Vector3.Distance(transform.position, player.transform.position), ~playerMask))
        {
            StopAllCoroutines();
            suspiciousCheck = false;
            cooldown = false;
            //Debug.Log("I can still see you.");
        }
    }

    private void FixedUpdate()
    {
        if (!suspicion)
            transform.Rotate(new Vector3(0, 0.5f, 0));
        else
        {
            if ((dot < dotFOV || Physics.Raycast(transform.position, player.transform.position, out hit, Vector3.Distance(transform.position, player.transform.position), ~playerMask)) && !cooldown)
            {
                StartCoroutine("Wait");
                //Debug.Log("Where'd you go...");
                cooldown = true;
            }
            else if(!cooldown)
                transform.LookAt(player.transform.position);
        }
    }

    IEnumerator Wait()
    {
        suspiciousCheck = true;

        yield return new WaitForSeconds(3);

        if (dot < dotFOV || Physics.Raycast(transform.position, player.transform.position, out hit, Vector3.Distance(transform.position, player.transform.position), ~playerMask))
        {
            //Debug.Log("Must have been the wind...");
            suspicion = false;
            cooldown = false;
        }
    }
}
