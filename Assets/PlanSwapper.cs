using PDSim.Simulation;
using UnityEngine;
using PDSim.PlanningModel;

public class PlanSwapper : MonoBehaviour
{
    [SerializeField] private GameObject simManager;
    [SerializeField] private PdSimInstance replacementPlan;
    PdSimManager manager;
    bool entered = false;

    void Awake()
    {
        manager = simManager.GetComponent<PdSimManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("robot") && !entered)
        {
            entered = true;
            manager.problemInstance = replacementPlan;   // keep the field in sync (UI, etc.)
            manager.SwapPlan(replacementPlan.plan);      // tells the running loop to switch            
        }
    }
}
