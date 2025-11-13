using UnityEngine;

public class freecam : MonoBehaviour
{
    public float sensitivity = 100f;
    public float slowspeed,normalspeed,fastspeed;
    float currentSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButton(1))
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            FreeMovement();
            FreeRotation();
        } else{
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    void FreeRotation(){
        Vector3 mouseInput = new Vector3(-Input.GetAxis("Mouse Y"),Input.GetAxis("Mouse X"),0);
        transform.Rotate(mouseInput * sensitivity * Time.deltaTime * 50);
        Vector3 euler = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(euler.x,euler.y,0);
    }

    void FreeMovement(){
        if(Input.GetKey(KeyCode.LeftShift)){
            currentSpeed = fastspeed;
        } else if(Input.GetKey(KeyCode.LeftControl)){
            currentSpeed = slowspeed;
        } else{
            currentSpeed = normalspeed;
        }

        Vector3 moveInput = new Vector3(Input.GetAxis("Horizontal"),0,Input.GetAxis("Vertical"));
        Vector3 move = transform.TransformDirection(moveInput) * currentSpeed * Time.deltaTime;
        transform.position += move;
    }
}
