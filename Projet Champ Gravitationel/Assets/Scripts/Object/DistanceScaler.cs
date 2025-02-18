using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class DistanceScaler : MonoBehaviour
{
    private CameraController controller;
    private Transform camTransform; 
    public AtmosphereEffect effect;
    public DistanceScalerScriptableObject distanceScalerProfile;

    private float defaultScale;
    private float minDistance;
    private float maxDistance;
    private float maxScale;
    private float distanceDiff; //the difference in distance between the min and max scale

    bool scaling = true;

    void Start()
    {
        controller = SceneDefinition.instance.camController;
        defaultScale = transform.localScale.x; //we assume the x/y/z scale is the same, aka spheres with a radius
        if(!controller)
        {
            Debug.LogError("Controller not assigned to object");
            Destroy(this);
            
        }
        camTransform = controller.transform;
        if(!distanceScalerProfile)
        {
            Debug.LogError("Distance Scaler Profile is not assigned to Distance Scaler. Assigning Default Profile");
            distanceScalerProfile = ScriptableObject.CreateInstance<DistanceScalerScriptableObject>();
        }
        maxDistance = distanceScalerProfile.maxScaleDistance;
        minDistance = defaultScale * distanceScalerProfile.minScaleDistanceMult;
        if (minDistance > maxDistance) //the scaler wont be needed
        {
            Debug.LogError("Mindistance (" + minDistance + ") was higher than maxDistance (" + maxDistance + ")");
            Destroy(this);
        }
        distanceDiff = maxDistance - minDistance;
        maxScale = distanceScalerProfile.maxScale;

        //setup listeners
        controller.startScaling.AddListener(StartScaling);
        controller.stopScaling.AddListener(StopScaling);
    }

    // Update is called once per frame
    void Update()
    {
        if (!scaling)
            return;
        float distance = (camTransform.position-transform.position).magnitude;
        if(distance < minDistance)
        {
            transform.localScale = new UnityEngine.Vector3(defaultScale, defaultScale, defaultScale);
            if (effect)
                effect.planetRadius = defaultScale;
        }   
        else
        {
            float scale = Mathf.Lerp(defaultScale, maxScale, (distance-minDistance) / distanceDiff);
            transform.localScale = new UnityEngine.Vector3(scale, scale, scale);
            if (effect)
                effect.planetRadius = scale;
        }
    }

    public void StopScaling()
    {
        scaling = false;
        transform.localScale = new UnityEngine.Vector3(defaultScale, defaultScale, defaultScale);
        if (effect)
            effect.planetRadius = defaultScale;
    }

    public void StartScaling()
    {
        scaling = true;
    }
}
