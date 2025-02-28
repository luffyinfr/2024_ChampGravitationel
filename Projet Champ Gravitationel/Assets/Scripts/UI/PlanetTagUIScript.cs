using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class PlanetTagUIScript : MonoBehaviour
{
    #region SerializeField Variables
    [SerializeField] private Canvas tagCanvas;
    [SerializeField] private GameObject tagPrefabs;
    [SerializeField] private Camera camera;
    [SerializeField] private CameraController cameraCtrl;
    #endregion

    #region Variables
    private List<GameObject> tagedPlanetList = new List<GameObject>();
    private List<GameObject> btnList = new List<GameObject>();
    private bool bShowTags = true;
    #endregion

    #region Unity Functions
    // Start is called before the first frame update
    void Start()
    {
        tagedPlanetList = GameObject.FindGameObjectsWithTag("Selectable").ToList();
        foreach (GameObject go in tagedPlanetList)
        {
            // Instantiate Button
            GameObject btn = Instantiate(tagPrefabs);
            if (btn == null) continue;
            // Setup Button Transform
            btn.transform.SetParent(tagCanvas.transform);
            btn.transform.localScale = Vector3.one;
            btn.transform.localRotation = Quaternion.Euler(Vector3.zero);
            // Setup Button Text
            TextMeshProUGUI textComponent = btn.GetComponentInChildren<TextMeshProUGUI>();
            string text = go.name[0].ToString() + go.name[1].ToString();
            textComponent.SetText(text);
            // Setup Button Script
            TagBtnUIScript btnScript = btn.GetComponent<TagBtnUIScript>();
            if (btnScript)
                btnScript.Setup(cameraCtrl, go);
            btnList.Add(btn);
        }
    }

    // Update is called once per frame
    void Update()
    {
        SetAllTagsPosOnUI();
    }
    #endregion

    #region Functions
    private void SetAllTagsPosOnUI()
    {
        Vector2 canvasSize = tagCanvas.renderingDisplaySize;
        for (int i = 0; i < btnList.Count; ++i)
        {
            Vector3 screenPosition = camera.WorldToScreenPoint(tagedPlanetList[i].transform.position);
            Vector2 btnHalfSize = btnList[i].GetComponent<RectTransform>().sizeDelta / 2f;
            screenPosition.x = math.clamp(screenPosition.x, 0f + btnHalfSize.x, canvasSize.x - btnHalfSize.x);
            screenPosition.y = math.clamp(screenPosition.y, 0f + btnHalfSize.y, canvasSize.y - btnHalfSize.y);
            if (screenPosition.z < 0f)
            {
                if (screenPosition.x < canvasSize.x / 2f)
                    screenPosition.x = canvasSize.x - btnHalfSize.x;
                else
                    screenPosition.x = 0f + btnHalfSize.x;
            }
            screenPosition.z = 0;
            btnList[i].GetComponent<RectTransform>().anchoredPosition3D = screenPosition;
        }
    }

    public void ShowAllButtons()
    {
        if (!bShowTags)
            return;
        for (int i = 0; i < btnList.Count; ++i)
            btnList[i].SetActive(true);
    }

    public void HideButton(GameObject _planet)
    {
        for (int i = 0; i < btnList.Count; ++i)
        {
            if (tagedPlanetList[i] == _planet)
                btnList[i].SetActive(false);
        }
    }

    public void CreateNewTag(GameObject _planet)
    {
        tagedPlanetList.Add(_planet);
        // Instantiate Button
        GameObject btn = Instantiate(tagPrefabs);
        // Setup Button Transform
        btn.transform.SetParent(tagCanvas.transform);
        btn.transform.localScale = Vector3.one;
        btn.transform.localRotation = Quaternion.Euler(Vector3.zero);
        // Setup Button Text
        Planet planetScript = _planet.GetComponent<Planet>();
        string text = "De";
        if (planetScript)
            text = planetScript._name[0].ToString() + planetScript._name[1].ToString();
        TextMeshProUGUI textComponent = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (textComponent)
            textComponent.SetText(text);
        // Setup Button Script
        TagBtnUIScript btnScript = btn.GetComponent<TagBtnUIScript>();
        if (btnScript)
            btnScript.Setup(cameraCtrl, _planet);
        btnList.Add(btn);
    }

    public void ShowPlanetTags(bool _value)
    {
        bShowTags = _value;
        foreach (GameObject btn in btnList)
            btn.SetActive(_value);
    }
    #endregion
}