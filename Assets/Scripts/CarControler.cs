using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    [Header("Speed Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 150f;
    public float currentSpeed = 4f;
   
    [Header("Position Settings")]
    [SerializeField] private Vector2 movementBounds = new Vector2();
    public Vector3 startingPosition;
    public Vector2 lastDiraction = Vector2.zero;



    void Start()
        {
            Debug.Log("Game Started!");
            startingPosition = transform.position;
            currentSpeed = moveSpeed;


        }
    

    void Update()
    {
        var Keys = Keyboard.current;

        if (Keys == null)
        {
            return;
        }

        float drive = 0f;
        float turn = 0f;

        
        if (Keys.wKey.isPressed || Keys.upArrowKey.isPressed)
        {
            drive = drive + 1;
        }

        if (Keys.sKey.isPressed || Keys.downArrowKey.isPressed)
        {
            drive = drive - 1;
        }

        if (Keys.aKey.isPressed || Keys.leftArrowKey.isPressed)
        {
            turn = turn - 1;
        }

        if (Keys.dKey.isPressed || Keys.rightArrowKey.isPressed)
        {
            turn = turn + 1;
        }

        transform.Translate(Vector3.up * drive * moveSpeed * Time.deltaTime);
        transform.Rotate(0,0,turn * turnSpeed * Time.deltaTime);
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        //if (Keys. aKey. isPressed || Keys. leftArrowKey.isPressed)
        //{
       // horizontal = horizontal - 1f;
       // }
       // if (Keys.dKey.isPressed || Keys.rightArrowKey.isPressed)
       // {
       // horizontal = horizontal + 1f;
       // }
      
        if (Keys. wKey.isPressed ||Keys.upArrowKey.isPressed)
        {
        vertical = vertical + 1f;
        }

        if(Keys.sKey.isPressed || Keys.downArrowKey.isPressed)
        {
        vertical = vertical - 1f;
        }
     
        Vector2 direction = new Vector2(horizontal,vertical);
        lastDiraction = direction;
        if(direction.magnitude > 1f)
        {
         direction.Normalize();
        }

        Vector3 position = transform.position;

         position.x = Mathf.Clamp(position.x,startingPosition.x - movementBounds.x,startingPosition.x + movementBounds.x);

         position.y = Mathf.Clamp(position.y,startingPosition.y - 2.34f,startingPosition.y + 14.55f);

         position.z = startingPosition.z;

         transform.position = position;

      
        
    }
}

