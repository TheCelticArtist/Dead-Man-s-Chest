using UnityEngine;

// "Use these objects" task (eat, drink, write in the diary, fire the cannons...):
// the player looks at each TaskTarget and presses the interact key.
// When they have all been used, the task is complete.
public class InteractTask : Task
{
    [Tooltip("Objects to use. Each one needs a TaskTarget component and a Collider")]
    [SerializeField] private TaskTarget[] targets;

    [Tooltip("Text on screen. {key} = interact key, {count} = objects left")]
    [SerializeField] private string objective = "Press {key} to use it ({count} left)";

    private int targetsLeft;

    public override void Begin()
    {
        targetsLeft = targets.Length;

        foreach (TaskTarget target in targets)
            target.Activate(this);

        ShowObjective();
    }

    // Called by a TaskTarget when the player uses it
    public void TargetUsed()
    {
        targetsLeft--;

        if (targetsLeft > 0)
        {
            ShowObjective();
            return;
        }

        Objective.Hide();
        Complete();
    }

    private void ShowObjective()
    {
        Objective.Show(objective.Replace("{count}", targetsLeft.ToString()));
    }
}
