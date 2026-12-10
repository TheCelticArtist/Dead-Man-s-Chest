using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Main menu: New Game, Continue, Load Game, Options, Credits, Quit.
// Only one panel is visible at a time. The main buttons call the public methods from their OnClick;
// the slot, delete and confirm buttons are connected by this script.
// Keyboard / gamepad: every time a panel opens, its first item is selected, and the arrows move between items.
public class MainMenu : MonoBehaviour
{
    [Tooltip("Scene started by New Game. It must be in the Build Profiles scene list.")]
    [SerializeField] private string firstScene = "CharacterControllerTest";

    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject slotsPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject keyBindingsPanel;
    [SerializeField] private GameObject creditsPanel;
    [Tooltip("Page that asks \"Delete...?\" with the YES and NO buttons")]
    [SerializeField] private GameObject confirmPanel;

    [Header("Main Panel")]
    [SerializeField] private Button continueButton;

    [Header("Slots Panel")]
    [SerializeField] private TMP_Text slotsTitle;
    [Tooltip("The 3 slot buttons, in order")]
    [SerializeField] private Button[] slotButtons;
    [Tooltip("The texts of the 3 slot buttons, in the same order")]
    [SerializeField] private TMP_Text[] slotLabels;
    [Tooltip("The 3 DELETE buttons next to the slots, in the same order")]
    [SerializeField] private Button[] deleteButtons;
    [SerializeField] private Button deleteAllButton;

    [Header("Confirm Panel")]
    [SerializeField] private TMP_Text confirmText;
    [SerializeField] private Button confirmYesButton;
    [SerializeField] private Button confirmNoButton;

    [Header("Credits Panel")]
    [Tooltip("Text that scrolls up while the credits are open (optional)")]
    [SerializeField] private RectTransform creditsText;
    [SerializeField] private float creditsSpeed = 60f;

    [Header("Selection")]
    [Tooltip("Color of the texts next to the selected control (Label and value of the option rows)")]
    [SerializeField] private Color highlightColor = new Color(1f, 0.8f, 0.3f);
    [Tooltip("Background color of the selected button, slider handle, toggle box, dropdown")]
    [SerializeField] private Color selectedButtonColor = new Color(1f, 0.8f, 0.3f);
    [Tooltip("Color of the texts inside the selected button (must be readable on the color above)")]
    [SerializeField] private Color selectedButtonTextColor = new Color(0.1f, 0.1f, 0.1f);

    private bool choosingNewGameSlot;
    private string slotsTitleText;
    private int slotToDelete;           // 1..3 = that slot, 0 = all the slots
    private Vector2 creditsStartPosition;
    private GameObject currentPanel;

    void Start()
    {
        // In the menu the mouse cursor must be visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Each slot button and each DELETE button work with their slot number (1, 2, 3)
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slot = i + 1;
            slotButtons[i].onClick.AddListener(() => SelectSlot(slot));

            if (i < deleteButtons.Length)
                deleteButtons[i].onClick.AddListener(() => AskDelete(slot));
        }

        if (deleteAllButton != null)
            deleteAllButton.onClick.AddListener(() => AskDelete(0));

        if (confirmYesButton != null)
            confirmYesButton.onClick.AddListener(ConfirmDelete);

        if (confirmNoButton != null)
            confirmNoButton.onClick.AddListener(CancelDelete);

        if (creditsText != null)
            creditsStartPosition = creditsText.anchoredPosition;

        MenuSelection.Setup(mainPanel.transform.root, highlightColor, selectedButtonColor, selectedButtonTextColor);
        ShowPanel(mainPanel);
    }

    void Update()
    {
        // The credits scroll up while their panel is open
        if (creditsPanel.activeSelf && creditsText != null)
            creditsText.anchoredPosition += Vector2.up * creditsSpeed * Time.deltaTime;

        // If nothing is selected (e.g. a click on an empty area), select the first item again
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null && currentPanel != null)
            MenuSelection.SelectFirst(currentPanel);
    }

    // ---------- Main panel buttons ----------

    public void NewGame()
    {
        choosingNewGameSlot = true;
        OpenSlots("NEW GAME - CHOOSE A SLOT");
    }

    public void Continue()
    {
        SaveSystem.Load(SaveSystem.LastSlot);
    }

    public void LoadGame()
    {
        choosingNewGameSlot = false;
        OpenSlots("LOAD GAME");
    }

    public void Options()
    {
        ShowPanel(optionsPanel);
    }

    public void Credits()
    {
        if (creditsText != null)
            creditsText.anchoredPosition = creditsStartPosition;

        ShowPanel(creditsPanel);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Other panels buttons ----------

    // Back button of the Slots, Options and Credits panels: goes to the main panel
    public void Back()
    {
        GameSettings.Save();
        ShowPanel(mainPanel);
    }

    // Defaults button of the options panel
    public void ResetSettings()
    {
        GameSettings.ResetToDefaults();
    }

    // Key Bindings button of the options panel: opens the keys page
    public void KeyBindings()
    {
        ShowPanel(keyBindingsPanel);
    }

    // Back button of the keys page: goes back to the options
    public void BackToOptions()
    {
        GameSettings.Save();
        ShowPanel(optionsPanel);
    }

    // ---------- Deleting saves ----------

    // Opens the confirm page. slot 1..3 = that slot, 0 = all the slots
    private void AskDelete(int slot)
    {
        slotToDelete = slot;
        confirmText.text = (slot == 0 ? "DELETE ALL THE SAVES?" : "DELETE SLOT " + slot + "?") + "\nIT CAN'T BE UNDONE";

        ShowPanel(confirmPanel);

        // NO is selected first, so a quick Enter doesn't delete anything
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(confirmNoButton.gameObject);
    }

    private void ConfirmDelete()
    {
        if (slotToDelete == 0)
            SaveSystem.DeleteAll();
        else
            SaveSystem.DeleteSlot(slotToDelete);

        OpenSlots(slotsTitleText);
    }

    private void CancelDelete()
    {
        OpenSlots(slotsTitleText);
    }

    // ---------- Internals ----------

    private void SelectSlot(int slot)
    {
        if (choosingNewGameSlot)
            SaveSystem.NewGame(slot, firstScene); // an occupied slot gets overwritten
        else
            SaveSystem.Load(slot);
    }

    private void OpenSlots(string title)
    {
        slotsTitleText = title;
        slotsTitle.text = title;

        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slot = i + 1;
            bool hasSave = SaveSystem.HasSave(slot);

            slotLabels[i].text = SaveSystem.Describe(slot);

            // When loading, the empty slots can't be clicked
            slotButtons[i].interactable = choosingNewGameSlot || hasSave;

            // An empty slot has nothing to delete
            if (i < deleteButtons.Length)
                deleteButtons[i].interactable = hasSave;
        }

        if (deleteAllButton != null)
            deleteAllButton.interactable = SaveSystem.HasAnySave();

        ShowPanel(slotsPanel);
    }

    private void ShowPanel(GameObject panel)
    {
        mainPanel.SetActive(panel == mainPanel);
        slotsPanel.SetActive(panel == slotsPanel);
        optionsPanel.SetActive(panel == optionsPanel);
        creditsPanel.SetActive(panel == creditsPanel);

        if (keyBindingsPanel != null)
            keyBindingsPanel.SetActive(panel == keyBindingsPanel);

        if (confirmPanel != null)
            confirmPanel.SetActive(panel == confirmPanel);

        continueButton.interactable = SaveSystem.CanContinue;

        currentPanel = panel;
        MenuSelection.SelectFirst(panel);
    }
}
