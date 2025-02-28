using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public struct Vector3Do
{
    public double x, y, z;

    public Vector3Do(double _x, double _y, double _z)
    {
        x = _x; y = _y; z = _z;
    }
}

public struct PlanetInfo
{
    public double posX, posY, posZ, velX, velY, velZ, accelX, accelY, accelZ, oldAccelX, oldAccelY, oldAccelZ;
}

public struct CreatePlanetInfo
{
    public string name;
    public double posX, posZ, dirX, dirZ, mass, speed, radius;
}
