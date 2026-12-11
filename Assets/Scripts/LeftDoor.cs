using UnityEngine;

public class LeftDoor : MonoBehaviour
{
    public bool LeftDoorOpen;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private Sprite ClosedDoor;
    [SerializeField] private Sprite OpenDoor;
    void Start()
    {
        if (SpriteRenderer == null)
        {
            SpriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
        }
        LeftDoorOpen = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (SpriteRenderer.sprite == ClosedDoor)
            {
                SpriteRenderer.sprite = OpenDoor;
                LeftDoorOpen = true;
            }
            else
            {
                SpriteRenderer.sprite = ClosedDoor;
                LeftDoorOpen = false;
            }
        }
    }
}
