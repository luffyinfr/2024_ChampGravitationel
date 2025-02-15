using UnityEngine;

public class SandBoxPanelUIScript : MonoBehaviour
{
    #region SerializeField Variables
    [SerializeField] private GameObject panel = null;
    [SerializeField] private GameObject openPanelBtn = null;
    #endregion

    #region Variables
    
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
    #endregion

    #region Functions
    public void OpenUIPanel()
    {
        if (panel == null)
            return;

        panel.SetActive(true);
        openPanelBtn.SetActive(false);
    }

    public void CloseUIPanel()
    {
        if (panel == null)
            return;
        
        panel.SetActive(false);
        openPanelBtn.SetActive(true);
    }
    #endregion
}
