using UnityEngine;

public class RiskFactor : MonoBehaviour
{
    // Customization
    public float RiskDecreaseRate;

    // Actual code

    [SerializeField] private SceneChanger SceneChanger;
    [SerializeField] private GameObject SceneChangerGO;
    public float Risk;
    public bool Overtime;
    void Start()
    {
        if (SceneChanger == null)
        {
            SceneChangerGO = GameObject.Find("SceneChanger");
            SceneChanger = SceneChangerGO.GetComponent<SceneChanger>();
        }
        Risk = 0;
    }

    void Update()
    {
        if (Risk >= 100) // 100 = 10 displayed risk
        {
            if (!Overtime)
            {
                SceneChanger.ChangeOfScene("Win");
            }
            else
            {
                if (Risk >= 125) // Overtime risk requirement
                {
                    // Overtime shall be a custom night setting cuz of yes
                    // Overtime for 11 Risk (125) or win the nights
                    // Add le win
                }
            }
        }
        if (Risk > 0)
        {
            Risk -= RiskDecreaseRate * Time.deltaTime;
        }
        if (Risk < 0) // Just in case :P
        {
            Risk = 0;
        }
    }
    void Win()
    {
        // Add something to move you to a win scene
    }
}

/*
        TO DO LIST


        NECESSARY

The risk factor itself
Death
Winning
Animatronics
Custom night menu
Art
    Risk display (VERY IMPORTANT)
    Noise meter (VERY IMPORTANT)
    Middle window (just mentioning it cuz some animatronics will use it)
SFX

        OPTIONAL

Main menu
Pause menu
Music
Fixed nights (I don't think so buddy)
*/