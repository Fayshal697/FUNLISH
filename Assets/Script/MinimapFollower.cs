using UnityEngine;

public class MinimapFollower : MonoBehaviour
{
    private Transform target;
    private RectTransform iconUI;
    private Transform player;

    [SerializeField] private float scale = 2.0f;

    public void Init(Transform followTarget, Transform playerTransform)
    {
        target = followTarget;
        iconUI = GetComponent<RectTransform>();
        player = playerTransform;
    }

    void Update()
    {
        if (target == null || player == null || iconUI == null)
        {
            gameObject.SetActive(false);
            return;
        }

        // Hitung posisi relatif dari target ke player
        Vector3 relativePos = target.position - player.position;

        // Putar posisi relatif agar sesuai arah pandang player (biar minimap ikut orientasi player)
        Vector3 rotatedPos = Quaternion.Euler(0, -player.eulerAngles.y, 0) * relativePos;

        // Konversi world position ke posisi minimap 2D
        Vector2 minimapPos = new Vector2(rotatedPos.x, rotatedPos.z) * scale;

        iconUI.anchoredPosition = minimapPos;

        // Jika icon ini adalah icon player → sinkronkan rotasinya juga
        if (target == player)
            iconUI.localRotation = Quaternion.Euler(0, 0, player.eulerAngles.y);
    }
}
