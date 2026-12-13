using UnityEngine;

public class LeftDoor : MonoBehaviour
{
    // Customization
    [SerializeField] public float RiskPenalty;

    // Actual code

    public bool LeftDoorOpen;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private Sprite ClosedDoor;
    [SerializeField] private Sprite OpenDoor;
    [SerializeField] private RiskFactor RiskFactor;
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
        if (LeftDoorOpen == false)
        {
            RiskFactor.Risk -= RiskPenalty * Time.deltaTime;
        }
    }
}
