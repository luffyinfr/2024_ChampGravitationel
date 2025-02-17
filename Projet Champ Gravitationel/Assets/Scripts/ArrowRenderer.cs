using UnityEngine;

public class ArrowComputeManager : MonoBehaviour
{
    public ComputeShader computeShader;
    public Material arrowMaterial;
    private int arrowCount; // 1 Million Arrows

    private ComputeBuffer positionBuffer, directionBuffer, colorBuffer;
    private Vector4[] positions, directions, colors;

    public float gridSize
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
    public int gridDensity
    {
        get
        {
            return gridDensity;
        }
        set
        {
            gridDensity = value;
            arrowCount = gridDensity * gridDensity;
            CalculateArrowPositions();
        }
    }

    void Start() //testing
    {
        // Allocate Buffers
        positionBuffer = new ComputeBuffer(arrowCount, sizeof(float) * 4);
        directionBuffer = new ComputeBuffer(arrowCount, sizeof(float) * 4);
        colorBuffer = new ComputeBuffer(arrowCount, sizeof(float) * 4);

        positions = new Vector4[arrowCount];
        directions = new Vector4[arrowCount];
        colors = new Vector4[arrowCount];

        // Initialize Arrow Data
        CalculateArrowPositions();
        for (int i = 0; i < arrowCount; i++)
        {
            colors[i] = new Vector4(Random.value, Random.value, Random.value, 1);
        }

        // Send Data to GPU
        positionBuffer.SetData(positions);
        directionBuffer.SetData(directions);
        colorBuffer.SetData(colors);

        // Bind Buffers to Compute Shader
        computeShader.SetBuffer(0, "arrowPositions", positionBuffer);
        computeShader.SetBuffer(0, "arrowDirections", directionBuffer);
        computeShader.SetBuffer(0, "arrowColors", colorBuffer);
    }

    //recalculates the position of each arrow if the grid has been resized or the density changed
    void CalculateArrowPositions()
    {
        float posDiff = gridSize / gridDensity; //distance separating each arrow
        Vector3 cornerPos = new Vector3(transform.position.x-gridSize / 2, transform.position.y, transform.position.z - gridSize / 2); //side of grid
        float yPos = transform.position.y;
        int id = 0;
        for (int x = 0; x < gridDensity; x++)
        {
            float xPos = cornerPos.x + x * posDiff; //to not recalculate it hundreds of times
            for (int z = 0; z < gridDensity; z++)
            {
                positions[id] = new Vector4(xPos, yPos, cornerPos.z + z * posDiff);
                id += 1;
            }
        }

        //finally, send the data to the GPU and bind the buffers to the compute shader
        positionBuffer.SetData(positions);
        computeShader.SetBuffer(0, "arrowPositions", positionBuffer);
    }

    void Update()
    {
        // Run Compute Shader (arrowCount / 256 thread groups)
        computeShader.Dispatch(0, Mathf.CeilToInt(arrowCount / 256f), 1, 1);

        // Use DrawProcedural to render arrows
        arrowMaterial.SetBuffer("positionBuffer", positionBuffer);
        arrowMaterial.SetBuffer("colorBuffer", colorBuffer);
        Graphics.DrawProcedural(arrowMaterial, new Bounds(Vector3.zero, Vector3.one * 100), MeshTopology.Lines, arrowCount * 2);
    }

    void OnDestroy()
    {
        positionBuffer.Release();
        directionBuffer.Release();
        colorBuffer.Release();
    }
}