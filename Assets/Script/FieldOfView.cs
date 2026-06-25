using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FieldOfView : MonoBehaviour
{
    public float viewAngle = 90f;
    public float viewDistance = 5f;
    public int rayCount = 50;
    public LayerMask obstacleMask;
    private Mesh mesh;
    void Start()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
    }
    void LateUpdate()
    {
        GenerateViewMesh();
    }
    void GenerateViewMesh()
    {
        float angle = -viewAngle / 2f;
        float angleIncrease = viewAngle / rayCount;
        Vector3[] vertices = new Vector3[rayCount + 2];
        int[] triangles = new int[rayCount * 3];
        vertices[0] = Vector3.zero;
        for (int i = 0; i <= rayCount; i++)
        {
            Vector3 dir = DirFromAngle(angle, true);
            Vector3 vertex;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, viewDistance, obstacleMask);
            if (hit)
                vertex = transform.InverseTransformPoint(hit.point);
            else
                vertex = dir * viewDistance;
            vertices[i + 1] = vertex;
            if (i < rayCount)
            {
                int start = i * 3;
                triangles[start] = 0;
                triangles[start + 1] = i + 1;
                triangles[start + 2] = i + 2;
            }
            angle += angleIncrease;
        }
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }
    public Vector3 DirFromAngle(float angle, bool global)
    {
        if (!global)
            angle += transform.eulerAngles.z;
        float rad = angle * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(rad), Mathf.Sin(rad));
    }
}














