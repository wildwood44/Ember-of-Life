using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public Image selector;
    private float posY;
    public LumiController lumi;
    public List<MenuItem> menuItems;
    public int currentIndex = 0;
    [SerializeField] private float delay = 0.25f;
    private float moveTimer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posY = transform.position.y;
        currentIndex = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (lumi.InteractAction.WasPressedThisFrame())
        {
            menuItems[currentIndex].Select();
        }
        float direction = lumi.MoveAction.ReadValue<Vector2>().y;
        if (moveTimer > 0f)
        {
            moveTimer -= Time.deltaTime;
        }
        else if (direction != 0)
            {
            if (direction > 0.1f)
            {
                currentIndex--;
                if (currentIndex < 0)
                {
                    currentIndex = menuItems.Count - 1;
                }
            }
            else if (direction < -0.1f)
            {
                currentIndex++;
                if (currentIndex >= menuItems.Count)
                {
                    currentIndex = 0;
                }
            }
            moveTimer = delay;
        }
        posY = menuItems[currentIndex].transform.position.y;
        selector.transform.position = new Vector3(selector.transform.position.x, posY, selector.transform.position.z);
    }
}