using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;


public class PlanetManager : MonoBehaviour
{
    //public Planet planetScript;
    //public List<PlanetFirstInfo> planetFirstInfos;
    public double step = 3600.0;

    
    //private List<List<PlanetInfo>> planetInfos;
    private List<Planet> planets;
    public GameObject sun;
    public List<GameObject> planetObjects;
    private double gravitationalConstant = 6.6743e-11;
    private float radiusExponent;
    private int planetCount = 0;
    //private bool play = false;

    public ArrowRenderer arrowRenderer;

    private void Awake()
    {
        //planetInfos = new List<List<PlanetInfo>>();
        planets = new List<Planet>();
        //planetObjects = new List<GameObject>();
        radiusExponent = Mathf.Log10(100.0f) / Mathf.Log10(696342f / 6378.137f);

        //PlanetFirstInfo currentInfo;
        planetCount = planetObjects.Count+1;

        //adding the sun separately
        Planet sunPlanet = sun.GetComponent<Planet>();
        planets.Add(sunPlanet);
        planetObjects.Insert(0, Instantiate(sun, new UnityEngine.Vector3(ToUA(sunPlanet.posX), ToUA(sunPlanet.posY), ToUA(sunPlanet.posZ)), UnityEngine.Quaternion.identity));
        planets[0] = planetObjects[0].GetComponent<Planet>();
        SceneDefinition.instance.SetSun(planetObjects[0].transform);

        for (int i = 1; i < planetCount; ++i)
        {
            Planet planet = planetObjects[i].GetComponent<Planet>();
            planets.Add(planet);
            planetObjects[i] = Instantiate(planetObjects[i], new UnityEngine.Vector3(ToUA(planet.posX), ToUA(planet.posY), ToUA(planet.posZ)), UnityEngine.Quaternion.identity);
            planets[i] = planetObjects[i].GetComponent<Planet>();

            //planetInfos.Add(new List<PlanetInfo>());
            //currentInfo = planetFirstInfos[i];

            //planetObjects.Add();
            //planetObjects[i].transform.localScale = ToVec3(ToRA(currentInfo.radius));
        }

        arrowRenderer.SetPlanetCount(planetCount);  
        arrowRenderer.SetupPlanetPosBuffer(GetPlanetPos());
        arrowRenderer.SetupPlanetMass(GetPlanetMass());
        arrowRenderer.SetGravitationalConstant((float)gravitationalConstant);
    }

    // Start is called before the first frame update
    void Start()
    {
        //for (int i = 0; i < planetCount; ++i)
        //{
        //    planets.Add(planetObjects[i].GetComponent<Planet>());
        //    planets[i].Init(planetFirstInfos[i]);
        //    //planetInfos[i].Add(planets[i].GetInfo());
        //}

        for (int i = 0; i < planetCount; ++i)
        {
            planets[i].SetAccel(CalculateAcceleration(i));
            //planetInfos[i].Add(planets[i].GetInfo());
        }
    }

    // Update is called once per frame
    void Update()
    {
        arrowRenderer.SendPlanetPosition(GetPlanetPos()); //update planet positions
        //for (int i = 0; i < planetCount; ++i)
        //    planetInfos[i].Add(GetNextInfo(i, step));
    }

    private void FixedUpdate()
    {
        //if (Input.GetMouseButtonDown(0))
        //    play = true;

        //if (play)
        //{
        //    for (int i = 0; i < planetCount; ++i)
        //    {
        //        UnityEngine.Vector3 newPos = new UnityEngine.Vector3();
        //        newPos.x = ToUA(planetInfos[i][5].posX); newPos.y = ToUA(planetInfos[i][5].posY); newPos.z = ToUA(planetInfos[i][5].posZ);
        //        planetObjects[i].transform.position = newPos;

        //        for (int j = 0; j < 6; ++j)
        //            planetInfos[i].RemoveAt(j);
        //    }
        //}

        List<PlanetInfo> test = new List<PlanetInfo>();
        UnityEngine.Vector3 newPos = new UnityEngine.Vector3();

        for (int i = 0; i < planetCount; ++i)
        {
            test.Add(GetNextInfo(i, step));
            planetObjects[i].transform.position = newPos;
        }

        for (int i = 0; i < planetCount; ++i)
        {
            planets[i].SetInfo(test[i]);
            newPos = new UnityEngine.Vector3(ToUA(test[i].posX), ToUA(test[i].posY), ToUA(test[i].posZ));
            planetObjects[i].transform.position = newPos;
        }
    }

    private PlanetInfo GetNextInfo(int planetIndex, double step)
    {
        PlanetInfo newInfo = planets[planetIndex].GetInfo();
        Vector3Do newAccel = CalculateAcceleration(planetIndex);

        double delta2half = step * step * 0.5f;
        double deltahalf = step * 0.5f;

        newInfo.posX += newInfo.velX * step + newInfo.accelX * delta2half;
        newInfo.oldAccelX = newInfo.accelX; newInfo.accelX = newAccel.x;
        newInfo.velX += (newInfo.oldAccelX + newInfo.accelX) * deltahalf;

        newInfo.posY += newInfo.velY * step + newInfo.accelY * delta2half;
        newInfo.oldAccelY = newInfo.accelY; newInfo.accelY = newAccel.y;
        newInfo.velY += (newInfo.oldAccelY + newInfo.accelY) * deltahalf;

        newInfo.posZ += newInfo.velZ * step + newInfo.accelZ * delta2half;
        newInfo.oldAccelZ = newInfo.accelZ; newInfo.accelZ = newAccel.z;
        newInfo.velZ += (newInfo.oldAccelZ + newInfo.accelZ) * deltahalf;

        return newInfo;
    }

    private Vector3Do CalculateAcceleration(int currentPlanet)
    {
        Vector3Do result = new Vector3Do();
        PlanetInfo info;
        double mass = 0.0;
        double resultX = 0.0;
        double resultY = 0.0;
        double resultZ = 0.0;
        double currentPosX = planets[currentPlanet].posX;
        double currentPosY = planets[currentPlanet].posY;
        double currentPosZ = planets[currentPlanet].posZ;
        double distVecX = 0.0;
        double distVecY = 0.0;
        double distVecZ = 0.0;
        double norm = 0.0;
        double norm3 = 0.0;

        for (int i = 0; i < planetCount; ++i)
        {
            if (i != currentPlanet)
            {
                info = planets[i].GetInfo();
                mass = planets[i].mass;

                distVecX = info.posX - currentPosX;
                distVecY = info.posY - currentPosY;
                distVecZ = info.posZ - currentPosZ;
                norm = distVecX * distVecX + distVecY * distVecY + distVecZ * distVecZ;
                norm3 = norm * Math.Sqrt(norm);

                resultX += gravitationalConstant * mass * distVecX / norm3;
                resultY += gravitationalConstant * mass * distVecY / norm3;
                resultZ += gravitationalConstant * mass * distVecZ / norm3;
            }
        }

        result.x = resultX; result.y = resultY; result.z = resultZ;
        return result;
    }

    private UnityEngine.Vector3 GetAccelerationForPoint(UnityEngine.Vector3 pos)
    {
        UnityEngine.Vector3 result = new UnityEngine.Vector3();
        PlanetInfo info;
        double mass = 0.0;
        double resultX = 0.0;
        double resultY = 0.0;
        double resultZ = 0.0;
        double currentPosX = ToM(pos.x);
        double currentPosY = ToM(pos.y);
        double currentPosZ = ToM(pos.z);
        double distVecX = 0.0;
        double distVecY = 0.0;
        double distVecZ = 0.0;
        double norm = 0.0;
        double norm3 = 0.0;

        /*
         * ill need to make this in the compute shader
        RWStructuredBuffer<float4> to replace the current pos(Loose precision but gain efficiency)
        for the planet info:
        - RWStructuredBuffer<float4> for the planet's positions
        - a float for the gravitational constant
        - RWStructuredBuffer<float> for the mass for each planet
        - functions to replicate the ToUA and ToM functions
        */



        for (int i = 0; i < planetCount; ++i)
        {

            info = planets[i].GetInfo();
            mass = planets[i].mass;

            distVecX = info.posX - currentPosX;
            distVecY = info.posY - currentPosY;
            distVecZ = info.posZ - currentPosZ;
            norm = distVecX * distVecX + distVecY * distVecY + distVecZ * distVecZ;
            norm3 = norm * Math.Sqrt(norm);

            resultX += gravitationalConstant * mass * distVecX / norm3;
            resultY += gravitationalConstant * mass * distVecY / norm3;
            resultZ += gravitationalConstant * mass * distVecZ / norm3;
        }

        result.x = ToUA(resultX); result.y = ToUA(resultY); result.z = ToUA(resultZ);
        return result;
    }

    private UnityEngine.Vector3 GetAccelerationForPointPlanet(UnityEngine.Vector3 pos, int planetId)
    {
        UnityEngine.Vector3 result = new UnityEngine.Vector3();
        PlanetInfo info;
        double mass = 0.0;
        double resultX = 0.0;
        double resultY = 0.0;
        double resultZ = 0.0;
        double currentPosX = ToM(pos.x);
        double currentPosY = ToM(pos.y);
        double currentPosZ = ToM(pos.z);
        double distVecX = 0.0;
        double distVecY = 0.0;
        double distVecZ = 0.0;
        double norm = 0.0;
        double norm3 = 0.0;


        info = planets[planetId].GetInfo();
        mass = planets[planetId].mass;

        distVecX = info.posX - currentPosX;
        distVecY = info.posY - currentPosY;
        distVecZ = info.posZ - currentPosZ;
        norm = distVecX * distVecX + distVecY * distVecY + distVecZ * distVecZ;
        norm3 = norm * Math.Sqrt(norm);

        resultX += gravitationalConstant * mass * distVecX / norm3;
        resultY += gravitationalConstant * mass * distVecY / norm3;
        resultZ += gravitationalConstant * mass * distVecZ / norm3;

        result.x = ToUA(resultX); result.y = ToUA(resultY); result.z = ToUA(resultZ);
        return result;
    }

    public UnityEngine.Vector4[] GetPlanetPos()
    {
        UnityEngine.Vector4[] result = new UnityEngine.Vector4[planetCount];
        int a = 0;
        PlanetInfo info;
        foreach(Planet planet in planets)
        {
            info = planet.GetInfo();
            result[a] = new UnityEngine.Vector4((float)info.posX, (float)info.posY, (float)info.posZ);
            a++;
        }
        return result;
    }

    public UnityEngine.Vector3 GetPlanetSize(int id) 
    {
        if(id < planetCount)
        {
            return planetObjects[id].transform.localScale;
        }
        Debug.LogError("Planet id out of range");
        return UnityEngine.Vector3.one;
    }

    //returns the global position of one planet
    public UnityEngine.Vector3 GetPlanetPos(int id)
    {
        if (id < planetCount)
        {
            return planetObjects[id].transform.position;
        }
        Debug.LogError("Planet id out of range");
        return UnityEngine.Vector3.zero;
    }

    public float[] GetPlanetMass()
    {
        float[] result = new float[planetCount];
        int a = 0;
        foreach (Planet planet in planets)
        {
            result[a] = (float)planet.mass;
            a++;
        }
        return result;
    }



    //Reel a Unity
    public float ToUA(double dist) // unité astronomique (distance)
    {
        return (float)(dist / 1.495978707e8 * 3f);
    }

    //Unity a Reel
    public double ToM(float dist) // metre (distance)
    {
        return dist * 1.495978707e8 * 3f;
    }

    public float ToMA(double mass) // masse astronomique (masse)
    {
        return (float)(mass / 5.972e24);
    }

    public double ToKg(float mass) // kilo gramme (masse)
    {
        return mass * 5.972e24;
    }

    public float ToVA(double vel) // vitesse astronomique (vitesse)
    {
        return (float)(vel / 1.0e3);
    }

    public double ToKms(float vel) // kilomètre par seconde (vitesse)
    {
        return vel * 1.0e3;
    }

    public float ToRA(float radius) // radius astronomique (radius)
    {
        double exponent = Mathf.Log10(10.0f) / Mathf.Log10(696342f / 6378.137f);

        return 100.0f * Mathf.Pow(radius / 6378.137f, radiusExponent);
    }

    public float ToRad(float radius) // radius (radius)
    {
        return Mathf.Pow(radius, (float)(1.0 / radiusExponent));
    }

    public UnityEngine.Vector3 ToVec3(float num)
    {
        UnityEngine.Vector3 result = new UnityEngine.Vector3(num, num, num);
        return result;
    }
}
