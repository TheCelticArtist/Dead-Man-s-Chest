using UnityEngine;

// The spyglass object (needs a Collider). When the player interacts with it,
// the SpyglassTask that is running puts it in his hand. Outside that task it does nothing.
public class Spyglass : MonoBehaviour, Interactable, TaskRelevant
{
    // Needed only while the SpyglassTask is running
    public bool IsNeededNow => SpyglassTask.Current != null;

    public void interact()
    {
        if (SpyglassTask.Current != null)
            SpyglassTask.Current.PickUp(this);
    }
}
