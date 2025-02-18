using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SendLightDir : MonoBehaviour
{
    public Transform lightPos;
    private Material mat;
    // Start is called before the first frame update
    void Start()
    {
        if(!lightPos)
        {
            lightPos = SceneDefinition.instance.sun;
        }
        mat = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        mat.SetVector("_lightDir", (transform.position - lightPos.position).normalized);
    }
}
