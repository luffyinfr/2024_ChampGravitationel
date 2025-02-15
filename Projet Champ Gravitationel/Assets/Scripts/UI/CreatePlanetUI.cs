using UnityEngine;
using UnityEngine.UIElements;

public class CreatePlanetUI : MonoBehaviour
{
    #region Serializable Variables
    [SerializeField] private GameObject createNewPlanetCanvas = null;
    #endregion

    #region Variables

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
    #endregion
}