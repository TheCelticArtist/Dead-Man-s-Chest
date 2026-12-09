using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Main menu: New Game, Continue, Load Game, Options, Credits, Quit.
// Only one panel is visible at a time. The buttons call the public methods from their OnClick.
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

    [Header("Main Panel")]
    [SerializeField] private Button continueButton;

    [Header("Slots Panel")]
    [SerializeField] private TMP_Text slotsTitle;
    [Tooltip("The 3 slot buttons, in order")]
    [SerializeField] private Button[] slotButtons;
    [Tooltip("The texts of the 3 slot buttons, in the same order")]
    [SerializeField] private TMP_Text[] slotLabels;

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
    private Vector2 creditsStartPosition;
    private GameObject currentPanel;

    void Start()
    {
        // In the menu the mouse cursor must be visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Each slot button calls SelectSlot with its number (1, 2, 3)
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slot = i + 1;
            slotButtons[i].onClick.AddListener(() => SelectSlot(slot));
        }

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
        slotsTitle.text = title;

        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slot = i + 1;
            slotLabels[i].text = SaveSystem.Describe(slot);

            // When loading, the empty slots can't be clicked
            slotButtons[i].interactable = choosingNewGameSlot || SaveSystem.HasSave(slot);
        }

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

        continueButton.interactable = SaveSystem.CanContinue;

        currentPanel = panel;
        MenuSelection.SelectFirst(panel);
    }
}
