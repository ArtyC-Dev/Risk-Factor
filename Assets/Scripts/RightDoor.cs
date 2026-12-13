using UnityEngine;

public class RightDoor : MonoBehaviour
{
    // Customization
    [SerializeField] private float NoiseDoorOpen;
    [SerializeField] private float NoiseDoorClose;
    [SerializeField] public float RiskPenalty;

    // Actual code

    public bool RightDoorOpen;
    [SerializeField] private NoiseHandler NoiseHandler;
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
        RightDoorOpen = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            if (SpriteRenderer.sprite == ClosedDoor)
            {
                NoiseHandler.Noise += NoiseDoorOpen;
                SpriteRenderer.sprite = OpenDoor;
                RightDoorOpen = true;
            }
            else
            {
                NoiseHandler.Noise += NoiseDoorClose;
                SpriteRenderer.sprite = ClosedDoor;
                RightDoorOpen = false;
            }
        }
        if (RightDoorOpen == false)
        {
            RiskFactor.Risk -= RiskPenalty * Time.deltaTime;
        }
    }
}
