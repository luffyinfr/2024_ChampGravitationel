using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetInitialiser : MonoBehaviour
{
    public AtmosphereEffect effect;
    // Start is called before the first frame update
    void Start()
    {
        if (effect)
        {
            effect.sun = SceneDefinition.instance.sun;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
