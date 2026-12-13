using UnityEngine;

public class NoiseHandler : MonoBehaviour
{
    // Customization
    [SerializeField] private float NoiseDecreaseMultiplier;
    [SerializeField] private float RiskMultiplier;

    // Actual code

    public float Noise;
    [SerializeField] private float Timer;
    [SerializeField] private RiskFactor RiskFactor;
    void Start()
    {
        Noise = 0;
    }

    void Update()
    {
        if (Noise > 0)
        {
            if (Timer <= 0)
            {
                Noise -= Time.deltaTime * NoiseDecreaseMultiplier;
            }
        }

        if (Noise < 0) // Just in case :P
        {
            Noise = 0;
        }

        if (Noise == 100)
        {
            // Death
            Debug.Log("You're ded");
        }
        RiskFactor.Risk += Noise * RiskMultiplier * Time.deltaTime;
    }
}
