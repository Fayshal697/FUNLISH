using UnityEngine;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class Objective
{
    public string description;
    public bool isCompleted;
}

public class ObjectiveManager : MonoBehaviour
{
    [Header("Daftar Objektif")]
    public List<Objective> objectives = new List<Objective>();

    [Header("Transform Target Tiap Objektif (untuk Minimap)")]
    public List<Transform> objectiveTargets = new List<Transform>();

    [Header("Referensi UI & Minimap")]
    public TextMeshProUGUI objectivesText;
    public MinimapManager minimapManager;

    private void Start()
    {
        UpdateUI();

        // Daftarkan semua objective ke minimap di awal
        if (minimapManager != null)
        {
            for (int i = 0; i < objectiveTargets.Count; i++)
            {
                if (objectiveTargets[i] != null)
                    minimapManager.RegisterTarget(objectiveTargets[i]);
            }
        }
        else
        {
            Debug.LogWarning("[ObjectiveManager] MinimapManager belum di-assign di Inspector!");
        }
    }

    public void CompleteObjective(int index)
    {
        if (index < 0 || index >= objectives.Count)
        {
            Debug.LogWarning($"[ObjectiveManager] Index objektif {index} tidak valid!");
            return;
        }

        Objective obj = objectives[index];

        if (!obj.isCompleted)
        {
            obj.isCompleted = true;
            Debug.Log($"[ObjectiveManager] Objektif {index} ({obj.description}) selesai!");

            // Hapus icon dari minimap (jika sudah selesai)
            if (minimapManager != null && objectiveTargets.Count > index && objectiveTargets[index] != null)
                minimapManager.RemoveTarget(objectiveTargets[index]);

            // Beri tahu GameManager (jika ada)
            if (GameManager.Instance != null)
                GameManager.Instance.ObjectCompleted();
        }

        UpdateUI();
    }

    public void UpdateUI()
    {
        if (objectivesText == null)
        {
            Debug.LogError("[ObjectiveManager] TextMeshProUGUI belum di-assign!");
            return;
        }

        objectivesText.text = "";
        bool allCompleted = true;

        foreach (Objective obj in objectives)
        {
            if (obj.isCompleted)
                objectivesText.text += $"<color=#00FF00> V {obj.description}</color>\n";
            else
            {
                objectivesText.text += $"<color=#FFFFFF> X {obj.description}</color>\n";
                allCompleted = false;
            }
        }

        if (allCompleted)
        {
            objectivesText.text += "\n<b>All objectives completed!</b>\nSearch the white particles.";
        }
    }
}
