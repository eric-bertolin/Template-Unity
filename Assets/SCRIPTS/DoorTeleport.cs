using UnityEngine;

public class DoorTeleport : MonoBehaviour, IInteractible
{
    [SerializeField] private GameObject pointB;
    [SerializeField] private Rigidbody2D rb;

    public bool CanInteract()
    {
        return true;
    }

    public void Interact()
    {
       FadeTransition(rb);
    }

    async void FadeTransition(Rigidbody2D player)
    {
        await ScreenFadeOut.Instance.FadeOut();
        rb.transform.position = pointB.transform.position;
        await ScreenFadeOut.Instance.FadeIn();
    }
}
