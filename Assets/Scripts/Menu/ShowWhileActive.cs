using UnityEngine;

// Shows some objects only while another object is active.
// Used for the team logo of the main menu credits: it lives on its own Screen Space - Overlay canvas,
// so the retro effect doesn't cover it, and it must appear only while the Credits panel is open.
public class ShowWhileActive : MonoBehaviour
{
    [Tooltip("The object to follow (e.g. CreditsPanel)")]
    [SerializeField] private GameObject target;

    [Tooltip("Objects shown only while Target is active (e.g. TeamLogo)")]
    [SerializeField] private GameObject[] objects;

    // LateUpdate: runs after the menu has opened or closed its panels, before the frame is drawn
    void LateUpdate()
    {
        bool show = target != null && target.activeInHierarchy;

        foreach (GameObject obj in objects)
        {
            if (obj != null && obj.activeSelf != show)
                obj.SetActive(show);
        }
    }
}
