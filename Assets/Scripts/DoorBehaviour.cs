using UnityEngine;

public class DoorBehaviour : MonoBehaviour
{
    public bool LeftDoorOpen;
    public bool RightDoorOpen;
    public GameObject LeftDoor;
    public GameObject RightDoor;
    public SpriteRenderer LeftDoorSpriteRenderer;
    public SpriteRenderer RightDoorSpriteRenderer;
    public Sprite ClosedDoor;
    public Sprite OpenDoor;
    void Start()
    {
        LeftDoor = GameObject.Find("LeftDoor");
        RightDoor = GameObject.Find("RightDoor");
        LeftDoorSpriteRenderer = LeftDoor.GetComponent<SpriteRenderer>();
        RightDoorSpriteRenderer = RightDoor.GetComponent<SpriteRenderer>();
        LeftDoorOpen = false;
        RightDoorOpen = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (LeftDoorSpriteRenderer.sprite == ClosedDoor)
            {
                LeftDoorSpriteRenderer.sprite = OpenDoor;
                LeftDoorOpen = true;
            }
            else
            {
                LeftDoorSpriteRenderer.sprite = ClosedDoor;
                LeftDoorOpen = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            if (RightDoorSpriteRenderer.sprite == ClosedDoor)
            {
                RightDoorSpriteRenderer.sprite = OpenDoor;
                RightDoorOpen = true;
            }
            else
            {
                RightDoorSpriteRenderer.sprite = ClosedDoor;
                RightDoorOpen = false;
            }
        }
    }
}
