using UnityEngine;

public class RiskFactor : MonoBehaviour
{
    public float Risk;
    public bool Overtime;
    void Start()
    {
        Risk = 0;
    }

    void Update()
    {
        if (Risk >= 100) // 100 = 10 displayed risk
        {
            // Overtime shall be a custom night setting cuz of yes
            // Overtime for 11 Risk (125) or win the nights
        }
        if (Risk >= 125) // Overtime risk requirement
        {
            
        }
    }
    void Win()
    {
        // Add something to move you to a win scene
    }
}

/*
        TO DO LIST

        BASE

The risk factor itself

        NECESSARY

Animatronics
Custom night menu
Art
    Noise meter (VERY IMPORTANT)
    Middle window (mostly graphic)
SFX

        OPTIONAL

Main menu
Pause menu
Music
Fixed nights (I don't think so buddy)
*/