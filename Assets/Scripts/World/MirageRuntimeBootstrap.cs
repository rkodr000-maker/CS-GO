using UnityEngine;

/// <summary>
/// Creates a playable test scene automatically when the project starts.
/// This keeps the first Android test build usable even before a scene is authored.
/// </summary>
public static class MirageRuntimeBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateRuntimeScene()
    {
        if (Object.FindObjectOfType<MirageRuntimeBootstrapMarker>() != null)
            return;

        GameObject marker = new GameObject("Mirage Runtime Bootstrap");
        marker.AddComponent<MirageRuntimeBootstrapMarker>();

        CreateLighting();
        CreateGround();

        GameObject map = new GameObject("Mirage Greybox Map");
        map.AddComponent<ProceduralMirageBlockout>();

        CreatePlayer();
        GameObject hud = new GameObject("Mobile Touch Controls");
        hud.AddComponent<MobileTouchControls>();
    }

    private static void CreateLighting()
    {
        GameObject lightObject = new GameObject("Sun");
        Light sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        RenderSettings.ambientLight = new Color(0.52f, 0.55f, 0.62f);
    }

    private static void CreateGround()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "World Ground";
        floor.transform.position = new Vector3(0f, -0.5f, 0f);
        floor.transform.localScale = new Vector3(110f, 1f, 110f);
        floor.GetComponent<Renderer>().material.color = new Color(0.34f, 0.38f, 0.32f);
    }

    private static void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 0.1f, -34f);

        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.34f;
        controller.center = new Vector3(0f, 0.9f, 0f);
        controller.stepOffset = 0.3f;
        controller.slopeLimit = 45f;

        GameObject pivot = new GameObject("Camera Pivot");
        pivot.transform.SetParent(player.transform, false);
        pivot.transform.localPosition = new Vector3(0f, 1.55f, 0f);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(pivot.transform, false);
        cameraObject.transform.localPosition = Vector3.zero;
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 75f;
        camera.nearClipPlane = 0.05f;
        cameraObject.AddComponent<AudioListener>();

        PlayerMotor motor = player.AddComponent<PlayerMotor>();
        // PlayerMotor discovers the tagged camera automatically.
    }
}

public sealed class MirageRuntimeBootstrapMarker : MonoBehaviour
{
}
