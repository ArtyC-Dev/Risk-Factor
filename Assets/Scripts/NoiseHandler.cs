using UnityEngine;

public class NoiseHandler : MonoBehaviour
{
    [SerializeField] private float NoiseDecreaseMultiplier;
    public float Noise;
    [SerializeField] private float Timer;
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
    }
}
