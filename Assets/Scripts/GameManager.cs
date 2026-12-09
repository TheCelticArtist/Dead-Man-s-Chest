using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Task[] tasks;

    private int taskIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Hide the mouse cursor and lock it in the center of the screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        foreach (Task task in tasks)
        {
            task.OnComplete.AddListener(NextTask);
        }

        // Start from the task saved in the slot (0 for a new game) and save right away
        taskIndex = SaveSystem.TaskToLoad;
        SaveSystem.Save(taskIndex, tasks.Length);

        if (taskIndex < tasks.Length)
            tasks[taskIndex].Begin();
    }

    private void NextTask()
    {
        taskIndex++;
        SaveSystem.Save(taskIndex, tasks.Length);

        if (taskIndex < tasks.Length)
            tasks[taskIndex].Begin();
        else
            Debug.Log("All tasks completed");
    }
}
