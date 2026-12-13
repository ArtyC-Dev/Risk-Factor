using UnityEngine;

public class LevelKeeper : MonoBehaviour
{
    public int DoorLad;
    public int WindowLad;
    public int NoiseLad;
    public int LingerLad;
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    public void IncreaseLevel(string CharName)
    {
        if (CharName == "DoorLad")
        {
            if (DoorLad != 20)
            {
                DoorLad++;
            }
        }
        else if (CharName == "WindowLad")
        {
            if (WindowLad != 20)
            {
                WindowLad++;
            }
        }
        else if (CharName == "NoiseLad")
        {
            if (NoiseLad != 20)
            {
                NoiseLad++;
            }
        }
        else if (CharName == "LingerLad")
        {
            if (LingerLad != 20)
            {
                LingerLad++;
            }
        }
    }
    public void DecreaseLevel(string CharName)
    {
        if (CharName == "DoorLad")
        {
            if (DoorLad != 0)
            {
                DoorLad--;
            }
        }
        else if (CharName == "WindowLad")
        {
            if (WindowLad != 0)
            {
                WindowLad--;
            }
        }
        else if (CharName == "NoiseLad")
        {
            if (NoiseLad != 0)
            {
                NoiseLad--;
            }
        }
        else if (CharName == "LingerLad")
        {
            if (LingerLad != 0)
            {
                LingerLad--;
            }
        }
    }
}
