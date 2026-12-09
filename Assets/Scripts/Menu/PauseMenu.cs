using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Pause menu of the game scene: Esc (or Start on the gamepad) opens and closes it.
// Inside Options and Key Bindings, Esc works as "back".
// The buttons call the public methods from their OnClick.
public class PauseMenu : MonoBehaviour
{
    // True while the game is paused (FirstPersonController and PlayerInteractor read it)
    public static bool IsPaused { get; private set; }

    [Tooltip("Scene loaded by the Main Menu button. It must be in the Build Profiles scene list.")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    [Header("Panels")]
    [Tooltip("Object that contains the dark background and all the pause panels")]
    [SerializeField] private GameObject pauseRoot;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject keyBindingsPanel;

    [Header("Selection")]
    [Tooltip("Color of the texts next to the selected control (Label and value of the option rows)")]
    [SerializeField] private Color highlightColor = new Color(1f, 0.8f, 0.3f);
    [Tooltip("Background color of the selected button, slider handle, toggle box, dropdown")]
    [SerializeField] private Color selectedButtonColor = new Color(1f, 0.8f, 0.3f);
    [Tooltip("Color of the texts inside the selected button (must be readable on the color above)")]
    [SerializeField] private Color selectedButtonTextColor = new Color(0.1f, 0.1f, 0.1f);

    private GameObject currentPanel;

    void Start()
    {
        IsPaused = false;
        MenuSelection.Setup(pauseRoot.transform, highlightColor, selectedButtonColor, selectedButtonTextColor);
        pauseRoot.SetActive(false);
    }

    void OnDestroy()
    {
        // Leaving the scene never leaves the game frozen
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void Update()
    {
        // Esc / Start: pause, or go back one page (not while choosing a new key)
        if (BackPressed() && !RebindButton.IsBusy)
        {
            if (!IsPaused)
                Pause();
            else if (currentPanel == keyBindingsPanel)
                BackToOptions();
            else if (currentPanel == optionsPanel)
                BackToPause();
            else
                Resume();
        }

        // If nothing is selected (e.g. a click on an empty area), select the first item again
        if (IsPaused && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
            MenuSelection.SelectFirst(currentPanel);
    }

    // ---------- Buttons ----------

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;            // physics and everything that uses Time.deltaTime stop
        AudioListener.pause = true;     // game sounds stop

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        pauseRoot.SetActive(true);
        ShowPanel(pausePanel);
    }

    public void Resume()
    {
        GameSettings.Save();

        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        pauseRoot.SetActive(false);
        currentPanel = null;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    public void Options()
    {
        ShowPanel(optionsPanel);
    }

    public void KeyBindings()
    {
        ShowPanel(keyBindingsPanel);
    }

    // Back button of the keys page
    public void BackToOptions()
    {
        GameSettings.Save();
        ShowPanel(optionsPanel);
    }

    // Back button of the options page
    public void BackToPause()
    {
        GameSettings.Save();
        ShowPanel(pausePanel);
    }

    // Defaults button of the options page
    public void ResetSettings()
    {
        GameSettings.ResetToDefaults();
    }

    // The game is saved at every completed task: here you go back to the last one
    public void GoToMainMenu()
    {
        GameSettings.Save();

        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(mainMenuScene);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Internals ----------

    private bool BackPressed()
    {
        bool keyboard = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool gamepad = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
        return keyboard || gamepad;
    }

    private void ShowPanel(GameObject panel)
    {
        pausePanel.SetActive(panel == pausePanel);
        optionsPanel.SetActive(panel == optionsPanel);
        keyBindingsPanel.SetActive(panel == keyBindingsPanel);

        currentPanel = panel;
        MenuSelection.SelectFirst(panel);
    }
}
