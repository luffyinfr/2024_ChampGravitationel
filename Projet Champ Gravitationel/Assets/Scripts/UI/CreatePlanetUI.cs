using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreatePlanetUI : MonoBehaviour
{
    #region Serializable Variables
    [SerializeField] private GameObject createNewPlanetCanvas = null;
    [SerializeField] private PlanetManager planetManager = null;
    [SerializeField] private PlanetTagUIScript planetTagUIScript = null;
    [SerializeField] private List<GameObject> planetPrefabs;
    [SerializeField] private TMP_InputField nameIF = null;
    [SerializeField] private TMP_InputField massIF = null;
    [SerializeField] private TMP_InputField posXIF = null;
    [SerializeField] private TMP_InputField posZIF = null;
    [SerializeField] private TMP_InputField speedIF = null;
    [SerializeField] private TMP_InputField dirXIF = null;
    [SerializeField] private TMP_InputField dirZIF = null;
    [SerializeField] private TMP_InputField radiusIF = null;
    [SerializeField] private Dropdown textureDD = null;
    #endregion

    #region Variables
    private string planetName = string.Empty;
    private double planetMass = 0f;
    private double planetPosX = 0f;
    private double planetPosZ = 0f;
    private float planetDirX = 0f;
    private float planetDirZ = 0f;
    private float planetSpeed = 0f;
    private float planetAcceleration = 0f;
    private float planetRadius = 0f;
    private Vector3 planetScenePos = Vector3.zero;
    private int planetTexture = 0;
    #endregion

    #region Unity Functions
    private void Awake()
    {
        // Set DropDown options with all scenes names in build and get the current scene index
        for (int i = 0; i < planetPrefabs.Count; i++)
            textureDD.options.Add(new Dropdown.OptionData(planetPrefabs[i].name));

        createNewPlanetCanvas.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    #endregion

    #region Functions
    public void OpenCreateNewPlanetDetail()
    {
        createNewPlanetCanvas.SetActive(true);
    }

    public void CancelPlanetDetails()
    {
        createNewPlanetCanvas.SetActive(false);
    }

    public void ApplyPlanetDetails()
    {
        createNewPlanetCanvas.SetActive(false);
        CreatePlanet();
    }

    public void CopyPlanetValues(string _planetName, double _planetMass, double _planetPosX, double _planetPosZ, float _planetDirX, float _planetDirZ, float _planetSpeed, float _planetRadius)
    {
        if (!planetManager)
            return;

        // Name
        planetName = _planetName;
        nameIF.text = planetName;
        // Mass
        planetMass = PlanetManager.ToMA((float)_planetMass);
        massIF.text = planetMass.ToString();
        // Position
        planetPosX = PlanetManager.ToUA1(_planetPosX);
        posXIF.text = planetPosX.ToString();
        planetPosZ = PlanetManager.ToUA1(_planetPosZ);
        posZIF.text = planetPosZ.ToString();
        // Direction
        planetDirX = _planetDirX;
        planetDirZ = _planetDirZ;
        Vector2 dir = new Vector2(planetDirX, planetDirZ);
        dirXIF.text = dir.x.ToString();
        dirZIF.text = dir.y.ToString();
        // Speed
        planetSpeed = PlanetManager.ToVA(_planetSpeed);
        speedIF.text = planetSpeed.ToString();
        // Radius
        planetRadius = _planetRadius;
        radiusIF.text = planetRadius.ToString();
    }

    public void OnNameChange(string _name)
    {
        planetName = _name;
    }

    public void OnMassChange(string _mass)
    {
        planetMass = float.Parse(_mass);
    }

    public void OnPosXChange(string _posX)
    {
        planetPosX = float.Parse(_posX);
    }

    public void OnPosZChange(string _posZ)
    {
        planetPosZ = float.Parse(_posZ);
    }

    public void OnSpeedChange(string _speed)
    {
        planetSpeed = float.Parse(_speed);
    }

    public void OnDirXChange(string _dirX)
    {
        planetDirX = float.Parse(_dirX);
    }

    public void OnDirZChange(string _dirZ)
    {
        planetDirZ = float.Parse(_dirZ);
    }

    public void OnRadiusChange(string _radius)
    {
        planetRadius = float.Parse(_radius);
    }
    public void OnTextureChange(int _texture)
    {
        planetTexture = _texture;
    }

    public void CreatePlanet()
    {
        if (!planetManager || planetPrefabs.Count == 0)
            return;
        planetManager.CreateNewPlanet(planetPrefabs[planetTexture], GetCreatePlanetInfo());
    }

    public CreatePlanetInfo GetCreatePlanetInfo()
    {
        CreatePlanetInfo pi = new CreatePlanetInfo();
        pi.name = planetName;
        pi.posX = PlanetManager.InvertUA((float)planetPosX);
        pi.posZ = PlanetManager.InvertUA(planetPosZ);
        pi.dirX = planetDirX;
        pi.dirZ = planetDirZ;
        pi.mass = PlanetManager.InvertM((float)planetMass);
        pi.speed = PlanetManager.InvertVA(planetSpeed);
        pi.radius = planetRadius;
        return pi;
    }
    #endregion
}