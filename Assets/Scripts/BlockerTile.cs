using UnityEngine;

/// <summary>
/// Clickable barrier gate.
/// Open = rotated 90 degrees.
/// Closed = rotated 0 degrees.
/// </summary>
public class BlockerTile : MonoBehaviour
{
    [SerializeField] private bool isOpen;

    public bool IsOpen => isOpen;

    private void Start()
    {
        UpdateVisual();
    }

    private void OnMouseDown()
    {
        Toggle();
    }

    public void Toggle()
    {
        isOpen = !isOpen;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        transform.rotation =
            Quaternion.Euler(0f, 0f, isOpen ? 90f : 0f);
    }
}