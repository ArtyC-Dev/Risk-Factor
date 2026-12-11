using UnityEngine;
using UnityEngine.Rendering;

public class Flashlight : MonoBehaviour
{
    private Vector3 MousePosition;
    [SerializeField] private GameObject FlashlightItself;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    void Start()
    {

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (SpriteRenderer.color == new Color(1f, 1f, 0f, 0f))
            {
                SpriteRenderer.color = new Color(1f, 1f, 0f, 0.4f);
            }
            else
            {
                SpriteRenderer.color = new Color(1f, 1f, 0f, 0f);
            }
        }
        MousePosition = Input.mousePosition;
        FlashlightItself.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(MousePosition.x, MousePosition.y, 10f));
    }
}
