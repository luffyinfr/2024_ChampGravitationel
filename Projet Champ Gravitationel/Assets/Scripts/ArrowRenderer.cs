using System.Collections;
using Unity.Mathematics;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

public class ArrowRenderer : MonoBehaviour
{
    public ComputeShader computeShader;
    public Material arrowMaterial;
    public int arrowCount;
    public float arrowLenght = 20f;

    private int planetCount;

    private ComputeBuffer verticeBuffer, planetBuffer, planetMassBuffer;
    private Vector4[] positions;

    public int targettedPlanet = -1;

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

    public float spacing = 10f;
    private float currentSpacing;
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
        // Initialize Arrow Data
        CalculateArrowPositions();
        StartCoroutine("UpdateCoRountine");
    }

    //recalculates the position of each arrow if the grid has been resized or the density changed
    void CalculateArrowPositions()
    {
        if (spacing <= 0)
            spacing = 1;

        int xPosCount = Mathf.CeilToInt(gridSize.x / spacing);
        int yPosCount = Mathf.CeilToInt(gridSize.y / spacing);
        int zPosCount = Mathf.CeilToInt(gridSize.z / spacing); 
       
        while(xPosCount*yPosCount*xPosCount > 16000000) //limit to 25 000 000 arrows
        {
            spacing *= 1.1f;
            xPosCount = Mathf.CeilToInt(gridSize.x / spacing);
            yPosCount = Mathf.CeilToInt(gridSize.y / spacing);
            zPosCount = Mathf.CeilToInt(gridSize.z / spacing);
        }

        arrowCount = xPosCount * yPosCount * zPosCount;
        if (arrowCount <= 0)
            arrowCount = -arrowCount;

        positions = new Vector4[arrowCount*2];
        
        Vector3 cornerPos = new Vector3(transform.position.x-gridSize.x / 2, transform.position.y - gridSize.y / 2, transform.position.z - gridSize.z / 2); //side of grid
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
                    if(zPosCount == 1)
                        positions[id*2] = new Vector4(xPos, yPos, transform.position.z);
                    else
                        positions[id * 2] = new Vector4(xPos, yPos, cornerPos.z + z * spacing);
                    id += 1;
                }
            }
        }

        //release old buffers
        if(verticeBuffer != null)
            verticeBuffer.Release();

        //we have to recreate the buffer to change its size
        verticeBuffer = new ComputeBuffer(arrowCount*2, sizeof(float) * 4);

        //finally, send the data to the GPU and bind the buffers to the compute shader
        verticeBuffer.SetData(positions);

        computeShader.SetBuffer(0, "arrowPositions", verticeBuffer);
        
    }

    IEnumerable UpdateCoRountine() 
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            if (gridSize != currentGridSize || spacing != currentSpacing)
            {
                currentGridSize = gridSize;
                currentSpacing = spacing;
                CalculateArrowPositions();
            }
        }
    }

    void Update()
    {
        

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