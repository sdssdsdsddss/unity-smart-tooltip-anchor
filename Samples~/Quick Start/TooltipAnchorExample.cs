using UnityEngine;
using Reusable.TooltipAnchor;
public class TooltipAnchorExample : MonoBehaviour
{
    [SerializeField] SmartTooltipAnchor anchor;
    [SerializeField] RectTransform target;
    [SerializeField] RectTransform panel;
    void Start()
    {
        panel.gameObject.SetActive(true);
        Canvas.ForceUpdateCanvases();
        anchor.Follow(target);
    }
    [ContextMenu("Hide tooltip")]
    void Hide()
    {
        anchor.StopFollowing();
        panel.gameObject.SetActive(false);
    }
}
