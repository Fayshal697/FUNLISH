using UnityEngine;
using System.Collections.Generic;

public class MinimapManager : MonoBehaviour
{
    public RectTransform minimapPanel;
    public GameObject iconPrefab;
    public Transform player;

    private readonly List<GameObject> activeIcons = new();

    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    public void RegisterTarget(Transform target)
    {
        if (minimapPanel == null || iconPrefab == null || player == null) return;

        GameObject icon = Instantiate(iconPrefab, minimapPanel);
        var follower = icon.GetComponent<MinimapFollower>();
        follower.Init(target, player);
        activeIcons.Add(icon);
    }

    public void RemoveTarget(Transform target)
    {
        GameObject iconToRemove = activeIcons.Find(i =>
        {
            var f = i.GetComponent<MinimapFollower>();
            return f != null && f.gameObject == target.gameObject;
        });

        if (iconToRemove != null)
        {
            activeIcons.Remove(iconToRemove);
            Destroy(iconToRemove);
        }
    }
}
