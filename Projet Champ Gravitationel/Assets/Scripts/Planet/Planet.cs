using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;

public class Planet : MonoBehaviour
{
    public int id;

    public double posX = 0.0, posY = 0.0, posZ = 0.0;
    public double velX = 0.0, velY = 0.0, velZ = 0.0;
    public double accelX = 0.0, accelY = 0.0, accelZ = 0.0;
    public double oldAccelX = 0.0, oldAccelY = 0.0, oldAccelZ = 0.0;
    public double mass = 0.0;
    public string _name = "None";

    public int nbLines = 50;
    public bool drawFieldLine = true;
    public List<GameObject> linesObjects = new List<GameObject>();
    public List<LineRenderer> linesRenderer = new List<LineRenderer>();

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < nbLines; ++i)
        {
            linesObjects.Add(new GameObject("Line: " + i.ToString()));
            linesObjects[i].transform.parent = transform;
            linesRenderer.Add(linesObjects[i].AddComponent<LineRenderer>());
            linesRenderer[i].material = new Material(Shader.Find("Sprites/Default"));
            linesRenderer[i].startColor = Color.green;
            linesRenderer[i].endColor = Color.blue;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {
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

    public void SetID(int id)
    {
        this.id = id;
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
        transform.localScale = new Vector3((float)_cpi.radius, (float)_cpi.radius, (float)_cpi.radius);
    }

    public void ShowLineRenderer(bool _value)
    {
        for (int i = 0; i < nbLines; ++i)
            linesRenderer[i].enabled = _value;
    }
}
