using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public bool ShowCursor;
    public static CanvasManager instance { get; private set; }
    public GameObject CursorSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(CanvasManager.instance == null)
        {
            instance = this;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UseAction(int type)
    {
        switch (type)
        {
            case 0:
                ShowCursor = false;
                Cursor.visible = false;
                CanvasManager.instance.CursorSprite.SetActive(true);
                break;
        }
    }
    public void DisableAction(int type)
    {
        switch (type)
        {
            case 0:
                ShowCursor = true;
                Cursor.visible = true;
                CanvasManager.instance.CursorSprite.SetActive(false);
                break;
        }
    }
}
