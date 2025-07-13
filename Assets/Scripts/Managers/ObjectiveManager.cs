using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectiveManager : MonoBehaviour
{
    [System.Serializable]
    public class Objective
    {
        public string description;
        public bool isCompleted;
    }

    public Text objectiveTextUI;

    private Queue<Objective> objectiveQueue = new Queue<Objective>();
    private Objective currentObjective;

    void Start()
    {
        AddObjective("Find the Room Key");
        AddObjective("Unlock the Room Door");
        AddObjective("Find the Main Gate Key");
        AddObjective("Escape the House");

        ShowNextObjective();
    }

    public void AddObjective(string description)
    {
        objectiveQueue.Enqueue(new Objective { description = description, isCompleted = false });
    }

    public void CompleteCurrentObjective()
    {
        if (currentObjective != null)
        {
            currentObjective.isCompleted = true;
            ShowNextObjective();
        }
    }

    private void ShowNextObjective()
    {
        if (objectiveQueue.Count > 0)
        {
            currentObjective = objectiveQueue.Dequeue();
            UpdateUI(currentObjective.description);
        }
        else
        {
            currentObjective = null;
            UpdateUI("All objectives completed!");
        }
    }

    private void UpdateUI(string message)
    {
        if (objectiveTextUI != null)
        {
            objectiveTextUI.text = "Task: " +  message;
        }
    }

    public string GetCurrentObjective()
    {
        return currentObjective != null ? currentObjective.description : null;
    }
}
