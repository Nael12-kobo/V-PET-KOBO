using UnityEngine;
using UnityEngine.UI;
public class ElusButton : MonoBehaviour
{
    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(clicked);
    }
    void clicked()
    {
        if (CanvasManager.instance.ShowCursor == false)
        {
            CanvasManager.instance.DisableAction(0);
        }
        else if(CanvasManager.instance.ShowCursor == true)
        {
            CanvasManager.instance.UseAction(0);
        }
    }
}
