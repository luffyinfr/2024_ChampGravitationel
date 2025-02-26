using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public struct Vector3Do
{
    public double x, y, z;
}

[System.Serializable]
public struct PlanetFirstInfo
{
    public string name;
    public double posX, posY, posZ, velX, velY, velZ, mass;
    public float radius;
}

public struct PlanetInfo
{
    public double posX, posY, posZ, velX, velY, velZ, accelX, accelY, accelZ, oldAccelX, oldAccelY, oldAccelZ;
}

public struct CreatePlanetInfo
{
    public string name;
    public double posX, posZ, dirX, dirZ, mass, speed, radius;
    public Vector3 scenePos;
}
