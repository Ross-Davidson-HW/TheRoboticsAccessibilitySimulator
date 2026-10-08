using PDSim.Simulation;
using UnityEngine;
using PDSim.PlanningModel;

// Test script to attempt swpaping plans.

public class PlanSwapper : MonoBehaviour
{
    [SerializeField] private GameObject simManager;
    [SerializeField] private PdSimInstance replacementPlan;
    PdSimManager manager;
    bool entered = false;

    void Awake()
    {
        Debug.Log("Active");
        manager = simManager.GetComponent<PdSimManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entered");
        if (other.CompareTag("robot") && !entered)
        {            
            manager.problemInstance = replacementPlan;
            manager.enabled = false;
            manager.enabled = true;
            entered = true;
            

        }
    }
}
