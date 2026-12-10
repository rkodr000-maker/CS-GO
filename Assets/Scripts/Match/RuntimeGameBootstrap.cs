using UnityEngine;

/// <summary>
/// Creates a playable first-person test arena when added to an empty scene object.
/// This is a runtime starter scene, not final Mirage art or a packaged APK.
/// </summary>
[DefaultExecutionOrder(-200)]
public sealed class RuntimeGameBootstrap : MonoBehaviour
{
    [SerializeField] private bool buildOnStart = true;
    [SerializeField] private Vector3 playerSpawn = new Vector3(0f, 1.1f, 31f);

    private void Start()
    {
        if (buildOnStart) Build();
    }

    [ContextMenu("Build Runtime Game")]
    public void Build()
    {
        if (GameObject.Find("Runtime Ground") != null) return;

        // A broad ground plane keeps the whole greybox playable.
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Runtime Ground";
        ground.transform.position = new Vector3(0f, -0.55f, 0f);
        ground.transform.localScale = new Vector3(150f, 1f, 150f);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.20f, 0.25f, 0.22f));

        // Lighting and a simple sky/background for a scene with no authored setup.
        if (FindFirstObjectByType<Light>() == null)
        {
            GameObject lightObject = new GameObject("Runtime Sun");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);

        GameObject map = new GameObject("Mirage Inspired Blockout");
        map.AddComponent<ProceduralMirageBlockout>();

        GameObject player = new GameObject("First Person Player");
        player.transform.position = playerSpawn;
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.34f;
        controller.center = new Vector3(0f, 0.9f, 0f);
        controller.stepOffset = 0.3f;
        controller.slopeLimit = 45f;

        GameObject cameraObject = new GameObject("Player Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 1.58f, 0f);
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        PlayerMotor motor = player.AddComponent<PlayerMotor>();
        // PlayerMotor automatically locates Camera.main as its first-person pivot.

        player.AddComponent<Health>();
        player.AddComponent<MobileControlsHUD>();

        // A visible, simple first-person weapon placeholder attached to the camera.
        GameObject weapon = GameObject.CreatePrimitive(PrimitiveType.Cube);
        weapon.name = "First Person Rifle Placeholder";
        weapon.transform.SetParent(cameraObject.transform, false);
        weapon.transform.localPosition = new Vector3(0.28f, -0.24f, 0.55f);
        weapon.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        weapon.transform.localScale = new Vector3(0.16f, 0.18f, 0.72f);
        weapon.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.12f, 0.16f, 0.13f));
        Destroy(weapon.GetComponent<Collider>());

        // Ensure the player starts facing into the arena.
        player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    }

    private static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }
}
