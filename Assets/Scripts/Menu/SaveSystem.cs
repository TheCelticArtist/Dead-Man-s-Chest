using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

// Save slots in PlayerPrefs: each slot remembers the scene and the task the player reached.
// The GameManager saves by itself at the start of the scene and every time a task is completed.
public static class SaveSystem
{
    public const int SlotCount = 3;

    private const string DateFormat = "dd/MM/yyyy HH:mm";
    private const string LastSlotKey = "save_last";

    // Called every time the saves change (saved or deleted). FogMenu listens to it.
    public static event Action Changed;

    // Slot of the game in progress, and the task the GameManager has to start from
    public static int CurrentSlot { get; private set; } = 1;
    public static int TaskToLoad { get; private set; }

    // Last slot that was saved (0 = none)
    public static int LastSlot => PlayerPrefs.GetInt(LastSlotKey, 0);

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

    public static bool HasAnySave()
    {
        for (int slot = 1; slot <= SlotCount; slot++)
        {
            if (HasSave(slot))
                return true;
        }

        return false;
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
        PlayerPrefs.SetString(Key(CurrentSlot, "date"), DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture));
        PlayerPrefs.SetInt(LastSlotKey, CurrentSlot);
        PlayerPrefs.Save();

        Changed?.Invoke();
    }

    // Deletes one slot. If it was the one used by Continue, Continue moves to the most recent slot left.
    public static void DeleteSlot(int slot)
    {
        DeleteSlotKeys(slot);

        if (LastSlot == slot)
            PlayerPrefs.SetInt(LastSlotKey, MostRecentSlot());

        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    // Deletes every slot
    public static void DeleteAll()
    {
        for (int slot = 1; slot <= SlotCount; slot++)
            DeleteSlotKeys(slot);

        PlayerPrefs.DeleteKey(LastSlotKey);
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    private static void DeleteSlotKeys(int slot)
    {
        PlayerPrefs.DeleteKey(Key(slot, "scene"));
        PlayerPrefs.DeleteKey(Key(slot, "task"));
        PlayerPrefs.DeleteKey(Key(slot, "taskCount"));
        PlayerPrefs.DeleteKey(Key(slot, "date"));
    }

    // The slot saved most recently (0 = no saves left)
    private static int MostRecentSlot()
    {
        int best = 0;
        DateTime bestDate = DateTime.MinValue;

        for (int slot = 1; slot <= SlotCount; slot++)
        {
            if (!HasSave(slot))
                continue;

            DateTime.TryParseExact(PlayerPrefs.GetString(Key(slot, "date")), DateFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date);

            if (best == 0 || date > bestDate)
            {
                best = slot;
                bestDate = date;
            }
        }

        return best;
    }

    private static string Key(int slot, string field)
    {
        return "save" + slot + "_" + field;
    }
}
