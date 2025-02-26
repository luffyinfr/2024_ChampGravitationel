using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEditor.PackageManager;
using UnityEngine;

public class Planet : MonoBehaviour
{
    public PlanetFirstInfo firstInfo;

    public double posX = 0.0, posY = 0.0, posZ = 0.0;
    public double velX = 0.0, velY = 0.0, velZ = 0.0;
    public double accelX = 0.0, accelY = 0.0, accelZ = 0.0;
    public double oldAccelX = 0.0, oldAccelY = 0.0, oldAccelZ = 0.0;
    public double mass = 0.0;
    public string _name = "None";

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {
    }

    public void Init(PlanetFirstInfo infos)
    {
        firstInfo = infos;

        _name = firstInfo.name;
        mass = firstInfo.mass;

        posX = firstInfo.posX;
        posY = firstInfo.posY;
        posZ = firstInfo.posZ;

        velX = firstInfo.velX;
        velY = firstInfo.velY;
        velZ = firstInfo.velZ;
    }

    public void SetAccel(Vector3Do newAccel)
    {
        accelX = newAccel.x;
        accelY = newAccel.y;
        accelZ = newAccel.z;
    }

    public void SetInfo(PlanetInfo newInfo)
    {
        posX = newInfo.posX;
        posY = newInfo.posY;
        posZ = newInfo.posZ;

        velX = newInfo.velX;
        velY = newInfo.velY;
        velZ = newInfo.velZ;

        oldAccelX = newInfo.oldAccelX;
        oldAccelY = newInfo.oldAccelY;
        oldAccelZ = newInfo.oldAccelZ;

        accelX = newInfo.accelX;
        accelY = newInfo.accelY;
        accelZ = newInfo.accelZ;
    }

    public PlanetInfo GetInfo()
    {
        PlanetInfo info;
        info.posX = posX; info.posY = posY; info.posZ = posZ;
        info.velX = velX; info.velY = velY; info.velZ = velZ;
        info.accelX = accelX; info.accelY = accelY; info.accelZ = accelZ;
        info.oldAccelX = oldAccelX; info.oldAccelY = oldAccelY; info.oldAccelZ = oldAccelZ;

        return info;
    }

    public void SetPlanetInfo(CreatePlanetInfo _cpi)
    {
        _name = _cpi.name;
        mass = _cpi.mass;
        posX = _cpi.posX;
        posY = 0f;
        posZ = _cpi.posZ;
        velX = _cpi.dirX * _cpi.speed;
        velY = 0f;
        velZ = _cpi.dirZ * _cpi.speed;
        firstInfo.radius = (float)_cpi.radius;
    }
}
