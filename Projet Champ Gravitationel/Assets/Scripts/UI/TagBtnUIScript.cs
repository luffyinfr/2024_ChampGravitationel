using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TagBtnUIScript : MonoBehaviour
{
    #region SerializeField Variables
    [SerializeField] private Button btn;
    #endregion

    #region Variables
    private GameObject planet;
    private CameraController camCtrl;
    #endregion

    #region Unity Functions
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        btn.onClick.RemoveAllListeners();
    }
    #endregion

    #region Functions
    public void Setup(CameraController _camCtrl, GameObject _planet)
    {
        camCtrl = _camCtrl;
        planet = _planet;
        Button btn = GetComponent<Button>();
        if (btn)
            btn.onClick.AddListener(TPToPlanet);
    }

    public void TPToPlanet()
    {
        Debug.Log("TP to Planet: " + planet.name);
        gameObject.SetActive(false);
        if (camCtrl && planet)
            camCtrl.TargetPlanet(planet);
    }
    #endregion
}