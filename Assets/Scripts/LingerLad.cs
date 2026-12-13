using System.Runtime.CompilerServices;
using System.Threading;
using Unity.Properties;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LingerLad : MonoBehaviour
{
    // Customization
    [SerializeField] private int DeathTimerInterval;
    public int RiskMultiplier;

    //// 0-20 Difficulty

    //[SerializeField] private GameObject LevelKeeperGameObject;
    //[SerializeField] private LevelKeeper LevelKeeper;

    // Actual code

    [SerializeField] private SceneChanger SceneChanger;
    [SerializeField] private float DeathTimer;
    private bool ResetDeathTimer;
    private bool Flashed;
    [SerializeField] private Flashlight Flashlight;
    [SerializeField] private CircleCollider2D FlashlightCollider;
    [SerializeField] private RiskFactor RiskFactor;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    private float a;
    void Start()
    {
        //if (LevelKeeper == null)
        //{
        //    LevelKeeperGameObject = GameObject.Find("LevelKeeper");
        //    LevelKeeper = LevelKeeperGameObject.GetComponent<LevelKeeper>();
        //}
        //AttackTimeInterval = 14 - LevelKeeper.WindowLad / 2;
        //DeathTimerInterval = 11 - LevelKeeper.WindowLad / 2;
        if (SceneChanger == null)
        {
            SceneChanger = GameObject.Find("SceneChanger").GetComponent<SceneChanger>();
        }
        if (SpriteRenderer == null)
        {
            SpriteRenderer = GetComponent<SpriteRenderer>();
        }
        ResetDeathTimer = true;
        gameObject.transform.position = new Vector3(-4, -2, 0);
    }

    void Update()
    {
        SpriteRenderer.color = new Color(0.05f, 0.05f, 0.3f, a);
        //if (LevelKeeper.WindowLad != 0)
        //{
        if (a < 1f && !Flashed)
        {
            a += 0.1f * Time.deltaTime;
        }
        else if (a > 1f)
        {
            a = 1f;
        }
        else
        {
            if (ResetDeathTimer == true)
            {
                DeathTimer = DeathTimerInterval;
                ResetDeathTimer = false;
            }
            if (!Flashed)
            {
                if (DeathTimer > 0)
                {
                    DeathTimer -= Time.deltaTime;
                }
                else // Death
                {
                    ResetDeathTimer = true;
                    SpriteRenderer.color = new Color(0.05f, 0.05f, 0.3f, 0f);
                    SceneChanger.ChangeOfScene("LingerLadKill");
                }
            }
        }
        //}
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Flashlight.FlashlightOn == true)
        {
            //RiskFactor.Risk += (DeathTimerInterval - DeathTimer) * RiskMultiplier;
            //Flashed = false;
            a -= 0.2f * Time.deltaTime;
            ResetDeathTimer = true;
            Flashed = true;
        }
        else
        {
            Flashed = false;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        Flashed = false;
    }
}
