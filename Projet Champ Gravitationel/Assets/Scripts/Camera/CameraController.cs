using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    enum PlayerState
    {
        FreeMove,
        PlanetTargetting
    }
    //general
    private UnityEngine.Vector3 targetPoint = UnityEngine.Vector3.zero;
    private PlayerState state = PlayerState.FreeMove;

    //zooming
    public float yCeiling = 10;
    public float yFloor = 0;
    private float diff;

    public int steps = 5; //how many zoom levels there are
    private int currentStep; //current zoom level

    public float zoomTime = 1f; 
    private float targetTotalDistance = 0;
    public float maxAngle = 45f;

    bool zooming = false;

    //movement
    private Vector2 moveAmount = Vector2.zero;
    private Vector2 velocity = Vector2.zero;
    public Camera cam;

    public float speed = 50f;
    private float realSpeed;
    public float stepSpeedMultiplier = 1.2f; 
    Rigidbody rb;

    //mouse movement
    private bool looking;
    public float sensitivity = 0.5F;

    public float minimumY = -60F;
    public float maximumY = 60F;

    float xRotation = 0F;
    float yRotation = 0f;

    float freeRoamDrag = 20f;
    float planetLookingDrag = 5f;

    //Planet looking
    public PositionConstraint positionConstraint;
    Transform targetObject;
    public float defaultCamDistance = 5f;
    float camDistance = 0f;

    public UnityEvent startScaling;
    public UnityEvent stopScaling;

    public GameObject planetDataCanvas = null;
    public PlanetTagUIScript planetTagUIScript = null;

    public ArrowRenderer arrowRenderer;

    // Start is called before the first frame update
    void Start()
    {
        if(!cam)
            Destroy(this);
        rb = GetComponent<Rigidbody>();
        rb.angularDrag = freeRoamDrag;
        currentStep = steps / 2;
        diff = yCeiling - yFloor;
        transform.position = new UnityEngine.Vector3(transform.position.x, diff*((float)currentStep/ steps) + yFloor, transform.position.y);
        realSpeed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (state == PlayerState.PlanetTargetting)
            PlanetTargetting();
        else
            FreeMoving();
    }



    void PlanetTargetting()
    {
        if(state == PlayerState.PlanetTargetting && zooming)
        {
            transform.position = UnityEngine.Vector3.MoveTowards(transform.position, targetObject.transform.position, targetTotalDistance * (1f / zoomTime / 1.8f) * Time.deltaTime);
            cam.transform.localPosition = UnityEngine.Vector3.MoveTowards(cam.transform.localPosition, new UnityEngine.Vector3(0,0, -targetObject.transform.localScale.x*1.8f), targetObject.transform.localScale.x * 1.8f * (1f / zoomTime / 1.8f) * Time.deltaTime);
            if (transform.position == targetObject.transform.position)
            {
                transform.position = targetObject.transform.position;
                cam.transform.localPosition = new UnityEngine.Vector3(0, 0, -targetObject.transform.localScale.x * 1.8f);
                zooming = false;
                //to make it follow the planets or objects movements
                if (positionConstraint.sourceCount == 0)
                    positionConstraint.AddSource(new ConstraintSource { sourceTransform = targetObject, weight = 1 });
                else
                    positionConstraint.SetSource(0, new ConstraintSource { sourceTransform = targetObject, weight = 1 });
                positionConstraint.translationAtRest = UnityEngine.Vector3.zero;
                positionConstraint.constraintActive = true;
            }
        }
    }

    void FreeMoving()
    {
        UnityEngine.Vector3 forward = UnityEngine.Vector3.ProjectOnPlane(transform.forward, UnityEngine.Vector3.up) * moveAmount.y;
        UnityEngine.Vector3 right = UnityEngine.Vector3.ProjectOnPlane(transform.right, UnityEngine.Vector3.up) * moveAmount.x;
        UnityEngine.Vector3 movement = (forward + right).normalized * realSpeed;
        rb.AddForce(movement * Time.deltaTime * 1000f, ForceMode.Acceleration);

        //Clamp the rotations to avoid flipping and looking too far up or down
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, 0f);
        //ClampXRotation();

        targetPoint += rb.velocity * Time.deltaTime;
        //transform.position += new UnityEngine.Vector3(moveAmount.x*Time.deltaTime*1000, 0, moveAmount.y * Time.deltaTime * 200); 
        if (zooming)
        {
            transform.position = UnityEngine.Vector3.MoveTowards(transform.position, targetPoint, targetTotalDistance * (1f / zoomTime) * Time.deltaTime);
            if (transform.position == targetPoint)
            {
                zooming = false;
            }
        }
    }

    void ClampXRotation()
    {
        if (transform.rotation.x > 90f)
            transform.rotation = Quaternion.Euler(90f, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
        else if (transform.rotation.x < 0f)
            transform.rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // read the value for the "move" action each event call
        moveAmount = context.ReadValue<Vector2>();
    }

    public void OnZoom(InputAction.CallbackContext context)
    {
        float zoomAmount = -NormalizeZoom(context.ReadValue<float>());
        if (state == PlayerState.PlanetTargetting)
        {
            float newPos = -(cam.transform.localPosition.z + (-zoomAmount * targetObject.transform.localScale.x * 3f * Time.deltaTime)) ;
            newPos = Mathf.Clamp(newPos, targetObject.transform.localScale.x * 1.05f, targetObject.transform.localScale.x * 4f);
            cam.transform.localPosition = new UnityEngine.Vector3(0, 0, -newPos);
            return;
        }
        if (state != PlayerState.FreeMove || zooming || zoomAmount == 0f || (zoomAmount > 0 && currentStep == steps) || (zoomAmount < 0 && currentStep == 0))
            return;
        if (zoomAmount > 0 && currentStep != steps)
        {
            MoveToZoomLevel(currentStep+1);
        }
        if (zoomAmount < 0 && currentStep != 0)
        {
            MoveToZoomLevel(currentStep-1);
        }
    }

    void MoveToZoomLevel(int level)
    {
        zooming = true;
        UnityEngine.Vector3 moveDirection = GetNormalizedZoomDirection();
        if (level > currentStep)
            moveDirection = -moveDirection;
        float yDiff = (diff * ((float)level / steps)) - transform.position.y; //different in y position between the target and the cameras current position
        targetPoint = (transform.position + (moveDirection * (yDiff / moveDirection.y)))+ new UnityEngine.Vector3(0, yFloor, 0);
        targetTotalDistance = (targetPoint - transform.position).magnitude;
        realSpeed = speed * Mathf.Pow(stepSpeedMultiplier, Mathf.Abs(level));
        currentStep = level;
    }

    UnityEngine.Vector3 GetNormalizedZoomDirection()
    {
        Vector2 mouseMovement = Mouse.current.position.ReadValue();
        UnityEngine.Vector3 moveDirection = (cam.ScreenToWorldPoint(new UnityEngine.Vector3(mouseMovement.x, mouseMovement.y, cam.nearClipPlane)) - transform.position).normalized;
        float angleUp = UnityEngine.Vector3.Angle(moveDirection, UnityEngine.Vector3.up);
        float angleDown = UnityEngine.Vector3.Angle(moveDirection, -UnityEngine.Vector3.up);

        // Determine if input is outside the cone
        if (angleUp > maxAngle && angleDown > maxAngle)
        {
            // Find the closest reference (up or down)
            UnityEngine.Vector3 closestDir = (angleUp < angleDown) ? UnityEngine.Vector3.up : -UnityEngine.Vector3.up;

            // Project input onto the closest cone boundary 
            UnityEngine.Vector3 projected = UnityEngine.Vector3.ProjectOnPlane(moveDirection, closestDir); // Flatten perpendicular to up/down
            projected.Normalize(); // Ensure unit length

            // Rotate projected vector toward the closestDir by exactly 45�
            Quaternion rotation = Quaternion.AngleAxis(45, UnityEngine.Vector3.Cross(closestDir, projected));
            return (rotation * closestDir).normalized * moveDirection.magnitude; // Keep original magnitude
        }
        return moveDirection;
    }

    public void OnLeftMouse(InputAction.CallbackContext context)
    {
        if(context.canceled && state == PlayerState.FreeMove && !zooming)
        {
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (!Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log("Not Found");
                Debug.DrawRay(ray.origin, ray.direction * 1000, Color.red, 1f);
                return;
            }
            Debug.DrawRay(ray.origin, ray.direction * 1000, Color.red, 1f);
            if (hit.collider.tag == "Selectable")
            {
                Debug.Log("Found");
                TargetPlanet(hit.collider.gameObject);
            }
        }
    }

    public void TargetPlanet(GameObject _planet)
    {
        if (targetObject)
        {
            if (targetObject.name == _planet.name)
                return;
            QuitPlanetTargeting();
        }

        Debug.Log("Selected " + _planet.name);
        targetObject = _planet.transform;
        state = PlayerState.PlanetTargetting;
        StopPlanetScaling();
        rb.angularDrag = planetLookingDrag;
        targetPoint = targetObject.position;
        targetTotalDistance = (targetObject.position - transform.position).magnitude;
        zooming = true;

        int planetId = _planet.GetComponent<Planet>().id;
        arrowRenderer.FocusOnPlanet(planetId);

        PlanetDataUI planetDataScript = planetDataCanvas.GetComponent<PlanetDataUI>();
        if (planetDataScript != null)
            planetDataScript.ShowPlanetData(_planet.gameObject);
        if (planetTagUIScript)
            planetTagUIScript.HideButton(_planet);
    }

    public void OnRightMouse(InputAction.CallbackContext context)
    {
        if(context.started)
        { 
            looking = true; 
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;
        }
        if (context.canceled)
        {
            looking = false;
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
        }
    }


    public void OnLook(InputAction.CallbackContext context)
    {
        if(!looking)
        {
            return;
        }
        Vector2 lookMovement = context.ReadValue<Vector2>();
        float mouseX = lookMovement.x * sensitivity;
        float mouseY = lookMovement.y * sensitivity;

        // Rotate the camera up/down (clamping to avoid flipping)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minimumY, maximumY);

        yRotation += mouseX;

        UnityEngine.Vector3 angularVelocity = new UnityEngine.Vector3(-mouseY, mouseX, 0f);

        rb.angularVelocity += transform.TransformDirection(angularVelocity);
        //transform.localRotation = Quaternion.Euler(xRotation, yRotation, transform.localRotation.z);
    }


    float NormalizeZoom(float zoom)
    {
        if (zoom < -1)
            return -1;
        if(zoom > 1)
            return 1;
        return zoom;
    }

    public void OnEscape(InputAction.CallbackContext context)
    {
        if(context.canceled)
            QuitPlanetTargeting();
    }

    public void QuitPlanetTargeting()
    {
        if (state == PlayerState.PlanetTargetting)
        {
            state = PlayerState.FreeMove;
            StartPlanetScaling();
            rb.angularDrag = freeRoamDrag;

                //reset camera pos and clamp the rotations again
                cam.transform.localPosition = UnityEngine.Vector3.zero;
                transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, 0f);
                ClampXRotation();

                //move to nearest zoom level
                currentStep = GetNearestZoomLevel() + 1;
                UnityEngine.Vector3 moveDirection = cam.transform.forward;

            //prevent the moveDirecton y from being too little a number and catapulting us thousands of units in the x or y direction when we use it to calculate the travel distance
            if (moveDirection.y < 1f)
                moveDirection.y = 1f;

                //move towards the nearest step using the forwards vector of the camera for a smoother feeling transition
                float yDiff = (diff * ((float)currentStep / steps)) - transform.position.y;
                transform.position = (transform.position + (moveDirection * (yDiff / Mathf.Abs(moveDirection.y)))) + new UnityEngine.Vector3(0, yFloor, 0);
                transform.LookAt(targetObject);

            //disable position constraint
            positionConstraint.constraintActive = false;
            positionConstraint.RemoveSource(0);

            arrowRenderer.CancelFocus();

            PlanetDataUI planetDataScript = planetDataCanvas.GetComponent<PlanetDataUI>();
            if (planetDataScript != null)
                planetDataScript.HidePlanetData();
            if (planetTagUIScript)
                planetTagUIScript.ShowAllButtons();
            targetObject = null;
        }
        else
            Application.Quit();
    }

    int GetNearestZoomLevel()
    {
        int nearest = -1;
        float nearestDist = 999999999f;
        for(int a = 0; a<steps; a++)
        {
            if((diff * ((float)a / steps)) - transform.position.y < nearestDist)
            {
                nearestDist = (diff * ((float)a / steps)) + yFloor - transform.position.y;
                nearest = a;
            }    
        }
        return nearest;
    }

    public void StartPlanetScaling()
    {
        startScaling.Invoke();
    }

    public void StopPlanetScaling()
    {
        stopScaling.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        DrawGrid(yFloor);
        Gizmos.color = Color.red;
        DrawGrid(yCeiling);
        for(int i = 0; i <= steps; i++)
        {
            float difference = yCeiling - yFloor;
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(new UnityEngine.Vector3(transform.position.x, difference * ((float)i / (float)steps)+yFloor, transform.position.z), 1f);
        }

            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(targetPoint, 4f);
    }

    private void DrawGrid(float y)
    {
        float halfSize = 500 * 0.5f;
        UnityEngine.Vector3 center = transform.position;

        for (float x = -halfSize; x <= halfSize; x += 50f)
        {
            Gizmos.DrawLine(new UnityEngine.Vector3(center.x + x, y, center.z - halfSize),
                            new UnityEngine.Vector3(center.x + x, y, center.z + halfSize));
        }

        for (float z = -halfSize; z <= halfSize; z += 50f)
        {
            Gizmos.DrawLine(new UnityEngine.Vector3(center.x - halfSize, y, center.z + z),
                            new UnityEngine.Vector3(center.x + halfSize, y, center.z + z));
        }
    }


    public void ShowFieldLines(bool _value)
    {
        targetObject.GetComponent<Planet>().drawFieldLine = _value;
    }
}
