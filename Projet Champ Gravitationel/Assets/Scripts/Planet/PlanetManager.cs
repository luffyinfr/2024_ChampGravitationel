using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;


public class PlanetManager : MonoBehaviour
{
    public double minStep = 3600.0;
    public double maxStep = 4000.0;
    private double crtStep = 3600.0;
    private bool bIsInPause = false;

    private List<Planet> planets;
    public GameObject sun;
    public List<GameObject> planetObjects;
    private double gravitationalConstant = 6.6743e-11;
    private static float radiusExponent = Mathf.Log10(100.0f) / Mathf.Log10(696342f / 6378.137f);
    private int planetCount = 0;
    [SerializeField] private PlanetTagUIScript planetTagUIScript = null;

    private void Awake()
    {
        crtStep = minStep;

        planets = new List<Planet>();
        radiusExponent = Mathf.Log10(100.0f) / Mathf.Log10(696342f / 6378.137f);

        planetCount = planetObjects.Count;

        //adding the sun separately
        Planet sunScript = sun.GetComponent<Planet>();
        planetObjects.Add(Instantiate(sun, new UnityEngine.Vector3(ToUA(sunScript.posX), ToUA(sunScript.posY), ToUA(sunScript.posZ)), UnityEngine.Quaternion.identity));
        SceneDefinition.instance.SetSun(planetObjects[^1].transform);

        for (int i = 0; i < planetCount; ++i)
        {
            planets.Add(planetObjects[i].GetComponent<Planet>());
            planetObjects[i] = Instantiate(planetObjects[i], new UnityEngine.Vector3(ToUA(planets[^1].posX), ToUA(planets[^1].posY), ToUA(planets[^1].posZ)), UnityEngine.Quaternion.identity);
            planets[i] = planetObjects[i].GetComponent<Planet>();
        }

        planets.Add(planetObjects[planetCount].GetComponent<Planet>());
        ++planetCount;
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

        List<PlanetInfo> newInfo = new List<PlanetInfo>(new PlanetInfo[planetCount]);
        UnityEngine.Vector3 newPos = new UnityEngine.Vector3();
        int id = 0;

        for (; id < planetCount; ++id)
        {
            newInfo[id] = planets[id].GetInfo();
            newInfo[id] = GetNextPos(id, crtStep, newInfo[id]);

            newPos = new UnityEngine.Vector3(ToUA(newInfo[id].posX), ToUA(newInfo[id].posY), ToUA(newInfo[id].posZ));
            planetObjects[id].transform.position = newPos;
            planets[id].SetInfo(newInfo[id]);
        }

        id = 0;

        for (; id < planetCount; ++id)
        {
            newInfo[id] = GetNextAccel(id, crtStep, newInfo[id]);
            newInfo[id] = GetNextVel(id, crtStep, newInfo[id]);

            planets[id].SetInfo(newInfo[id]);
        }
    }

    private PlanetInfo GetNextPos(int planetIndex, double crtStep, PlanetInfo info)
    {
        double delta2half = crtStep * crtStep * 0.5f;

        info.posX += info.velX * crtStep + info.accelX * delta2half;
        info.posY += info.velY * crtStep + info.accelY * delta2half;
        info.posZ += info.velZ * crtStep + info.accelZ * delta2half;

        return info;
    }

    private PlanetInfo GetNextAccel(int planetIndex, double crtStep, PlanetInfo info)
    {
        Vector3Do newAccel = CalculateAcceleration(planetIndex);

        info.oldAccelX = info.accelX; info.accelX = newAccel.x;
        info.oldAccelY = info.accelY; info.accelY = newAccel.y;
        info.oldAccelZ = info.accelZ; info.accelZ = newAccel.z;

        return info;
    }

    private PlanetInfo GetNextVel(int planetIndex, double crtStep, PlanetInfo info)
    {
        double deltahalf = crtStep * 0.5f;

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

    #region Convert Functions
    public static float ToUA(double dist) // unit� astronomique (distance)
    {
        return (float)(dist / 1.495978707e8 * 3f);
    }

    public static double ToM(float dist) // metre (distance)
    {
        return dist * 1.495978707e11;
    }

    public static float ToMA(double mass) // masse astronomique (masse)
    {
        return (float)(mass / 5.972e24);
    }

    public static double ToKg(float mass) // kilo gramme (masse)
    {
        return mass * 5.972e24;
    }

    public static float ToVA(double vel) // vitesse astronomique (vitesse)
    {
        return (float)(vel / 1.0e3);
    }

    public static double ToKms(float vel) // kilom�tre par seconde (vitesse)
    {
        return vel * 1.0e3;
    }

    public static float ToRA(float radius) // radius astronomique (radius)
    {
        double exponent = Mathf.Log10(10.0f) / Mathf.Log10(696342f / 6378.137f);

        return 100.0f * Mathf.Pow(radius / 6378.137f, radiusExponent);
    }

    public static float ToRad(float radius) // radius (radius)
    {
        return Mathf.Pow(radius, (float)(1.0 / radiusExponent));
    }

    public static UnityEngine.Vector3 ToVec3(float num)
    {
        UnityEngine.Vector3 result = new UnityEngine.Vector3(num, num, num);
        return result;
    }
    #endregion

    public void OnCrtStepValueChange(float _value)
    {
        crtStep = math.lerp(minStep, maxStep, (double)_value);
    }

    public void OnPauseChanged(bool _isPaused)
    {
        bIsInPause = _isPaused;
    }

    public void CreateNewPlanet(GameObject _planet, CreatePlanetInfo _planetInfo)
    {
        GameObject newPlanet = Instantiate(_planet, _planetInfo.scenePos, Quaternion.identity);
        planetObjects.Add(newPlanet);
        Planet newPlanetScript = newPlanet.GetComponent<Planet>();
        newPlanetScript.SetPlanetInfo(_planetInfo);
        planets.Add(newPlanetScript);
        planetTagUIScript.CreateNewTag(newPlanet);
        ++planetCount;
    }
}