using System.Collections;
using Unity.Mathematics;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

public class ArrowRenderer : MonoBehaviour
{
    public enum Displaying
    {
        Directional,
        Rotational
    }
    public Displaying displaying = Displaying.Rotational;

    public ComputeShader arrowDirectionComputeShader;
    public ComputeShader directionComputeShader;
    public ComputeShader rotationalComputeShader;
    public Material arrowMaterial;
    private int arrowCount;
    public float arrowLenght = 20f;

    public PlanetManager planetManager;

    private int planetCount;

    private ComputeBuffer verticeBuffer, directionBuffer, indexPositionsBuffer, planetBuffer, planetMassBuffer;
    [HideInInspector] private Vector4[] positions;
    [HideInInspector] private Vector4[] indexPositions;

    public int targettedPlanet = -1;
    private int currentTargettedPlanet = -1;

    public bool RenderDocCapture = true; //will do one renderdoc capture then set itself to false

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
    public Vector3 planetFocusGridSize;
    public float planetFocusGridSizeMult = 1f;


    public float spacing = 10f;
    private float currentSpacing;
    public float planetFocusSpacing = 10f;
    private float currentPlanetFocusSpacing;

    private void Start() //testing
    {
        currentGridSize = gridSize;
        currentSpacing = spacing;
        currentTargettedPlanet = targettedPlanet;
        planetFocusGridSize = calculateFocusedPlanetGridSize();
        if (!planetManager)
        {
            planetManager = FindObjectOfType<PlanetManager>();
        }
        // Initialize Arrow Data
        CalculateArrowPositions();
        IEnumerator coroutine = UpdateCoRountine();
        StartCoroutine(coroutine);
    }

    private void Update()
    {
        if (targettedPlanet != -1)
            CalculateArrowPositionFocused(); //needs frequent updating to keep up with planets, should be moved to a compute shader

        //set the planet we're focusing on
        arrowDirectionComputeShader.SetInt("planetToFocus", targettedPlanet);
        directionComputeShader.SetInt("planetToFocus", targettedPlanet);
        if (RenderDocCapture)
            RenderDoc.BeginCaptureRenderDoc(EditorWindow.focusedWindow);

        int size = Mathf.Clamp(arrowCount / 256, 1, 100000000) + 1;
        // Run Compute Shader (arrowCount / 256 thread groups)
        if (displaying == Displaying.Rotational)
        {
            directionComputeShader.Dispatch(0, size, 1, 1);
            rotationalComputeShader.Dispatch(0, size, 1, 1);
        }
        else
        {
            arrowDirectionComputeShader.Dispatch(0, size, 1, 1);
        }
        if (RenderDocCapture)
        {
            RenderDoc.EndCaptureRenderDoc(EditorWindow.focusedWindow);
            RenderDocCapture = false;
        }

        arrowMaterial.SetBuffer("positionBuffer", verticeBuffer);
        arrowMaterial.SetFloat("arrowLenght", arrowLenght);

        // Use DrawProcedural to render arrows
        Graphics.DrawProcedural(arrowMaterial, new Bounds(transform.position, gridSize), MeshTopology.Lines, (int)(arrowCount * 2f));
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
        //we calculate the amount of arrows we need to display but make sure we dont draw too many
        float actualSpacing = planetFocusSpacing;

        if (actualSpacing < 1)
            actualSpacing = 1;

        int xPosCount = Mathf.CeilToInt(planetFocusGridSize.x / actualSpacing)+1;
        if (planetFocusGridSize.x == 1)
            xPosCount = 1;
        int yPosCount = Mathf.CeilToInt(planetFocusGridSize.y / actualSpacing)+1;
        if (planetFocusGridSize.y == 1)
            yPosCount = 1;
        int zPosCount = Mathf.CeilToInt(planetFocusGridSize.z / actualSpacing)+1;
        if (planetFocusGridSize.z == 1)
            zPosCount = 1;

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
        indexPositions = new Vector4[arrowCount];
        
        Vector3 planetPos = planetManager.GetPlanetPos(targettedPlanet); 
        Vector3 cornerPos = new Vector3(planetPos.x - planetFocusGridSize.x / 2, planetPos.y - planetFocusGridSize.y / 2, planetPos.z - planetFocusGridSize.z / 2); //side of grid
        Vector4 indexGridSize = new Vector4(xPosCount, yPosCount, zPosCount, 0);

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
                    yPos = planetPos.y;
                else
                    yPos = cornerPos.y + y * actualSpacing;

                for (int z = 0; z < zPosCount; z++)
                {
                    if (zPosCount == 1)
                        positions[id * 2] = new Vector4(xPos, yPos, planetPos.z);
                    else
                        positions[id * 2] = new Vector4(xPos, yPos, cornerPos.z + z * actualSpacing);
                    indexPositions[id] = new Vector4(x, y, z, 0);
                    id += 1;
                }
            }
        }

        //release old buffers
        if (verticeBuffer != null)
            verticeBuffer.Release();
        if (indexPositionsBuffer != null)
            indexPositionsBuffer.Release();
        if (directionBuffer != null)
            directionBuffer.Release();
        //we have to recreate the buffer to change its size
        verticeBuffer = new ComputeBuffer(arrowCount * 2, sizeof(float) * 4);
        indexPositionsBuffer = new ComputeBuffer(arrowCount, sizeof(float) * 4);
        directionBuffer = new ComputeBuffer(arrowCount, sizeof(float) * 4);

        //finally, send the data to the GPU and bind the buffers to the compute shader
        verticeBuffer.SetData(positions);
        indexPositionsBuffer.SetData(indexPositions);

        arrowDirectionComputeShader.SetBuffer(0, "arrowPositions", verticeBuffer);
        directionComputeShader.SetBuffer(0, "arrowPositions", verticeBuffer);
        directionComputeShader.SetBuffer(0, "directions", directionBuffer);
        rotationalComputeShader.SetBuffer(0, "arrowPositions", verticeBuffer);
        rotationalComputeShader.SetBuffer(0, "indexPositions", indexPositionsBuffer);
        rotationalComputeShader.SetVector("gridSize", indexGridSize);
        rotationalComputeShader.SetBuffer(0, "directions", directionBuffer);
    }

    void CalculateArrowPositionUnfocused()
    {
        

        //we calculate the amount of arrows we need to display but make sure we dont draw too many
        float actualSpacing = spacing;
        if (actualSpacing <= 0)
            actualSpacing = 1;

        int xPosCount = Mathf.CeilToInt(gridSize.x / actualSpacing);
        int yPosCount = Mathf.CeilToInt(gridSize.y / actualSpacing);
        int zPosCount = Mathf.CeilToInt(gridSize.z / actualSpacing);

        while (xPosCount * yPosCount * zPosCount > 16000000) //limit to 16 000 000 arrows
        {
            actualSpacing *= 1.1f;
            xPosCount = Mathf.CeilToInt(gridSize.x / actualSpacing);
            yPosCount = Mathf.CeilToInt(gridSize.y / actualSpacing);
            zPosCount = Mathf.CeilToInt(gridSize.z / actualSpacing);
        }

        arrowCount = xPosCount * yPosCount * zPosCount;
        if (arrowCount <= 0)
            arrowCount = -arrowCount;

        positions = new Vector4[arrowCount * 2];
        indexPositions = new Vector4[arrowCount];

        Vector3 cornerPos = new Vector3(transform.position.x - gridSize.x / 2, transform.position.y - gridSize.y / 2, transform.position.z - gridSize.z / 2); //side of grid
        Vector4 indexGridSize = new Vector4(xPosCount, yPosCount, zPosCount, 0);

        int id = 0;
        for (int x = 0; x < xPosCount; x++)
        {
            float xPos;
            if (xPosCount == 1) //center the xPos if the step size is 1
                xPos = transform.position.x;
            else
                xPos = cornerPos.x + x * actualSpacing; //to not recalculate it hundreds of times
            for (int y = 0; y < yPosCount; y++)
            {
                float yPos;
                if (yPosCount == 1) //center the xPos if the step size is 1
                    yPos = transform.position.y;
                else
                    yPos = cornerPos.y + y * actualSpacing;

                for (int z = 0; z < zPosCount; z++)
                {
                    if (zPosCount == 1)
                        positions[id * 2] = new Vector4(xPos, yPos, transform.position.z);
                    else
                        positions[id * 2] = new Vector4(xPos, yPos, cornerPos.z + z * actualSpacing);
                    indexPositions[id] = new Vector4(x, y, z, 0);
                    id += 1;
                }
            }
        }

        //release old buffers
        if (verticeBuffer != null)
            verticeBuffer.Release();
        if (indexPositionsBuffer != null)
            indexPositionsBuffer.Release();
        if (directionBuffer != null)
            directionBuffer.Release();

        //we have to recreate the buffer to change its size
        verticeBuffer = new ComputeBuffer(arrowCount * 2, sizeof(float) * 4);
        indexPositionsBuffer = new ComputeBuffer(arrowCount, sizeof(float) * 4);
        directionBuffer = new ComputeBuffer(arrowCount, sizeof(float) * 4);

        //finally, send the data to the GPU and bind the buffers to the compute shader
        verticeBuffer.SetData(positions);
        indexPositionsBuffer.SetData(indexPositions);

        arrowDirectionComputeShader.SetBuffer(0, "arrowPositions", verticeBuffer);
        directionComputeShader.SetBuffer(0, "arrowPositions", verticeBuffer);
        directionComputeShader.SetBuffer(0, "directions", directionBuffer);
        rotationalComputeShader.SetBuffer(0, "arrowPositions", verticeBuffer);
        rotationalComputeShader.SetBuffer(0, "indexPositions", indexPositionsBuffer);
        rotationalComputeShader.SetVector("gridSize", indexGridSize);
        rotationalComputeShader.SetBuffer(0, "directions", directionBuffer);
    }

    Vector3 calculateFocusedPlanetGridSize()
    {
        if(targettedPlanet == -1)
        {
            return planetFocusGridSize;
        }
        else
        {
            Vector3 result = planetManager.GetPlanetSize(targettedPlanet) * planetFocusGridSizeMult * 1.25f;
            planetFocusSpacing = GetFocusSpacing();
            return result;
        }
    }   

    float GetFocusSpacing()
    {
        if(targettedPlanet == -1)
        {
            return spacing;
        }
        return planetManager.GetPlanetSize(targettedPlanet).x / 2f;
    }

    public IEnumerator UpdateCoRountine() //only update grid size every second to prevent updating too frequently when the user is typing a size
    {
        while (true)
        {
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

    
    public void SetGridSpacing(float _spacing)
    {
        spacing = _spacing;
        CalculateArrowPositions();
    }

    public void SetFocusSpacing(string spacing)
    {
        planetFocusSpacing = float.Parse(spacing);
        CalculateArrowPositions();
    }

    public void SetDisplayType(int toDisplay)
    {
        if(toDisplay == 0)
        {
            displaying = Displaying.Directional;
        }
        else if(toDisplay == 1)
        {
            displaying = Displaying.Rotational;
        }
        CalculateArrowPositions();
    }

    public void SetupPlanetPosBuffer(Vector4[] planetPositions)
    {
        planetBuffer.SetData(planetPositions);
        arrowDirectionComputeShader.SetBuffer(0, "planetPos", planetBuffer);
        directionComputeShader.SetBuffer(0, "planetPos", planetBuffer);
    }

    public void SendPlanetPosition(Vector4[] planetPositions)
    {
        planetBuffer.SetData(planetPositions);
    }

    public void SetupPlanetMass(float[] planetMass) 
    {
        planetMassBuffer.SetData(planetMass);
        arrowDirectionComputeShader.SetBuffer(0, "planetMass", planetMassBuffer);
        directionComputeShader.SetBuffer(0, "planetMass", planetMassBuffer);
    }

    public void SendPlanetMass(float[] planetMass)
    {
        planetMassBuffer.SetData(planetMass);
    }

    public void SetField2D(int set)
    {
        if (set == 0)
        {
            planetFocusGridSize.y = 1;
        }
        else
        {
            planetFocusGridSize.y = planetFocusGridSize.x;
        }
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

        arrowDirectionComputeShader.SetInt("planetCount", count);
        directionComputeShader.SetInt("planetCount", count);
    }

    public void SetGravitationalConstant(float constant)
    {
        arrowDirectionComputeShader.SetFloat("gravitationalConstant", constant);
        directionComputeShader.SetFloat("gravitationalConstant", constant);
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
        arrowDirectionComputeShader.SetInt("planetToFocus", planetId);
        directionComputeShader.SetInt("planetToFocus", planetId);
        planetFocusGridSize = calculateFocusedPlanetGridSize();
    }
    
    public void CancelFocus()
    {
        targettedPlanet = -1;
        arrowDirectionComputeShader.SetInt("planetToFocus", -1);
        directionComputeShader.SetInt("planetToFocus", -1);
        CalculateArrowPositions();
    }

    public void SetMode(Displaying mode)
    {
        displaying = mode;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, gridSize);
    }

    void OnDestroy()
    {
        verticeBuffer.Release();
        directionBuffer.Release();
        planetBuffer.Release();
        planetMassBuffer.Release();
        indexPositionsBuffer.Release();
    }
}