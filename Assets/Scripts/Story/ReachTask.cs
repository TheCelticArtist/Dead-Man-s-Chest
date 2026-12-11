using UnityEngine;

// "Go there" task: complete when the player is inside this trigger.
// Put it on a GameObject with a Collider that has Is Trigger on (e.g. a Box Collider past the cabin door).
[RequireComponent(typeof(Collider))]
public class ReachTask : Task
{
    [Tooltip("Text on screen while the task is running")]
    [SerializeField] private string objective = "Go out on deck";

    private bool isActive;

    public override void Begin()
    {
        isActive = true;
        Objective.Show(objective);
    }

    // Called every physics step while something is inside the trigger
    void OnTriggerStay(Collider other)
    {
        if (!isActive || other.GetComponentInParent<FirstPersonController>() == null)
            return;

        isActive = false;
        Objective.Hide();
        Complete();
    }
}
