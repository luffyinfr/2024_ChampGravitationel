using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class CreatePlanetUI : MonoBehaviour
{
    #region Serializable Variables
    [SerializeField] private GameObject createNewPlanetCanvas = null;
    [SerializeField] private TMP_InputField nameIF = null;
    [SerializeField] private TMP_InputField massIF = null;
    [SerializeField] private TMP_InputField posXIF = null;
    [SerializeField] private TMP_InputField posZIF = null;
    [SerializeField] private TMP_InputField speedIF = null;
    [SerializeField] private TMP_InputField dirXIF = null;
    [SerializeField] private TMP_InputField dirZIF = null;
    [SerializeField] private TMP_InputField radiusIF = null;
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
    #endregion

    #region Unity Functions
    private void Awake()
    {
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
    }

    public void CopyPlanetValues(string _planetName, double _planetMass, double _planetPosX, double _planetPosZ, float _planetDirX, float _planetDirZ, float _planetSpeed, float _planetRadius)
    {
        // Name
        planetName = _planetName;
        nameIF.text = planetName;
        // Mass
        planetMass = _planetMass;
        massIF.text = planetMass.ToString();
        // Position
        planetPosX = _planetPosX;
        posXIF.text = planetPosX.ToString();
        planetPosZ = _planetPosZ;
        posZIF.text = planetPosZ.ToString();
        // Direction
        planetDirX = _planetDirX;
        dirXIF.text = planetDirX.ToString();
        planetDirZ = _planetDirZ;
        dirZIF.text = planetDirZ.ToString();
        // Speed
        planetSpeed = _planetSpeed;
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
    #endregion
}