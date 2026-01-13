using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
public class AgentAI : MonoBehaviour
{
    private NavMeshAgent agent;
    public Transform pointA, pointB;
    public bool destinationReached;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        //makes the agent go to the target destination (Vector3)
        agent.SetDestination(pointA.position);
   
        destinationReached = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            //checks what is the velocity of the agent
            if (agent.velocity.sqrMagnitude > 0)
            {
                //checks if agent has no path
                if (!agent.hasPath)
                {
                    //check if ai has next destination
                    if (!agent.pathPending)
                    {
                        destinationReached = !destinationReached;

                        if (destinationReached)
                            agent.SetDestination(pointB.position);
                        else
                            agent.SetDestination(pointA.position);
                        

                    }
                    
                }
                
            }
            
        }
    }
}
