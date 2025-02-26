using System.Collections;
using Unity.Mathematics;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

public class ArrowRenderer : MonoBehaviour
{
    public ComputeShader computeShader;
    public Material arrowMaterial;
    private int arrowCount;
    public float arrowLenght = 20f;

    public PlanetManager planetManager;

    private int planetCount;

    private ComputeBuffer verticeBuffer, indexPositions, planetBuffer, planetMassBuffer;
    [HideInInspector] private Vector4[] positions;

    public int targettedPlanet = -1;
    private int currentTargettedPlanet = -1;

    bool isRunning = false;

    //workaround to make a variable with a custom get/set display in the inspector
    [SerializeField] private Vector3 gridSize = Vector3.one;
    public Vector3 GridSize
    {
        get
        {
            return gridSize;
        }
        set
        {
            gridSize = value;
            CalculateArrowPositions();
        }
    }
    private Vector3 currentGridSize;

    //grid size for the planet we're focusing
    private Vector3 planetFocusGridSize;
    public float planetFocusGridSizeMult = 1f;


    public float spacing = 10f;
    private float currentSpacing;
    public float planetFocusSpacing = 10f;
    private float currentPlanetFocusSpacing;//TODO
    [SerializeField] private int gridDensity = 1000;
    public int GridDensity
    {
        get
        {
            return gridDensity;
        }
        set
        {
            gridDensity = value;
            CalculateArrowPositions();
        }
    }

    private void Start() //testing
    {
        currentGridSize = gridSize;
        currentSpacing = spacing;
        currentTargettedPlanet = targettedPlanet;
        if (!planetManager)
        {
            planetManager = FindObjectOfType<PlanetManager>();
        }
        // Initialize Arrow Data
        CalculateArrowPositions();
        IEnumerator coroutine = UpdateCoRountine();
        StartCoroutine(coroutine);
    }

    //recalculates the position of each arrow if the grid has been resized or the density changed
    void CalculateArrowPositions()
    {
        if (targettedPlanet == -1)
            CalculateArrowPositionUnfocused(); //not targetting planet
        else
            CalculateArrowPositionFocused(); //targetting planet
    }

    void CalculateArrowPositionFocused()
    {
        planetFocusGridSize = calculateFocusedPlanetGridSize();
        float actualSpacing = planetFocusSpacing;

        if (actualSpacing < 1)
            actualSpacing = 1;


        Vector3 planetPos = planetManager.GetPlanetPos(targettedPlanet); 

        int xPosCount = Mathf.CeilToInt(planetFocusGridSize.x / actualSpacing)+1;
        int yPosCount = Mathf.CeilToInt(planetFocusGridSize.y / actualSpacing)+1;
        int zPosCount = Mathf.CeilToInt(planetFocusGridSize.z / actualSpacing)+1;

        while (xPosCount * yPosCount * zPosCount > 1000000) //limit to 1 000 000 arrows for focused
        {
            actualSpacing *= 1.1f;
            xPosCount = Mathf.CeilToInt(planetFocusGridSize.x / actualSpacing);
            yPosCount = Mathf.CeilToInt(planetFocusGridSize.y / actualSpacing);
            zPosCount = Mathf.CeilToInt(planetFocusGridSize.z / actualSpacing);
        }

        arrowCount = xPosCount * yPosCount * zPosCount;
        if (arrowCount <= 0)
            arrowCount = -arrowCount;

        positions = new Vector4[arrowCount * 2];

        Vector3 cornerPos = new Vector3(planetPos.x - planetFocusGridSize.x / 2, planetPos.y - planetFocusGridSize.y / 2, planetPos.z - planetFocusGridSize.z / 2); //side of grid
        int id = 0;
        for (int x = 0; x < xPosCount; x++)
        {
            float xPos;
            if (xPosCount == 1) //center the xPos if the step size is 1
                xPos = planetPos.x;
            else
                xPos = cornerPos.x + x * actualSpacing; //to not recalculate it hundreds of times
            for (int y = 0; y < yPosCount; y++)
            {
                float yPos;
                if (yPosCount == 1) //center the xPos if the step size is 1
                    yPos = planetPos.x;
                else
                    yPos = cornerPos.y + y * actualSpacing;

                for (int z = 0; z < zPosCount; z++)
                {
                    if (zPosCount == 1)
                        positions[id * 2] = new Vector4(xPos, yPos, planetPos.z);
                    else
                        positions[id * 2] = new Vector4(xPos, yPos, cornerPos.z + z * actualSpacing);
                    id += 1;
                }
            }
        }

        //release old buffers
        if (verticeBuffer != null)
            verticeBuffer.Release();

        //we have to recreate the buffer to change its size
        verticeBuffer = new ComputeBuffer(arrowCount * 2, sizeof(float) * 4);

        //finally, send the data to the GPU and bind the buffers to the compute shader
        verticeBuffer.SetData(positions);

        computeShader.SetBuffer(0, "arrowPositions", verticeBuffer);

    }

    void CalculateArrowPositionUnfocused()
    {
        if (spacing <= 0)
            spacing = 1;

        int xPosCount = Mathf.CeilToInt(gridSize.x / spacing);
        int yPosCount = Mathf.CeilToInt(gridSize.y / spacing);
        int zPosCount = Mathf.CeilToInt(gridSize.z / spacing);

        while (xPosCount * yPosCount * zPosCount > 16000000) //limit to 16 000 000 arrows
        {
            spacing *= 1.1f;
            xPosCount = Mathf.CeilToInt(gridSize.x / spacing);
            yPosCount = Mathf.CeilToInt(gridSize.y / spacing);
            zPosCount = Mathf.CeilToInt(gridSize.z / spacing);
        }

        arrowCount = xPosCount * yPosCount * zPosCount;
        if (arrowCount <= 0)
            arrowCount = -arrowCount;

        positions = new Vector4[arrowCount * 2];
        Vector4[] indexPositionsVec = new Vector4[arrowCount];

        Vector3 cornerPos = new Vector3(transform.position.x - gridSize.x / 2, transform.position.y - gridSize.y / 2, transform.position.z - gridSize.z / 2); //side of grid
        int id = 0;
        for (int x = 0; x < xPosCount; x++)
        {
            float xPos;
            if (xPosCount == 1) //center the xPos if the step size is 1
                xPos = transform.position.x;
            else
                xPos = cornerPos.x + x * spacing; //to not recalculate it hundreds of times
            for (int y = 0; y < yPosCount; y++)
            {
                float yPos;
                if (yPosCount == 1) //center the xPos if the step size is 1
                    yPos = transform.position.x;
                else
                    yPos = cornerPos.y + y * spacing;

                for (int z = 0; z < zPosCount; z++)
                {
                    if (zPosCount == 1)
                        positions[id * 2] = new Vector4(xPos, yPos, transform.position.z);
                    else
                        positions[id * 2] = new Vector4(xPos, yPos, cornerPos.z + z * spacing);
                    indexPositionsVec[id] = new Vector4(x, y, z, 0);
                    id += 1;
                }
            }
        }

        //release old buffers
        if (verticeBuffer != null)
            verticeBuffer.Release();
        if (indexPositions != null)
            indexPositions.Release();

        //we have to recreate the buffer to change its size
        verticeBuffer = new ComputeBuffer(arrowCount * 2, sizeof(float) * 4);
        indexPositions = new ComputeBuffer(arrowCount, sizeof(float) * 4);

        //finally, send the data to the GPU and bind the buffers to the compute shader
        verticeBuffer.SetData(positions);
        indexPositions.SetData(indexPositionsVec);

        computeShader.SetBuffer(0, "arrowPositions", verticeBuffer);
    }

    Vector3 calculateFocusedPlanetGridSize()
    {
        if(targettedPlanet == -1)
        {
            return gridSize;
        }
        else
        {
             
            return planetManager.GetPlanetSize(targettedPlanet)*8 * planetFocusGridSizeMult;
        }
    }   


    public IEnumerator UpdateCoRountine() //only update grid size every second to prevent updating too frequently when the user is typing a size
    {
        while (true)
        {
            isRunning = true;
            yield return new WaitForSeconds(1f);
            if ((gridSize != currentGridSize || spacing != currentSpacing) && targettedPlanet == -1)
            {
                currentGridSize = gridSize;
                currentSpacing = spacing;
                CalculateArrowPositions();
            }
            if(currentTargettedPlanet != targettedPlanet)
            {
                currentTargettedPlanet = targettedPlanet;
                if(targettedPlanet == -1)
                    CalculateArrowPositions();
            }
        }
    }

    public void Update()
    {
        if (targettedPlanet != -1)
            CalculateArrowPositionFocused(); //needs frequent updating to keep up with planets, not as performant as unfocused calculations

        //RenderDoc.BeginCaptureRenderDoc(EditorWindow.focusedWindow);
        // Run Compute Shader (arrowCount / 256 thread groups)
        computeShader.SetInt("planetToFocus", targettedPlanet);
        int size = Mathf.Clamp(arrowCount / 256, 1, 100000000)+1;
        computeShader.Dispatch(0, size, 1, 1);
        //RenderDoc.EndCaptureRenderDoc(EditorWindow.focusedWindow);

        // Use DrawProcedural to render arrows
        arrowMaterial.SetBuffer("positionBuffer", verticeBuffer);
        arrowMaterial.SetFloat("arrowLenght", arrowLenght);
        //Vector4[] debug = new Vector4[arrowCount * 2];
        //verticeBuffer.GetData(debug);
        Graphics.DrawProcedural(arrowMaterial, new Bounds(transform.position, gridSize), MeshTopology.Lines, (int)(arrowCount*2f));
    }


    public void SetupPlanetPosBuffer(Vector4[] planetPositions)
    {
        planetBuffer.SetData(planetPositions);
        computeShader.SetBuffer(0, "planetPos", planetBuffer);
    }

    public void SendPlanetPosition(Vector4[] planetPositions)
    {
        planetBuffer.SetData(planetPositions);
    }

    public void SetupPlanetMass(float[] planetMass) 
    {
        planetMassBuffer.SetData(planetMass);
        computeShader.SetBuffer(0, "planetMass", planetMassBuffer);
    }

    public void SendPlanetMass(float[] planetMass)
    {
        planetMassBuffer.SetData(planetMass);
    }

    public void SetPlanetCount(int count)
    {
        if(planetBuffer != null)
            planetBuffer.Release();
        if (planetMassBuffer != null)
            planetBuffer.Release();
        planetCount = count;
        planetBuffer = new ComputeBuffer(count, sizeof(float) * 4);
        planetMassBuffer = new ComputeBuffer(count, sizeof(float));

        computeShader.SetInt("planetCount", count);
    }

    public void SetGravitationalConstant(float constant)
    {
        computeShader.SetFloat("gravitationalConstant", constant);
    }

    public void FocusOnPlanet(int planetId)
    {
        if(planetId >= planetCount)
        {
            Debug.LogError("Planet ID out of range");
            targettedPlanet = -1;
        }
        else
            targettedPlanet = planetId;
        computeShader.SetInt("planetToFocus", planetId);
    }
    
    public void CancelFocus()
    {
        computeShader.SetInt("planetToFocus", -1);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, gridSize);
    }

    void OnDestroy()
    {
        verticeBuffer.Release();
        planetBuffer.Release();
        planetMassBuffer.Release();
    }
}