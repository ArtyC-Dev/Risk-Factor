using UnityEngine;
using TMPro;

public class TextManager : MonoBehaviour
{
    [SerializeField] private LevelKeeper LevelKeeper;
    [SerializeField] private TMP_Text DoorLadText;
    [SerializeField] private TMP_Text WindowLadText;
    [SerializeField] private TMP_Text NoiseLadText;
    [SerializeField] private TMP_Text LingerLadText;
    void Update()
    {
        DoorLadText.text = LevelKeeper.DoorLad.ToString();
        WindowLadText.text = LevelKeeper.WindowLad.ToString();
        NoiseLadText.text = LevelKeeper.NoiseLad.ToString();
        LingerLadText.text = LevelKeeper.LingerLad.ToString();
    }
}
