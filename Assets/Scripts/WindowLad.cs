using System.Runtime.CompilerServices;
using System.Threading;
using Unity.Properties;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WindowLad: MonoBehaviour
{
    // Customization
    public int AttackTimeInterval;
    [SerializeField] private int DeathTimerInterval;
    public int RiskMultiplier;

    // Actual code

    [SerializeField] private SceneChanger SceneChanger;
    [SerializeField] private GameObject SceneChangerGO;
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
        if (SceneChanger == null)
        {
            SceneChangerGO = GameObject.Find("SceneChanger");
            SceneChanger = SceneChangerGO.GetComponent<SceneChanger>();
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
