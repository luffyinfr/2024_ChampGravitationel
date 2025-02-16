using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneDefinition : MonoBehaviour
{
    public static SceneDefinition instance { get; private set; }

    public Transform sun;
    public CameraController camController;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject); // Ensures there's only one instance
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // Keeps the object alive across scenes
    }

    public void SetSun(Transform sun)
    {
        this.sun = sun;
    }
}
