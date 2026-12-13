using System.Runtime.CompilerServices;
using System.Threading;
using Unity.Properties;
using UnityEngine;

public class DoorLad : MonoBehaviour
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
    private bool ChoseDoor;
    public int DoorChooser;
    private float AttackTimer;
    public string DoorAttacked;
    [SerializeField] private LeftDoor LeftDoor;
    [SerializeField] private RightDoor RightDoor;
    [SerializeField] private RiskFactor RiskFactor;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    void Start()
    {
        //if (LevelKeeper == null)
        //{
        //    LevelKeeperGameObject = GameObject.Find("LevelKeeper");
        //    LevelKeeper = LevelKeeperGameObject.GetComponent<LevelKeeper>();
        //}
        if (SceneChanger == null)
        {
            SceneChanger = GameObject.Find("SceneChanger").GetComponent<SceneChanger>();
        }
        if (SpriteRenderer == null)
        {
            SpriteRenderer = GetComponent<SpriteRenderer>();
        }
        AttackTimer = AttackTimeInterval;
        ResetDeathTimer = true;
        ChoseDoor = false;
        SpriteRenderer.color = new Color(1, 0.5f, 0.5f, 0f);
        //AttackTimeInterval = 11 - LevelKeeper.DoorLad / 2;
        //DeathTimerInterval = 12 - LevelKeeper.DoorLad / 2;
    }

    void Update()
    {
        //if (LevelKeeper.DoorLad != 0)
        //{
            if (AttackTimer > 0)
            {
                AttackTimer -= Time.deltaTime;
            }
            else
            {
                if (ChoseDoor == false)
                {
                    DoorChooser = Random.Range(0, 2);
                    if (DoorChooser == 0)
                    {
                        DoorAttacked = "Left";
                    }
                    else
                    {
                        DoorAttacked = "Right";
                    }
                    ChoseDoor = true;
                }
            }

            if (DoorAttacked != "None")
            {
                if (ResetDeathTimer == true)
                {
                    DeathTimer = DeathTimerInterval;
                    ResetDeathTimer = false;
                }
                if (DoorAttacked == "Left") // Attacking left door
                {
                    this.gameObject.transform.position = new Vector3(-7, 0, 0);
                    SpriteRenderer.color = new Color(1, 0.5f, 0.5f, 1f);
                    if (LeftDoor.LeftDoorOpen == true)
                    {
                        if (DeathTimer > 0)
                        {
                            DeathTimer -= Time.deltaTime;
                        }
                        else // Death
                        {
                            AttackTimer = AttackTimeInterval;
                            ResetDeathTimer = true;
                            ChoseDoor = false;
                            DoorAttacked = "None";
                            SpriteRenderer.color = new Color(1, 0.5f, 0.5f, 0f);
                            SceneChanger.ChangeOfScene("DoorLadKill");
                        }
                    }
                    else // Knock
                    {
                        AttackTimer = AttackTimeInterval + Random.Range(-1, 2);
                        ResetDeathTimer = true;
                        ChoseDoor = false;
                        SpriteRenderer.color = new Color(1, 0.5f, 0.5f, 0f);
                        DoorAttacked = "None";
                        RiskFactor.Risk += (DeathTimerInterval - DeathTimer) * RiskMultiplier;
                    }
                }
                else // Attacking right door
                {
                    this.gameObject.transform.position = new Vector3(7, 0, 0);
                    SpriteRenderer.color = new Color(1, 0.5f, 0.5f, 1f);
                    if (RightDoor.RightDoorOpen == true)
                    {
                        if (DeathTimer > 0)
                        {
                            DeathTimer -= Time.deltaTime;
                        }
                        else // Death
                        {
                            // Add le death
                            AttackTimer = AttackTimeInterval;
                            ResetDeathTimer = true;
                            ChoseDoor = false;
                            DoorAttacked = "None";
                            SpriteRenderer.color = new Color(1, 0.5f, 0.5f, 0f);
                            SceneChanger.ChangeOfScene("DoorLadKill");
                        }
                    }
                    else // Knock
                    {
                        AttackTimer = AttackTimeInterval + Random.Range(-1, 2);
                        ResetDeathTimer = true;
                        ChoseDoor = false;
                        SpriteRenderer.color = new Color(1, 0.5f, 0.5f, 0f);
                        DoorAttacked = "None";
                        RiskFactor.Risk += (DeathTimerInterval - DeathTimer) * RiskMultiplier;
                    }
                }
            }
        //}
    }
}
