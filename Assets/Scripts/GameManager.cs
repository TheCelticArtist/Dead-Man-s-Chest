using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Starts the tasks one after another, in the order of the list, and saves after each one.
// When the last task is complete, it shows the end credits (if set) and then loads the End Scene.
public class GameManager : MonoBehaviour
{
    [SerializeField] private Task[] tasks;

    [Tooltip("The player, moved to the task's Load Point when a save is loaded")]
    [SerializeField] private FirstPersonController player;

    [Tooltip("Scene loaded when the last task is complete")]
    [SerializeField] private string endScene = "MainMenu";

    [Tooltip("End credits shown after the last task, before the End Scene (empty = load the End Scene at once)")]
    [SerializeField] private EndCredits endCredits;

    [Tooltip("Only for tests in the Editor: start from this task (0 = first). -1 = use the save")]
    [SerializeField] private int testStartTask = -1;

    private int taskIndex;
    private int startIndex;

    private static GameManager instance;

    // True if the game started from a task that comes after this one (e.g. a save loaded later in the day).
    // Objects use it in their Start to show what that task already changed (e.g. the sails are closed).
    public static bool StartedAfter(Task task)
    {
        if (instance == null || task == null)
            return false;

        int index = Array.IndexOf(instance.tasks, task);
        return index >= 0 && instance.startIndex > index;
    }

    // The task we start from is decided in Awake, so every other script knows it in its Start
    void Awake()
    {
        instance = this;

        // Start from the task saved in the slot (0 for a new game). A finished game starts again.
        taskIndex = SaveSystem.TaskToLoad;

        // Test field: works only inside the Unity Editor, never in the built game
        if (Application.isEditor && testStartTask >= 0)
            taskIndex = testStartTask;

        if (taskIndex >= tasks.Length)
            taskIndex = 0;

        startIndex = taskIndex;
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    void Start()
    {
        // Hide the mouse cursor and lock it in the center of the screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // A cutscene or the spyglass of a previous game may have left the player locked or zoomed
        FirstPersonController.Locked = false;
        FirstPersonController.ZoomFactor = 1f;

        foreach (Task task in tasks)
            task.OnComplete.AddListener(NextTask);

        SaveSystem.Save(taskIndex, tasks.Length);

        // Time of day and position of the player for the task we start from
        DayCycle.Set(HourAt(taskIndex));

        if (tasks[taskIndex].loadPoint != null)
            player.MoveTo(tasks[taskIndex].loadPoint);

        tasks[taskIndex].StartTask();
    }

    private void NextTask()
    {
        taskIndex++;
        SaveSystem.Save(taskIndex, tasks.Length);

        if (taskIndex < tasks.Length)
            tasks[taskIndex].StartTask();
        else
            EndGame();
    }

    private void EndGame()
    {
        if (endCredits != null)
            endCredits.Play(LoadEndScene);
        else
            LoadEndScene();
    }

    private void LoadEndScene()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(endScene);
    }

    // The hour of the last task (up to this one) that sets an hour
    private float HourAt(int index)
    {
        for (int i = index; i >= 0; i--)
        {
            if (tasks[i].hour >= 0f)
                return tasks[i].hour;
        }

        return DayCycle.FirstHour;
    }
}
