using UnityEngine;

// Standalone training sandbox. All targets are generated locally in this scene.
public class OxideSimulator : MonoBehaviour
{
    [Header("Synthetic scene")]
    public int targetCount = 4;
    public float spawnRadius = 8f;
    public float targetHeight = 1f;
    public Color targetColor = new Color(0.55f, 0.25f, 0.95f);

    private Camera simCamera;
    private readonly System.Collections.Generic.List<Transform> targets =
        new System.Collections.Generic.List<Transform>();
    private Texture2D pixel;

    private void Start()
    {
        simCamera = Camera.main;
        if (simCamera == null)
        {
            var cameraObject = new GameObject("Simulator Camera");
            cameraObject.tag = "MainCamera";
            simCamera = cameraObject.AddComponent<Camera>();
            cameraObject.transform.position = new Vector3(0, 7, -13);
            cameraObject.transform.rotation = Quaternion.Euler(18, 0, 0);
        }

        pixel = new Texture2D(1, 1);
        pixel.SetPixel(0, 0, Color.white);
        pixel.Apply();

        for (int i = 0; i < targetCount; i++)
        {
            float angle = i * Mathf.PI * 2f / Mathf.Max(1, targetCount);
            Vector3 position = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * spawnRadius;
            GameObject target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            target.name = "SIM_TARGET_" + (i + 1).ToString("00");
            target.transform.position = position + Vector3.up * targetHeight;
            Renderer renderer = target.GetComponent<Renderer>();
            renderer.material.color = targetColor;
            targets.Add(target.transform);
        }

        // A local obstacle demonstrates visibility checks within this sandbox only.
        GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obstacle.name = "SIMULATED_OBSTACLE";
        obstacle.transform.position = new Vector3(0, 1.25f, 3f);
        obstacle.transform.localScale = new Vector3(3f, 2.5f, 0.5f);
    }

    private void OnGUI()
    {
        if (simCamera == null) return;
        GUI.color = Color.white;
        GUI.Label(new Rect(14, 12, 360, 26), "OXIDE SIMULATOR  |  LOCAL TEST DATA");

        foreach (Transform target in targets)
        {
            if (target == null) continue;
            Vector3 screen = simCamera.WorldToScreenPoint(target.position + Vector3.up);
            if (screen.z <= 0) continue;

            float distance = Vector3.Distance(simCamera.transform.position, target.position);
            float x = screen.x;
            float y = Screen.height - screen.y;

            GUI.color = targetColor;
            GUI.Label(new Rect(x - 70, y - 38, 150, 22), target.name + "  " + distance.ToString("0.0") + "m");
            DrawRect(new Rect(x - 24, y - 12, 48, 76), 2f);

            Vector3 origin = simCamera.WorldToScreenPoint(simCamera.transform.position + simCamera.transform.forward * 2f);
            DrawLine(new Vector2(Screen.width * 0.5f, Screen.height - 28), new Vector2(x, y + 24), 2f);

            RaycastHit hit;
            bool blocked = Physics.Linecast(simCamera.transform.position, target.position, out hit)
                           && hit.transform != target;
            GUI.color = blocked ? new Color(1f, 0.65f, 0.2f) : Color.white;
            GUI.Label(new Rect(x - 60, y + 64, 140, 20), blocked ? "OBSTRUCTED (SIM)" : "VISIBLE (SIM)");
        }
        GUI.color = Color.white;
    }

    private void DrawRect(Rect rect, float thickness)
    {
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, thickness), pixel);
        GUI.DrawTexture(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), pixel);
        GUI.DrawTexture(new Rect(rect.x, rect.y, thickness, rect.height), pixel);
        GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), pixel);
    }

    private void DrawLine(Vector2 a, Vector2 b, float thickness)
    {
        Matrix4x4 matrix = GUI.matrix;
        Color color = GUI.color;
        Vector2 delta = b - a;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        GUIUtility.RotateAroundPivot(angle, a);
        GUI.DrawTexture(new Rect(a.x, a.y - thickness * 0.5f, delta.magnitude, thickness), pixel);
        GUI.matrix = matrix;
        GUI.color = color;
    }
}