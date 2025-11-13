using UnityEngine;

public class playerManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject square;
    public GameObject circle;
    public int invIndex;
    void Start()
    {
        addSquare();
        addCircle();
    }

    public void addSquare()
    {
        GetComponent<inventory>().addBuildableItem(square, 1);
    }
    public void addCircle()
    {
        GetComponent<inventory>().addBuildableItem(circle, 1);
    }

    // Update is called once per frame
    void Update()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");

        if (scrollInput > 0)
        {

            invIndex++;
            
            //clamp invIndex to max number of items in inventory
            if (invIndex >= GetComponent<inventory>().getInventorySize())
            {
                invIndex = GetComponent<inventory>().getInventorySize() - 1;
            }

        }
        else if (scrollInput < 0)
        {
            invIndex--;
            //clamp invIndex to min 0
            if (invIndex < 0)
            {
                invIndex = 0;
            }
        }
        
    }
}
