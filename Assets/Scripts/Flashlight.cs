using UnityEngine;
using UnityEngine.Rendering;

public class Flashlight : MonoBehaviour
{
    // Customization
    [SerializeField] public float RiskPenalty;

    // Actual code

    public bool FlashlightOn;
    private Vector3 MousePosition;
    [SerializeField] private GameObject FlashlightItself;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private RiskFactor RiskFactor;
    void Start()
    {
        FlashlightOn = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (SpriteRenderer.color == new Color(1f, 1f, 0f, 0f))
            {
                SpriteRenderer.color = new Color(1f, 1f, 0f, 0.4f);
                FlashlightOn = true;
            }
            else
            {
                SpriteRenderer.color = new Color(1f, 1f, 0f, 0f);
                FlashlightOn = false;
            }
        }
        MousePosition = Input.mousePosition;
        FlashlightItself.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(MousePosition.x, MousePosition.y, 10f));
        if (FlashlightOn == false)
        {
            RiskFactor.Risk -= RiskPenalty * Time.deltaTime;
        }
    }
}
