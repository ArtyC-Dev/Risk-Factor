using UnityEngine;

public class RightDoor : MonoBehaviour
{
    public bool RightDoorOpen;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private Sprite ClosedDoor;
    [SerializeField] private Sprite OpenDoor;
    void Start()
    {
        if (SpriteRenderer == null)
        {
            SpriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
        }
        RightDoorOpen = false;
    }

    void Update()
    {


        if (Input.GetKeyDown(KeyCode.D))
        {
            if (SpriteRenderer.sprite == ClosedDoor)
            {
                SpriteRenderer.sprite = OpenDoor;
                RightDoorOpen = true;
            }
            else
            {
                SpriteRenderer.sprite = ClosedDoor;
                RightDoorOpen = false;
            }
        }
    }
}
