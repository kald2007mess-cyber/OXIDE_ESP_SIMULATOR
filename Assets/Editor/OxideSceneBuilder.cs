using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class OxideSceneBuilder
{
    private const string SceneFolder = "Assets/Scenes";
    private const string ScenePath = SceneFolder + "/OXIDE_Simulator.unity";

    [MenuItem("OXIDE Simulator/Build Demo Scene")]
    public static void BuildDemoScene()
    {
        if (!AssetDatabase.IsValidFolder(SceneFolder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "OXIDE_Simulator";

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "OXIDE_GROUND";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(5f, 1f, 5f);
        SetMaterial(ground, new Color(0.075f, 0.085f, 0.12f));

        GameObject cameraObject = new GameObject("OXIDE_MAIN_CAMERA");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 60f;
        cameraObject.transform.position = new Vector3(0f, 9f, -17f);
        cameraObject.transform.LookAt(new Vector3(0f, 0.8f, 0f));

        GameObject lightObject = new GameObject("OXIDE_DIRECTIONAL_LIGHT");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        GameObject simulator = new GameObject("OXIDE_SIMULATOR");
        simulator.AddComponent<OxideSimulator>();

        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "PLAYER_START_MARKER";
        marker.transform.position = new Vector3(0f, 0.08f, -5f);
        marker.transform.localScale = new Vector3(1.2f, 0.08f, 1.2f);
        SetMaterial(marker, new Color(0.15f, 0.55f, 0.95f));
        Object.DestroyImmediate(marker.GetComponent<Collider>());

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = simulator;
        Debug.Log("OXIDE Simulator: demo scene created at " + ScenePath);
        EditorUtility.DisplayDialog("OXIDE Simulator", "Demo scene created successfully. Press Play to run the local simulation.", "OK");
    }

    private static void SetMaterial(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;

        Material material = new Material(shader);
        material.color = color;
        renderer.sharedMaterial = material;
    }
}