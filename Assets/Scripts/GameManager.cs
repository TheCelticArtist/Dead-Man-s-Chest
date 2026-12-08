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

        taskIndex = 0;

        // Start the first task
        if (tasks.Length > 0)
            tasks[taskIndex].Begin();
    }

    private void NextTask()
    {
        taskIndex++;

        if (taskIndex < tasks.Length)
            tasks[taskIndex].Begin();
        else
            Debug.Log("All tasks completed");
    }
}