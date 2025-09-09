using UnityEngine;
using UnityEngine.UI;
public class ElusUI : MonoBehaviour
{
    [SerializeField]
    Sprite[] sprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GetComponent<Image>().sprite = sprites[1];
        }
        else if (Input.GetMouseButtonUp(0))
        {
            GetComponent<Image>().sprite = sprites[0];
        }
    }

    private void OnDisable()
    {
        GetComponent<Image>().sprite = sprites[0];
    }
}
