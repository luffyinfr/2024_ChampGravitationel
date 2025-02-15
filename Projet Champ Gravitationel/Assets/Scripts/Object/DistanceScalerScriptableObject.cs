using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Distance Scaling Profile", menuName = "ScriptableObjects/DistanceScalingScriptableObject", order = 1)]
public class DistanceScalerScriptableObject : ScriptableObject
{
    //the maximum scale an object can attain with the scaler
    public float maxScale = 1000f;

    //the distance at which an object will reach the max scale
    public float maxScaleDistance = 10000f;

    //the distance multiplier from its scale by which the object will have its normal size
    public float minScaleDistanceMult = 5f;
}
