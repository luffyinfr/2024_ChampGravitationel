using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlanetDataUI : MonoBehaviour
{
    #region SerializeField Variables
    [SerializeField] private GameObject planetDataCanvas = null;
    [SerializeField] private GameObject sandboxCanvas = null;
    [SerializeField] private GameObject cameraController = null;

    [SerializeField] private TextMeshProUGUI nameTMP = null;
    [SerializeField] private TextMeshProUGUI massTMP = null;
    [SerializeField] private TextMeshProUGUI radiusTMP = null;
    [SerializeField] private TextMeshProUGUI positionTMP = null;
    [SerializeField] private TextMeshProUGUI directionTMP = null;
    [SerializeField] private TextMeshProUGUI speedTMP = null;
    [SerializeField] private TextMeshProUGUI accelerationTMP = null;

    [SerializeField] private CreatePlanetUI createPlanetUIScript = null;
    #endregion

    #region Variables
    private GameObject crtPlanet = null;
    private Planet planetScript = null;
    private string nameTXT = "Name: ";
    private string massTXT = "Mass: ";
    private string radiusTXT = "Radius: ";
    private string positionTXT = "Position (in UA):\n";
    private string directionTXT = "Direction:\n";
    private string speedTXT = "Speed: ";
    private string accelerationTXT = "Acceleration: ";
    #endregion

    #region Unity Functions
    private void Awake()
    {
        planetDataCanvas.SetActive(false);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!planetDataCanvas.activeSelf || !crtPlanet || !planetScript)
            return;

        // Name
        nameTMP.text = nameTXT + planetScript._name;
        // Mass
        float mass = PlanetManager.ToMA(planetScript.mass);
        massTMP.text = massTXT + mass.ToString() + " MA";
        // Radius // TODO Take the scale of the prefabs
        //float radius = (float)Math.Round(2f * PlanetManager.ToRA(planetScript.firstInfo.radius), 4);
        //radiusTMP.text = radiusTXT + radius.ToString() + " UA";
        // Position
        positionTMP.text = positionTXT +        "  X: " + Math.Round(PlanetManager.ToUA1(planetScript.posX), 2) + 
                                                "\n  Y: " + Math.Round(PlanetManager.ToUA1(planetScript.posY), 2) + 
                                                "\n  Z: " + Math.Round(PlanetManager.ToUA1(planetScript.posZ), 2);
        // Direction
        Vector3 dir = new Vector3((float)planetScript.velX, (float)planetScript.velY, (float)planetScript.velZ);
        Vector3 dirNormalized = dir.normalized;
        directionTMP.text = directionTXT +     "  X: " + Math.Round(dirNormalized.x, 2) + 
                                             "\n  Y: " + Math.Round(dirNormalized.y, 2) + 
                                             "\n  Z: " + Math.Round(dirNormalized.z, 2);
        // Speed
        speedTMP.text = speedTXT + Math.Round(PlanetManager.ToVA(dir.magnitude), 2) + " UA/VA";
        // Acceleration
        Vector3 acceleration = new Vector3((float)planetScript.accelX, (float)planetScript.accelY, (float)planetScript.accelZ);
        accelerationTMP.text = accelerationTXT + Math.Round(PlanetManager.ToVA(acceleration.magnitude), 2) + " UA/VA²";
    }
    #endregion

    #region Functions
    public void ShowPlanetData(GameObject _planet)
    {
        crtPlanet = _planet;
        planetScript = crtPlanet.GetComponent<Planet>();
        planetDataCanvas.SetActive(true);
        sandboxCanvas.SetActive(false);
    }

    public void QuitPlanetTargeting()
    {
        if (!cameraController)
            return;
        cameraController.GetComponent<CameraController>().QuitPlanetTargeting();
    }

    public void HidePlanetData()
    {
        planetDataCanvas.SetActive(false);
        sandboxCanvas.SetActive(true);
        crtPlanet = null;
        planetScript = null;
    }

    public void CopyPlanetValues()
    {
        if (!planetScript || !crtPlanet)
            return;
        Vector3 dir = new Vector3((float)planetScript.velX, (float)planetScript.velY, (float)planetScript.velZ);
        Vector3 dirNormalized = dir.normalized;
        createPlanetUIScript.CopyPlanetValues(planetScript._name, planetScript.mass, planetScript.posX, planetScript.posZ, dirNormalized.x, dirNormalized.z, dir.magnitude, crtPlanet.transform.localScale.x);
    }
    #endregion
}