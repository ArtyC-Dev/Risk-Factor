using System.Runtime.CompilerServices;
using System.Threading;
using Unity.Properties;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WindowLad : MonoBehaviour
{
    // Customization
    public int AttackTimeInterval;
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
    private float AttackTimer;
    [SerializeField] private Flashlight Flashlight;
    [SerializeField] private CircleCollider2D FlashlightCollider;
    [SerializeField] private RiskFactor RiskFactor;
    [SerializeField] private SpriteRenderer SpriteRenderer;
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
        AttackTimer = AttackTimeInterval + Random.Range(-1, 2);
        ResetDeathTimer = true;
        SpriteRenderer.color = new Color(1, 0.75f, 0f, 0f);
    }

    void Update()
    {
        //if (LevelKeeper.WindowLad != 0)
        //{
            if (AttackTimer > 0)
            {
                AttackTimer -= Time.deltaTime;
            }
            else
            {
                if (ResetDeathTimer == true)
                {
                    DeathTimer = DeathTimerInterval;
                    ResetDeathTimer = false;
                }
                gameObject.transform.position = new Vector3(0, 1, 0);
                SpriteRenderer.color = new Color(1, 0.75f, 0f, 1f);
                if (Flashed) // Flashlight at on window
                {
                    AttackTimer = AttackTimeInterval;
                    ResetDeathTimer = true;
                    SpriteRenderer.color = new Color(1, 0.75f, 0f, 0f);
                    RiskFactor.Risk += (DeathTimerInterval - DeathTimer) * RiskMultiplier;
                    Flashed = false;
                }
                else // Flashlight NOT at window
                {
                    if (DeathTimer > 0)
                    {
                        DeathTimer -= Time.deltaTime;
                    }
                    else // Death
                    {
                        AttackTimer = AttackTimeInterval;
                        ResetDeathTimer = true;
                        SpriteRenderer.color = new Color(1, 0.75f, 0f, 0f);
                        SceneChanger.ChangeOfScene("WindowLadKill");
                    }
                }
            }
        //}
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Flashlight.FlashlightOn == true)
        {
            Flashed = true;
        }
        else
        {
            Flashed = false;
        }
    }
}
