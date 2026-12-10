using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Save slots in PlayerPrefs: each slot remembers the scene and the task the player reached.
// The GameManager saves by itself at the start of the scene and every time a task is completed.
public static class SaveSystem
{
    public const int SlotCount = 3;

    // Slot of the game in progress, and the task the GameManager has to start from
    public static int CurrentSlot { get; private set; } = 1;
    public static int TaskToLoad { get; private set; }

    // Last slot that was saved (0 = none yet)
    public static int LastSlot => PlayerPrefs.GetInt("save_last", 0);

    public static bool CanContinue => LastSlot > 0 && HasSave(LastSlot);

    // How far the last saved game got: 0 = start (or no save at all), 1 = completed
    public static float Progress
    {
        get
        {
            if (!CanContinue)
                return 0f;

            int taskCount = PlayerPrefs.GetInt(Key(LastSlot, "taskCount"));
            if (taskCount <= 0)
                return 0f;

            int task = PlayerPrefs.GetInt(Key(LastSlot, "task"));
            return Mathf.Clamp01((float)task / taskCount);
        }
    }

    public static bool HasSave(int slot)
    {
        return PlayerPrefs.HasKey(Key(slot, "scene"));
    }

    // Text shown on the slot buttons, e.g. "SLOT 1 - TASK 2/3 - 09/12/2026 16:30"
    public static string Describe(int slot)
    {
        if (!HasSave(slot))
            return "SLOT " + slot + " - EMPTY";

        int task = PlayerPrefs.GetInt(Key(slot, "task"));
        int taskCount = PlayerPrefs.GetInt(Key(slot, "taskCount"));
        string progress = task >= taskCount ? "COMPLETED" : "TASK " + (task + 1) + "/" + taskCount;

        return "SLOT " + slot + " - " + progress + " - " + PlayerPrefs.GetString(Key(slot, "date"));
    }

    public static void NewGame(int slot, string firstScene)
    {
        CurrentSlot = slot;
        TaskToLoad = 0;
        SceneManager.LoadScene(firstScene);
    }

    public static void Load(int slot)
    {
        if (!HasSave(slot))
            return;

        CurrentSlot = slot;
        TaskToLoad = PlayerPrefs.GetInt(Key(slot, "task"));
        SceneManager.LoadScene(PlayerPrefs.GetString(Key(slot, "scene")));
    }

    // Called by the GameManager: saves the current scene and task in the current slot
    public static void Save(int taskIndex, int taskCount)
    {
        PlayerPrefs.SetString(Key(CurrentSlot, "scene"), SceneManager.GetActiveScene().name);
        PlayerPrefs.SetInt(Key(CurrentSlot, "task"), taskIndex);
        PlayerPrefs.SetInt(Key(CurrentSlot, "taskCount"), taskCount);
        PlayerPrefs.SetString(Key(CurrentSlot, "date"), DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
        PlayerPrefs.SetInt("save_last", CurrentSlot);
        PlayerPrefs.Save();
    }

    private static string Key(int slot, string field)
    {
        return "save" + slot + "_" + field;
    }
}
