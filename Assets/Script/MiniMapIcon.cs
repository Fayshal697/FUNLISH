using UnityEngine;

public class MinimapIcon : MonoBehaviour
{
    [Header("Konfigurasi Icon")]
    public RectTransform iconUI;
    public bool isPlayerIcon = false;
    public Transform customTarget;
    public Vector2 offset = Vector2.zero;
    public float mapScale = 2f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (iconUI == null)
            iconUI = GetComponent<RectTransform>();

        if (player == null)
            Debug.LogWarning("[MinimapIcon] Player tidak ditemukan. Pastikan Tag 'Player' diatur.");
    }

    void LateUpdate()
    {
        if (player == null || iconUI == null) return;

        Transform target = isPlayerIcon ? player : (customTarget != null ? customTarget : transform);
        if (target == null) return;

        Vector3 relative = target.position - player.position;
        Vector2 pos = new Vector2(relative.x, relative.z) * mapScale;

        iconUI.anchoredPosition = pos + offset;
    }
}
