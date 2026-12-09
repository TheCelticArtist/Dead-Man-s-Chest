using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// MainMenu adds this by itself to every Scroll View of the menu.
// When you move with the arrows (or the gamepad) to an item outside the visible area,
// the list scrolls just enough to show it.
[RequireComponent(typeof(ScrollRect))]
public class ScrollToSelected : MonoBehaviour
{
    private ScrollRect scrollRect;
    private GameObject lastSelected;
    private readonly Vector3[] corners = new Vector3[4];

    void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
    }

    void LateUpdate()
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;

        // Only when the selection changes, so the mouse wheel keeps working
        if (selected == lastSelected)
            return;

        lastSelected = selected;

        if (selected == null || !selected.transform.IsChildOf(scrollRect.content))
            return;

        // The row that contains the selected item (direct child of Content)
        Transform row = selected.transform;
        while (row.parent != scrollRect.content)
        {
            row = row.parent;

            // The selected item is inside an open dropdown list: this list must stay still
            if (row.GetComponent<TMP_Dropdown>() != null)
                return;
        }

        RectTransform viewport = scrollRect.viewport != null ? scrollRect.viewport : (RectTransform)transform;

        // Top and bottom of the row only (not of its children, like an open dropdown list)
        ((RectTransform)row).GetWorldCorners(corners);
        float rowBottom = viewport.InverseTransformPoint(corners[0]).y;
        float rowTop = viewport.InverseTransformPoint(corners[1]).y;

        float offset = 0f;

        if (rowTop > viewport.rect.yMax)            // the row is above the visible area
            offset = rowTop - viewport.rect.yMax;
        else if (rowBottom < viewport.rect.yMin)    // the row is below the visible area
            offset = rowBottom - viewport.rect.yMin;

        if (offset != 0f)
        {
            scrollRect.velocity = Vector2.zero;
            scrollRect.content.anchoredPosition -= new Vector2(0f, offset);
        }
    }
}
