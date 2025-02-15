using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlanetDataUI : MonoBehaviour
{
    #region SerializeField Variables
    [SerializeField] private GameObject planetDataCanvas = null;
    [SerializeField] private GameObject sandboxCanvas = null;
    [SerializeField] private GameObject cameraController = null;
    #endregion

    #region Variables
    private GameObject crtPlanet = null;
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
    void Update()
    {
        
    }
    #endregion

    #region Functions
    public void ShowPlanetData(GameObject _planet)
    {
        crtPlanet = _planet;
        planetDataCanvas.SetActive(true);
        sandboxCanvas.SetActive(false);
    }

    public void QuitPlanetTargeting()
    {
        cameraController.GetComponent<CameraController>().QuitPlanetTargeting();
    }

    public void HidePlanetData()
    {
        planetDataCanvas.SetActive(false);
        sandboxCanvas.SetActive(true);
        crtPlanet = null;
    }
    #endregion
}