using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public float maxY = 10;
    public float minY = 0;

    public float zoomStrenght = 10;

    private Vector2 moveAmount = Vector2.zero;
    private Camera cam;

    // Start is called before the first frame update
    void Start()
    {
        cam = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(moveAmount.x*Time.deltaTime*1000, 0, moveAmount.y * Time.deltaTime * 200); 
        
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // read the value for the "move" action each event call
        moveAmount = context.ReadValue<Vector2>();
    }

    public void OnZoom(InputAction.CallbackContext context)
    {
        float zoomAmount = NormalizeZoom(context.ReadValue<float>());
        Vector2 mouseMovement = Mouse.current.position.ReadValue();
        Vector3 movement = (cam.ScreenToWorldPoint(new Vector3(mouseMovement.x, mouseMovement.y, cam.nearClipPlane)) - transform.position) * zoomAmount * zoomStrenght;
        Debug.Log(movement);
        transform.position += movement;
        if(transform.position.y > maxY) 
            transform.position = new Vector3(transform.position.x, maxY, transform.position.z);
        if (transform.position.y < minY)
            transform.position = new Vector3(transform.position.x, minY, transform.position.z);
    }

    float NormalizeZoom(float zoom)
    {
        if (zoom < -1)
            return -1;
        if(zoom > 1)
            return 1;
        return zoom;
    }
}
