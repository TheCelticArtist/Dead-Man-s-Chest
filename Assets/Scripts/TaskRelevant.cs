// Optional, next to Interactable: tells the PlayerInteractor whether the object is part of what
// the player has to do now. When it isn't, the captain says that it's not what he needs.
// Interactables without it always count as needed.
public interface TaskRelevant
{
    bool IsNeededNow { get; }
}
