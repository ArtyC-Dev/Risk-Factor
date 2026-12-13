using UnityEngine;

public class LeftDoor : MonoBehaviour
{
    // Customization
    [SerializeField] private float NoiseDoorOpen;
    [SerializeField] private float NoiseDoorClose;
    [SerializeField] public float RiskPenalty;

    // Actual code

    public bool LeftDoorOpen;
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
        LeftDoorOpen = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (SpriteRenderer.sprite == ClosedDoor)
            {
                NoiseHandler.Noise += NoiseDoorOpen;
                SpriteRenderer.sprite = OpenDoor;
                LeftDoorOpen = true;
            }
            else
            {
                NoiseHandler.Noise += NoiseDoorClose;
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
