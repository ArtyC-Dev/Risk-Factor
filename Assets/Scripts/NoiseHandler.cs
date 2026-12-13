using UnityEngine;

public class NoiseHandler : MonoBehaviour
{
    // Customization
    [SerializeField] private float NoiseDecreaseMultiplier;

    // Actual code

    [SerializeField] private SceneChanger SceneChanger;
    [SerializeField] private GameObject SceneChangerGO;
    public float Noise;
    [SerializeField] private float Timer;
    void Start()
    {
        if (SceneChanger == null)
        {
            SceneChangerGO = GameObject.Find("SceneChanger");
            SceneChanger = SceneChangerGO.GetComponent<SceneChanger>();
        }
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

        if (Noise >= 100)
        {
            SceneChanger.ChangeOfScene("NoiseLadKill");
        }
    }
}
