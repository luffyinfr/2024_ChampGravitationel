using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;


public class PlanetManager : MonoBehaviour
{
    private double step = 900.0;
    private double stepMultiplier = 4.0;
    private double stepSliderMultiplier = 1.0;
    private bool bIsInPause = false;

    private List<Planet> planets;
    public GameObject sun = null;
    public List<GameObject> planetObjects;
    private double gravitationalConstant = 6.6743e-11;
    private int planetCount = 0;
    [SerializeField] private PlanetTagUIScript planetTagUIScript = null;

    private void Awake()
    {
        planets = new List<Planet>();
        planetCount = planetObjects.Count;

        //adding the sun separately
        if (sun)
        {
            ++planetCount;
            Planet sunPlanet = sun.GetComponent<Planet>();
            planets.Add(sunPlanet);
            planetObjects.Insert(0, Instantiate(sun, new UnityEngine.Vector3(ToUA1(sunPlanet.posX), ToUA1(sunPlanet.posY), ToUA1(sunPlanet.posZ)), UnityEngine.Quaternion.identity));
            planets[0] = planetObjects[0].GetComponent<Planet>();
            SceneDefinition.instance.SetSun(planetObjects[0].transform);
        }


        for (int i = sun ? 1: 0; i < planetCount; ++i)
        {
            Planet planet = planetObjects[i].GetComponent<Planet>();
            planets.Add(planet);
            if (planet.convertFunc == 0)
            {
                if (i == 4)
                {
                    planets[i].reference = planets[i - 1].transform;
                    planetObjects[i] = Instantiate(planetObjects[i], ToUAMo(planets[i]), UnityEngine.Quaternion.identity);
                }

                else
                    planetObjects[i] = Instantiate(planetObjects[i], new UnityEngine.Vector3(ToUA1(planet.posX), ToUA1(planet.posY), ToUA1(planet.posZ)), UnityEngine.Quaternion.identity);
            }
            else if (planet.convertFunc == 1)
                planetObjects[i] = Instantiate(planetObjects[i], new UnityEngine.Vector3(ToUA2(planet.posX), ToUA2(planet.posY), ToUA2(planet.posZ)), UnityEngine.Quaternion.identity);
            else
                planetObjects[i] = Instantiate(planetObjects[i], new UnityEngine.Vector3(ToUA3(planet.posX), ToUA3(planet.posY), ToUA3(planet.posZ)), UnityEngine.Quaternion.identity);
            planets[i] = planetObjects[i].GetComponent<Planet>();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < planetCount; ++i)
        {
            planets[i].SetAccel(CalculateAcceleration(i));
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void FixedUpdate()
    {
        if (bIsInPause)
            return;

        double stepCount = step * stepMultiplier * stepSliderMultiplier;
        double crtStep = 0.0;
        List<PlanetInfo> newInfo = new List<PlanetInfo>(new PlanetInfo[planetCount]);
        UnityEngine.Vector3 newPos = new UnityEngine.Vector3();
        int id = 0;
        while (stepCount > 0.0)
        {
            crtStep = step;
            stepCount -= crtStep;
            if (stepCount < 0.0)
                crtStep += stepCount;
            for (id = 0; id < planetCount; ++id)
            {
                newInfo[id] = planets[id].GetInfo();
                newInfo[id] = GetNextPos(id, crtStep, newInfo[id]);

                planets[id].SetInfo(newInfo[id]);
            }

            for (id = 0; id < planetCount; ++id)
            {
                newInfo[id] = GetNextAccel(id, newInfo[id]);
                newInfo[id] = GetNextVel(id, crtStep, newInfo[id]);

                planets[id].SetInfo(newInfo[id]);
            }
        }
        for (id = 0; id < planetCount; ++id)
        {
            if (planets[id].convertFunc == 0)
            {
                if (planets[id].reference)
                    newPos = ToUAMo(planets[id]);

                else
                    newPos = new UnityEngine.Vector3(ToUA1(planets[id].posX), ToUA1(planets[id].posY), ToUA1(planets[id].posZ));
            }

            else if (planets[id].convertFunc == 1)
                newPos = new UnityEngine.Vector3(ToUA2(planets[id].posX), ToUA2(planets[id].posY), ToUA2(planets[id].posZ));

            else
                newPos = new UnityEngine.Vector3(ToUA3(planets[id].posX), ToUA3(planets[id].posY), ToUA3(planets[id].posZ));

            planetObjects[id].transform.position = newPos;
        }
    }

    private PlanetInfo GetNextPos(int planetIndex, double _step, PlanetInfo info)
    {
        double delta2half = _step * _step * 0.5f;

        info.posX += info.velX * _step + info.accelX * delta2half;
        info.posY += info.velY * _step + info.accelY * delta2half;
        info.posZ += info.velZ * _step + info.accelZ * delta2half;

        return info;
    }

    private PlanetInfo GetNextAccel(int planetIndex, PlanetInfo info)
    {
        Vector3Do newAccel = CalculateAcceleration(planetIndex);

        info.oldAccelX = info.accelX; info.accelX = newAccel.x;
        info.oldAccelY = info.accelY; info.accelY = newAccel.y;
        info.oldAccelZ = info.accelZ; info.accelZ = newAccel.z;

        return info;
    }

    private PlanetInfo GetNextVel(int planetIndex, double _step, PlanetInfo info)
    {
        double deltahalf = _step * 0.5f;

        info.velX += (info.oldAccelX + info.accelX) * deltahalf;
        info.velY += (info.oldAccelY + info.accelY) * deltahalf;
        info.velZ += (info.oldAccelZ + info.accelZ) * deltahalf;

        return info;
    }

    private Vector3Do CalculateAcceleration(int currentPlanet)
    {
        Vector3Do result = new Vector3Do();
        PlanetInfo info;
        double mass = 0.0;
        double resultX = 0.0, resultY = 0.0, resultZ = 0.0;
        double currentPosX = planets[currentPlanet].posX;
        double currentPosY = planets[currentPlanet].posY;
        double currentPosZ = planets[currentPlanet].posZ;
        double distVecX = 0.0, distVecY = 0.0, distVecZ = 0.0;
        double norm = 0.0, norm3 = 0.0;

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

    private Vector3Do CalculateAcceleration(Vector3Do pos, bool sun = false)
    {
        Vector3Do result = new Vector3Do();
        PlanetInfo info;
        double mass = 0.0;
        double resultX = 0.0, resultY = 0.0, resultZ = 0.0;
        double currentPosX = pos.x;
        double currentPosY = pos.y;
        double currentPosZ = pos.z;
        double distVecX = 0.0, distVecY = 0.0, distVecZ = 0.0;
        double norm = 0.0, norm3 = 0.0;

        for (int i = sun ? 0: 1; i < planetCount; ++i)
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

        result.x = resultX; result.y = resultY; result.z = resultZ;
        return result;
    }

    #region Convert Functions
    public static float ToUA1(double dist) // unite astronomique (distance)
    {
        return (float)(dist / 1.495978707e8 * 4);
    }

    public static Vector3 ToUAMo(Planet moon) // unite astronomique (distance)
    {
        Vector3 moonPos = new Vector3(ToUA1(moon.posX), ToUA1(moon.posY), ToUA1(moon.posZ));
        Vector3 dir = moonPos - moon.reference.position;

        return moonPos + 15 * dir;
    }

    public static float ToUA2(double dist) // unite astronomique (distance)
    {
        return (float)(dist / 1.495978707e9 * 20);
    }

    public static float ToUA3(double dist) // unite astronomique (distance)
    {
        return (float)(dist / 1.495978707e9 * 15);
    }

    public static float InvertUA(double dist) // unite astronomique (distance)
    {
        return (float)(dist * 1.495978707e8 / 3f);
    }

    public static double ToM1(float dist) // metre (distance)
    {
        return dist * 1.495978707e8 * 0.25;
    }

    public static double ToM2(float dist) // metre (distance)
    {
        return dist * 1.495978707e8 * 0.05;
    }

    public static double ToM3(float dist) // metre (distance)
    {
        return dist * 1.495978707e8 / 15;
    }

    public static double InvertM(float dist) // metre (distance)
    {
        return dist / 1.495978707e8 / 3f;
    }

    public static float ToMA(double mass) // masse astronomique (masse)
    {
        return (float)(mass / 5.972e24);
    }

    public static float InvertMA(double mass) // masse astronomique (masse)
    {
        return (float)(mass * 5.972e24);
    }

    public static double ToKg(float mass) // kilo gramme (masse)
    {
        return mass * 5.972e24;
    }

    public static double InvertKg(float mass) // kilo gramme (masse)
    {
        return mass / 5.972e24;
    }

    public static float ToVA(double vel) // vitesse astronomique (vitesse)
    {
        return (float)(vel / 1.0e3);
    }

    public static float InvertVA(double vel) // vitesse astronomique (vitesse)
    {
        return (float)(vel * 1.0e3);
    }

    public static double ToKms(float vel) // kilom�tre par seconde (vitesse)
    {
        return vel * 1.0e3;
    }

    public static double InvertKms(float vel) // kilom�tre par seconde (vitesse)
    {
        return vel / 1.0e3;
    }

    public static UnityEngine.Vector3 ToVec3(float num)
    {
        UnityEngine.Vector3 result = new UnityEngine.Vector3(num, num, num);
        return result;
    }
    #endregion

    public void OnCrtStepValueChange(float _value)
    {
        stepSliderMultiplier = _value;
    }

    public void OnPauseChanged(bool _isPaused)
    {
        bIsInPause = _isPaused;
    }

    public void CreateNewPlanet(GameObject _planet, CreatePlanetInfo _planetInfo)
    {
        GameObject newPlanet = Instantiate(_planet, new UnityEngine.Vector3(ToUA1(_planetInfo.posX), 0f, ToUA1(_planetInfo.posZ)), Quaternion.identity);
        planetObjects.Add(newPlanet);
        Planet newPlanetScript = newPlanet.GetComponent<Planet>();
        newPlanetScript.SetPlanetInfo(_planetInfo);
        planets.Add(newPlanetScript);
        planets[^1].SetAccel(CalculateAcceleration(planetCount));
        planetTagUIScript.CreateNewTag(newPlanet);
        ++planetCount;
    }
}