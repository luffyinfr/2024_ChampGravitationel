using Unity.Mathematics;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

public class ArrowRenderer : MonoBehaviour
{
    public ComputeShader computeShader;
    public Material arrowMaterial;
    public int arrowCount;

    private int planetCount;

    private ComputeBuffer positionBuffer, planetBuffer, planetMassBuffer;
    private Vector4[] positions, directions, colors;

    //workaround to make a variable with a custom get/set display in the inspector
    [SerializeField] private float gridSize = 1000;
    public float GridSize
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
            arrowCount = value * value;
            CalculateArrowPositions();
        }
    }

    private void Start() //testing
    {
        // Initialize Arrow Data
        CalculateArrowPositions();
    }

    //recalculates the position of each arrow if the grid has been resized or the density changed
    void CalculateArrowPositions()
    {
        arrowCount = gridDensity * gridDensity;

        positions = new Vector4[arrowCount*2];

        float posDiff = gridSize / gridDensity; //distance separating each arrow
        Vector3 cornerPos = new Vector3(transform.position.x-gridSize / 2, transform.position.y, transform.position.z - gridSize / 2); //side of grid
        float yPos = transform.position.y;
        int id = 0;
        for (int x = 0; x < gridDensity; x++)
        {
            float xPos = cornerPos.x + x * posDiff; //to not recalculate it hundreds of times
            for (int z = 0; z < gridDensity; z++)
            {
                positions[id*2] = new Vector4(xPos, yPos, cornerPos.z + z * posDiff);
                id += 1;
            }
        }

        //release old buffers
        if(positionBuffer != null)
            positionBuffer.Release();

        //we have to recreate the buffer to change its size
        positionBuffer = new ComputeBuffer(arrowCount*2, sizeof(float) * 4);

        directions = new Vector4[arrowCount];

        //finally, send the data to the GPU and bind the buffers to the compute shader
        positionBuffer.SetData(positions);

        computeShader.SetBuffer(0, "arrowPositions", positionBuffer);
        computeShader.SetInt("planetToFocus", -1);
    }

    void Update()
    {
        //RenderDoc.BeginCaptureRenderDoc(EditorWindow.focusedWindow);
        // Run Compute Shader (arrowCount / 256 thread groups)
        int size = Mathf.Clamp(arrowCount / 256, 1, 100000000);
        computeShader.Dispatch(0, size, 1, 1);
        //RenderDoc.EndCaptureRenderDoc(EditorWindow.focusedWindow);

        // Use DrawProcedural to render arrows
        arrowMaterial.SetBuffer("positionBuffer", positionBuffer);
        //Vector4[] debug = new Vector4[arrowCount * 2];
        //positionBuffer.GetData(debug);
        Graphics.DrawProcedural(arrowMaterial, new Bounds(Vector3.zero, Vector3.one * gridSize/2), MeshTopology.Lines, (int)(arrowCount*1.9f));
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
        Gizmos.DrawWireCube(transform.position, new Vector3(gridSize, 0, gridSize));
    }

    void OnDestroy()
    {
        positionBuffer.Release();
        planetBuffer.Release();
        planetMassBuffer.Release();
    }
}