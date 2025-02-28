using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;


public class PlanetManager : MonoBehaviour
{
    private double step = 900.0;
    private double stepMultiplier = 4.0;
    private double stepSliderMultiplier = 1.0;
    private bool bIsInPause = false;

    private List<Planet> planets;
    public GameObject sun;
    public List<GameObject> planetObjects;
    private double gravitationalConstant = 6.6743e-11;
    private static float radiusExponent = Mathf.Log10(100.0f) / Mathf.Log10(696342f / 6378.137f);
    private int planetCount = 0;
    [SerializeField] private PlanetTagUIScript planetTagUIScript = null;

    public ArrowRenderer arrowRenderer;

    private void Awake()
    {
        planets = new List<Planet>();
        radiusExponent = Mathf.Log10(100.0f) / Mathf.Log10(696342f / 6378.137f);

        planetCount = planetObjects.Count+1;

        //adding the sun separately
        Planet sunPlanet = sun.GetComponent<Planet>();
        planets.Add(sunPlanet);
        planetObjects.Insert(0, Instantiate(sun, new UnityEngine.Vector3(ToUA(sunPlanet.posX), ToUA(sunPlanet.posY), ToUA(sunPlanet.posZ)), UnityEngine.Quaternion.identity));
        planets[0] = planetObjects[0].GetComponent<Planet>();
        planets[0].id = 0;
        SceneDefinition.instance.SetSun(planetObjects[0].transform);

        for (int i = 1; i < planetCount; ++i)
        {
            Planet planet = planetObjects[i].GetComponent<Planet>();
            planets.Add(planet);
            planetObjects[i] = Instantiate(planetObjects[i], new UnityEngine.Vector3(ToUA(planet.posX), ToUA(planet.posY), ToUA(planet.posZ)), UnityEngine.Quaternion.identity);
            planets[i] = planetObjects[i].GetComponent<Planet>();
            planets[i].id = i;
        }

        arrowRenderer.SetPlanetCount(planetCount);  
        arrowRenderer.SetupPlanetPosBuffer(GetPlanetPos());
        arrowRenderer.SetupPlanetMass(GetPlanetMass());
        arrowRenderer.SetGravitationalConstant((float)gravitationalConstant);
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
        arrowRenderer.SendPlanetPosition(GetPlanetPos()); //update planet positions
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
            newPos = new UnityEngine.Vector3(ToUA(planets[id].posX), ToUA(planets[id].posY), ToUA(planets[id].posZ));
            planetObjects[id].transform.position = newPos;
        }

        for (id = 0; id < planetCount; ++id)
        {
            if (!planets[id].drawFieldLine)
            {
                planets[id].ShowLineRenderer(false);
                return;
            }
            else
            {
                planets[id].ShowLineRenderer(true);
                for (int line = 0; line < planets[id].nbLines; ++line)
                {
                    float theta = line * (2f * (float)Math.PI / (float)planets[id].nbLines);
                    Vector3 offset = new Vector3(Mathf.Cos(theta) * planets[id].transform.localScale.z, 0, Mathf.Sin(theta) * planets[id].transform.localScale.z);
                    FieldLine(planets[id], 2, line, new Vector3(planetObjects[id].transform.position.x + offset.x, planetObjects[id].transform.position.y + offset.y, planetObjects[id].transform.position.z + offset.z));
                }
            }
        }
    }

    void FieldLine(Planet _planetScript, int _planetIndex, int _planetLineIndex, Vector3 _startPos)
    {
        if (!_planetScript)
            return;

        Vector3[] posList = new Vector3[_planetScript.nbLines];
        posList[0] = _startPos;

        double segmentSize = 50.0;
        Vector3Do dir;
        Vector3Do dirNorm;
        Vector3Do crtPos = new Vector3Do(_startPos.x, _startPos.y, _startPos.z);
        for (int i = 1; i < _planetScript.nbLines; i++)
        {
            dirNorm = CalculateAcceleration(new Vector3Do(ToM(posList[i - 1].x), ToM(posList[i - 1].y), ToM(posList[i - 1].z)), _planetIndex).Normalize();
            dir = new Vector3Do(-dirNorm.x * segmentSize, -dirNorm.y * segmentSize, -dirNorm.z * segmentSize);
            crtPos = crtPos.Add(dir);
            posList[i] = new UnityEngine.Vector3((float)crtPos.x, (float)crtPos.y, (float)crtPos.z);
        }
        _planetScript.linesRenderer[_planetLineIndex].positionCount = _planetScript.nbLines;
        _planetScript.linesRenderer[_planetLineIndex].SetPositions(posList);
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

    private Vector3Do CalculateAcceleration(Vector3Do pos, int currentPlanet, bool sun = false)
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

        for (int i = 0; i < planetCount - 1; ++i) // TODO Changer pour avoir le soleil, retirer le -1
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
    public static float ToUA(double dist) // unit� astronomique (distance)
    {
        return (float)(dist / 1.495978707e8 * 3f);
    }

    public static double ToM(float dist) // metre (distance)
    {
        return dist * 1.495978707e8 / 3f;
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

    public static UnityEngine.Vector3 ToVec3(float num)
    {
        UnityEngine.Vector3 result = new UnityEngine.Vector3(num, num, num);
        return result;
    }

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
        GameObject newPlanet = Instantiate(_planet, new UnityEngine.Vector3(ToUA(_planetInfo.posX), 0f, ToUA(_planetInfo.posZ)), Quaternion.identity);
        planetObjects.Add(newPlanet);
        Planet newPlanetScript = newPlanet.GetComponent<Planet>();
        newPlanetScript.SetPlanetInfo(_planetInfo);
        planets.Add(newPlanetScript);
        planets[^1].SetAccel(CalculateAcceleration(planetCount));
        planetTagUIScript.CreateNewTag(newPlanet);
        ++planetCount;
    }
}