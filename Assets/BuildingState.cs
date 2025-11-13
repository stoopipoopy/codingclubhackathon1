using UnityEngine;

public class BuildingState : State
{

	public float sensitivity = 100f;
    public float slowspeed,normalspeed,fastspeed;
    float currentSpeed;

    private StateMachine stateMachine;

	private Transform transform = stateMachine.player.GetComponent<Transform>();

    public BuildingState(StateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    public void Enter()
    {
        Debug.Log("Entered Building Mode");
    }

    public void Execute()
    {
        if(!Input.GetMouseButton(1))
        {
            stateMachine.ChangeState(new IdleState(stateMachine));
        }

	Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            FreeMovement();
            FreeRotation();

        

        Debug.Log("Building Mode Active");
    }

    public void Exit()
    {
	Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        Debug.Log("Exited Building Mode");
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
