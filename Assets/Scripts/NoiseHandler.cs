using UnityEngine;

public class NoiseHandler : MonoBehaviour
{
    // Customization
    [SerializeField] private float NoiseDecreaseMultiplier;

    //// 0-20 Difficulty

    //[SerializeField] private GameObject LevelKeeperGameObject;
    //[SerializeField] private LevelKeeper LevelKeeper;

    // Actual code

    [SerializeField] private SceneChanger SceneChanger;
    public float Noise;
    [SerializeField] private float Timer;
    void Start()
    {
        //if (LevelKeeperGameObject == null)
        //{
        //    LevelKeeperGameObject = GameObject.Find("LevelKeeper");
        //    LevelKeeper = LevelKeeperGameObject.GetComponent<LevelKeeper>();
        //}
        //NoiseDecreaseMultiplier = 0.13f - LevelKeeper.NoiseLad / 20;
        if (SceneChanger == null)
        {
            SceneChanger = GameObject.Find("SceneChanger").GetComponent<SceneChanger>();
        }
        Noise = 0;
    }

    void Update()
    {
        //if (LevelKeeper.NoiseLad != 0)
        //{
            if (Noise > 0)
            {
                if (Timer <= 0)
                {
                Noise -= Time.deltaTime * NoiseDecreaseMultiplier; // - LevelKeeper.NoiseLad / 10;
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
        //}
    }
}
