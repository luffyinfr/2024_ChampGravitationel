using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;

public class CameraController : MonoBehaviour
{
    private Vector3 targetPoint = Vector3.zero;

    //zooming
    public float yCeiling = 10;
    public float yFloor = 0;
    private float diff;

    public int steps = 5; //how many zoom levels there are
    private int currentStep; //current zoom level

    public float zoomTime = 1f; 
    private bool zooming = false;
    private float targetTotalDistance = 0;
    public float maxAngle = 45f;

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

    //Planet looking
    PositionConstraint positionConstraint;
    Transform targetObject;
    bool targettingObject = false;
    public float defaultCamDistance = 5f;
    float camDistance = 0f;

    // Start is called before the first frame update
    void Start()
    {
        if(!cam)
            Destroy(this);
        rb = GetComponent<Rigidbody>();
        currentStep = steps / 2;
        diff = yCeiling - yFloor;
        transform.position = new Vector3(transform.position.x, diff*((float)currentStep/ steps), transform.position.y);
        realSpeed = speed;
        positionConstraint = GetComponent<PositionConstraint>();
    }

    // Update is called once per frame
    void Update()
    {

        if (targettingObject)
            PlanetTargetting();
        else
            FreeMoving();
    }

    void PlanetTargetting()
    {
        if(targettingObject && zooming)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetObject.transform.position, targetTotalDistance * (1f / zoomTime / 3f) * Time.deltaTime);
            cam.transform.localPosition = Vector3.MoveTowards(cam.transform.localPosition, new Vector3(0,0, defaultCamDistance), defaultCamDistance * (1f / zoomTime / 3f) * Time.deltaTime);
            if (transform.position == targetObject.transform.position)
            {
                cam.transform.localPosition = new Vector3(0, 0, defaultCamDistance);
                zooming = false;
                //to make it follow the planets or objects movements
                positionConstraint.AddSource(new ConstraintSource { sourceTransform = targetObject, weight = 1 });
                positionConstraint.translationAtRest = transform.position;
                positionConstraint.constraintActive = true;
            }
        }
    }

    void FreeMoving()
    {
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up) * moveAmount.y;
        Vector3 right = Vector3.ProjectOnPlane(transform.right, Vector3.up) * moveAmount.x;
        Vector3 movement = (forward + right).normalized * realSpeed;
        rb.AddForce(movement * Time.deltaTime * 1000f, ForceMode.Acceleration);
        targetPoint += rb.velocity * Time.deltaTime;
        //transform.position += new Vector3(moveAmount.x*Time.deltaTime*1000, 0, moveAmount.y * Time.deltaTime * 200); 
        if (zooming)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPoint, targetTotalDistance * (1f / zoomTime) * Time.deltaTime);
            if (transform.position == targetPoint)
            {
                zooming = false;
            }
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // read the value for the "move" action each event call
        moveAmount = context.ReadValue<Vector2>();
    }

    public void OnZoom(InputAction.CallbackContext context)
    {
        float zoomAmount = -NormalizeZoom(context.ReadValue<float>());
        if (zooming || looking || zoomAmount == 0f || (zoomAmount > 0 && currentStep == steps) || (zoomAmount < 0 && currentStep == 1))
            return;
        Vector2 mouseMovement = Mouse.current.position.ReadValue();
        zooming = true;
        if (zoomAmount > 0 && currentStep != steps)
            currentStep += 1;
        if (zoomAmount < 0 && currentStep != 1)
            currentStep -= 1;
        Vector3 moveDirection = GetNormalizedZoomDirection() * zoomAmount;
        float yDiff = (diff * ((float)currentStep / steps))-transform.position.y; //different in y position between the target and the cameras current position
        targetPoint = (transform.position + (moveDirection * (yDiff/moveDirection.y)) );
        targetTotalDistance = (targetPoint - transform.position).magnitude;
        realSpeed = speed * Mathf.Pow(stepSpeedMultiplier, Mathf.Abs(currentStep-1));
        Debug.Log(zoomAmount);
       
    }

    Vector3 GetNormalizedZoomDirection()
    {
        Vector2 mouseMovement = Mouse.current.position.ReadValue();
        Vector3 moveDirection = (cam.ScreenToWorldPoint(new Vector3(mouseMovement.x, mouseMovement.y, cam.nearClipPlane)) - transform.position).normalized;
        float angleUp = Vector3.Angle(moveDirection, Vector3.up);
        float angleDown = Vector3.Angle(moveDirection, -Vector3.up);

        // Determine if input is outside the cone
        if (angleUp > maxAngle && angleDown > maxAngle)
        {
            // Find the closest reference (up or down)
            Vector3 closestDir = (angleUp < angleDown) ? Vector3.up : -Vector3.up;

            // Project input onto the closest cone boundary 
            Vector3 projected = Vector3.ProjectOnPlane(moveDirection, closestDir); // Flatten perpendicular to up/down
            projected.Normalize(); // Ensure unit length

            // Rotate projected vector toward the closestDir by exactly 45°
            Quaternion rotation = Quaternion.AngleAxis(45, Vector3.Cross(closestDir, projected));
            return (rotation * closestDir).normalized * moveDirection.magnitude; // Keep original magnitude
        }
        return moveDirection;
    }

    public void OnLeftMouse(InputAction.CallbackContext context)
    {
        if(context.canceled)
        {
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            Physics.Raycast(ray, out RaycastHit hit);
            Debug.DrawRay(ray.origin, ray.direction * 1000, Color.red, 1f);
            if (hit.collider.tag == "Selectable")   
            {
                Debug.Log("Selected " + hit.collider.name);
                targetObject = hit.collider.transform;
                targettingObject = true;
                zooming = true;
            }
        }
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

        transform.localRotation = Quaternion.Euler(xRotation, yRotation, transform.localRotation.z);
    }


    float NormalizeZoom(float zoom)
    {
        if (zoom < -1)
            return -1;
        if(zoom > 1)
            return 1;
        return zoom;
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
            Gizmos.DrawSphere(new Vector3(transform.position.x, difference * ((float)i / (float)steps), transform.position.z), 1f);
        }

            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(targetPoint, 4f);
    }

    private void DrawGrid(float y)
    {
        float halfSize = 500 * 0.5f;
        Vector3 center = transform.position;

        for (float x = -halfSize; x <= halfSize; x += 50f)
        {
            Gizmos.DrawLine(new Vector3(center.x + x, y, center.z - halfSize),
                            new Vector3(center.x + x, y, center.z + halfSize));
        }

        for (float z = -halfSize; z <= halfSize; z += 50f)
        {
            Gizmos.DrawLine(new Vector3(center.x - halfSize, y, center.z + z),
                            new Vector3(center.x + halfSize, y, center.z + z));
        }
    }
}
