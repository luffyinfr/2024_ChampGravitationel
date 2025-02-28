using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public struct Vector3Do
{
    public double x, y, z;

    public Vector3Do(double v1, double v2, double v3) : this()
    {
        this.x = v1;
        this.y = v2;
        this.z = v3;
    }

    public Vector3Do Normalize()
    {
        double norm = Math.Sqrt(this.x * this.x + this.y * this.y + this.z * this.z);
        return new Vector3Do(this.x / norm, this.y / norm, this.z / norm);
    }

    public Vector3Do Add(Vector3Do _vec)
    {
        return new Vector3Do(this.x + _vec.x, this.y + _vec.y, this.z + _vec.z);
    }
}

[System.Serializable]
public struct PlanetFirstInfo
{
    public string name;
    public double posX, posY, posZ, velX, velY, velZ, mass;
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
