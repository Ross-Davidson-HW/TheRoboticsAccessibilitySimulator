using UnityEngine;
using PDSim.Simulation;

// a simple test script to see if we can adjust the values of a plan instance
public class PdSimMeasurementTest : MonoBehaviour
{
    public PdSimInstance instance;
    [SerializeField] GameObject left, right, top, bottom;
    float width, length, gradiant;
    string spaceName;

    private void Start()
    {
        width = Vector3.Distance(left.transform.position, right.transform.position);
        length = Vector3.Distance(top.transform.position, bottom.transform.position);
        spaceName = transform.parent.name;

        SetSpaceDimensions(spaceName, width, length);
    }

    public void SetSpaceDimensions(string spaceName, float width, float length)
    {
        if (instance == null)
        {
            Debug.LogError("PdSimInstance has not been assigned.");
            return;
        }

        foreach (var objName in instance.objects)
        {
            if (objName.name == "space")
            {
                objName.name = transform.parent.name;
            }
        }

        foreach (var assignment in instance.init)
        {
            if (assignment.fluentName == "space-width" && assignment.parameters.Count == 1 && assignment.parameters[0] == spaceName)
            {
                assignment.value.valueSymbol = width.ToString();

                Debug.Log(
                    $"Updated space-width({spaceName}) to {width}"
                );

               
            } else if (assignment.fluentName == "space-length" && assignment.parameters.Count == 1 && assignment.parameters[0] == spaceName)
            {
                assignment.value.valueSymbol = length.ToString();

                Debug.Log(
                    $"Updated space-length({spaceName}) to {length}"
                );
            }
        }

        //Debug.LogWarning(
        //    $"Could not find space-width({spaceName}) in PdSimInstance."
        //);
    }
}