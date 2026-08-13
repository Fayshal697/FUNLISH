using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Progress Settings")]
    public int totalObjects = 3;
    private int completedObjects = 0;

    [Header("Marker & Scene")]
    public GameObject finalQuizMarker;                 // marker tujuan final quiz
    public string quizSceneName = "FinalQuiz_Level3";  // nama scene quiz

    [Header("Reference (Optional)")]
    public ObjectiveManager objectiveManager;          // referensi ke ObjectiveManager (optional tapi direkomendasikan)

    [Header("Minimap Settings")]
    public RectTransform minimapParent;                // assign: Minimap Canvas (tempat icon minimap berada)
    public RectTransform playerIconPrefab;             // prefab icon player (warna biru)
    public RectTransform objectiveIconPrefab;          // prefab icon objective (warna hijau)
    public RectTransform finalQuizIconPrefab;          // prefab icon quiz (warna merah)
    private RectTransform finalQuizIconInstance;

    private Transform player;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // cari ObjectiveManager & Player secara otomatis
        if (objectiveManager == null)
            objectiveManager = FindFirstObjectByType<ObjectiveManager>();

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null)
            Debug.LogWarning("[GameManager] Player belum ditemukan. Pastikan Tag 'Player' sudah di-set.");

        // pastikan marker awalnya nonaktif
        if (finalQuizMarker != null)
            finalQuizMarker.SetActive(false);
        else
            Debug.LogWarning("[GameManager] Final Quiz Marker belum di-assign.");

        // spawn icon quiz tapi sembunyikan dulu
        if (minimapParent != null && finalQuizIconPrefab != null)
        {
            finalQuizIconInstance = Instantiate(finalQuizIconPrefab, minimapParent);
            finalQuizIconInstance.name = "FinalQuizIcon";
            finalQuizIconInstance.gameObject.SetActive(false);
        }

        // buat icon player di minimap (pastikan player ada)
        if (minimapParent != null && playerIconPrefab != null)
        {
            if (player != null)
            {
                var playerIcon = Instantiate(playerIconPrefab, minimapParent);
                playerIcon.name = "PlayerIcon";
                playerIcon.gameObject.AddComponent<MinimapFollower>().Init(player, player);

            }
            else
            {
                Debug.LogWarning("[GameManager] Tidak bisa spawn PlayerIcon karena player == null.");
            }
        }

        // buat icon untuk semua objective yang ada di scene
        if (objectiveIconPrefab != null)
        {
            var objs = FindObjectsByType<InteractiveObject>(FindObjectsSortMode.None);
            foreach (var obj in objs)
            {
                var icon = Instantiate(objectiveIconPrefab, minimapParent);
                icon.name = "ObjectiveIcon_" + obj.name;
                icon.gameObject.AddComponent<MinimapFollower>().Init(obj.transform, player);
            }

            // optional: jika totalObjects ingin otomatis mengikuti jumlah interactive objects
            if (totalObjects <= 0)
            {
                totalObjects = FindObjectsByType<InteractiveObject>(FindObjectsSortMode.None).Length;
                Debug.Log($"[GameManager] totalObjects di-set otomatis ke {totalObjects}");
            }
        }
    }

    public void ObjectCompleted()
    {
        completedObjects++;
        Debug.Log($"[GameManager] Objektif diselesaikan. Total: {completedObjects}/{totalObjects}");

        if (completedObjects >= totalObjects)
        {
            Debug.Log("[GameManager] Semua objektif selesai! Marker akhir muncul.");

            if (finalQuizMarker != null)
                finalQuizMarker.SetActive(true);

            // aktifkan icon merah untuk quiz di minimap
            if (finalQuizIconInstance != null)
            {
                finalQuizIconInstance.gameObject.SetActive(true);
                if (finalQuizMarker != null)
                {
                    var mf = finalQuizIconInstance.gameObject.AddComponent<MinimapFollower>();
                    mf.Init(finalQuizMarker.transform, player);
                }
                else
                {
                    Debug.LogWarning("[GameManager] finalQuizMarker null saat mencoba Init finalQuizIconInstance.");
                }
            }
        }
    }

    private void NotifyObjectiveCompletion()
    {
        Debug.Log("[GameManager] Memberi tahu ObjectiveManager bahwa semua objektif selesai.");
        // contoh tambahan:
        // objectiveManager.ShowFinalMessage("Pergi ke lokasi Quiz Akhir!");
    }

    public void GoToQuiz()
    {
        if (!string.IsNullOrEmpty(quizSceneName))
        {
            Debug.Log($"[GameManager] Pindah ke scene {quizSceneName}");
            SceneManager.LoadScene(quizSceneName);
        }
        else
        {
            Debug.LogError("[GameManager] Nama scene quiz belum diatur!");
        }
    }
}
