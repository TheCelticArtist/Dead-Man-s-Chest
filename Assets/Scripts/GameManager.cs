using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Task[] tasks;

    private int taskIndex;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        taskIndex = 0;

        foreach (Task task in tasks)
        {
            task.OnComplete.AddListener(NextTask);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void NextTask()
    {
        if (taskIndex < tasks.Length)
        {
            taskIndex++;
            
        }
    }
}
