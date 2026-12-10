using UnityEngine;

/// <summary>
/// Creates a lightweight, original Mirage-inspired greybox layout at runtime.
/// Attach to an empty GameObject in a test scene and press Play.
/// This is functional blockout geometry, not final art or a replica of a Valve map.
/// </summary>
public class ProceduralMirageBlockout : MonoBehaviour
{
    [Header("Layout")]
    [SerializeField] private bool buildOnStart = true;
    [SerializeField] private float laneWidth = 6f;
    [SerializeField] private float wallHeight = 3.2f;
    [SerializeField] private Material wallMaterial;
    [SerializeField] private Material coverMaterial;
    [SerializeField] private Material siteMaterial;

    private Transform generated;

    private void Start()
    {
        if (buildOnStart) Build();
    }

    [ContextMenu("Build Blockout")]
    public void Build()
    {
        Transform old = transform.Find("GeneratedBlockout");
        if (old != null)
        {
            if (Application.isPlaying) Destroy(old.gameObject);
            else DestroyImmediate(old.gameObject);
        }

        generated = new GameObject("GeneratedBlockout").transform;
        generated.SetParent(transform, false);

        // Central mid lane and connecting corridors.
        Wall("Mid_North", new Vector3(0, wallHeight * .5f, 12), new Vector3(28, wallHeight, 1));
        Wall("Mid_South", new Vector3(0, wallHeight * .5f, -12), new Vector3(28, wallHeight, 1));
        Wall("Mid_West", new Vector3(-14, wallHeight * .5f, 0), new Vector3(1, wallHeight, 24));
        Wall("Mid_East", new Vector3(14, wallHeight * .5f, 0), new Vector3(1, wallHeight, 24));

        // A-side courtyard.
        Room("A_Courtyard", new Vector3(-23, 0, 20), new Vector2(22, 18));
        SiteMarker("Bombsite_A", new Vector3(-23, .08f, 20), new Vector3(7, .15f, 7));
        Cover("A_Crate_01", new Vector3(-28, 1, 17), new Vector3(2.2f, 2, 2.2f));
        Cover("A_Crate_02", new Vector3(-18, .75f, 23), new Vector3(2.6f, 1.5f, 2));
        Cover("A_Barrier", new Vector3(-23, .65f, 12), new Vector3(5, 1.3f, 1.2f));

        // B-side courtyard.
        Room("B_Courtyard", new Vector3(23, 0, -20), new Vector2(22, 18));
        SiteMarker("Bombsite_B", new Vector3(23, .08f, -20), new Vector3(7, .15f, 7));
        Cover("B_Crate_01", new Vector3(18, 1, -17), new Vector3(2.2f, 2, 2.2f));
        Cover("B_Crate_02", new Vector3(28, .75f, -23), new Vector3(2.6f, 1.5f, 2));
        Cover("B_Barrier", new Vector3(23, .65f, -12), new Vector3(5, 1.3f, 1.2f));

        // Team spawn compounds and connector walls.
        Room("CT_Spawn", new Vector3(0, 0, -31), new Vector2(24, 12));
        Room("T_Spawn", new Vector3(0, 0, 31), new Vector2(24, 12));
        Cover("Mid_Box_01", new Vector3(-4, 1, 0), new Vector3(2, 2, 2));
        Cover("Mid_Box_02", new Vector3(4, .75f, 4), new Vector3(2.5f, 1.5f, 1.8f));
        Cover("Connector_Stack", new Vector3(10, 1, -7), new Vector3(3, 2, 2));
    }

    private void Room(string id, Vector3 center, Vector2 size)
    {
        float t = 1f;
        Wall(id + "_North", center + new Vector3(0, wallHeight * .5f, size.y * .5f), new Vector3(size.x, wallHeight, t));
        Wall(id + "_South", center + new Vector3(0, wallHeight * .5f, -size.y * .5f), new Vector3(size.x, wallHeight, t));
        Wall(id + "_East", center + new Vector3(size.x * .5f, wallHeight * .5f, 0), new Vector3(t, wallHeight, size.y));
        Wall(id + "_West", center + new Vector3(-size.x * .5f, wallHeight * .5f, 0), new Vector3(t, wallHeight, size.y));
    }

    private void Wall(string id, Vector3 position, Vector3 scale)
    {
        CreateBox(id, position, scale, wallMaterial);
    }

    private void Cover(string id, Vector3 position, Vector3 scale)
    {
        CreateBox(id, position, scale, coverMaterial);
    }

    private void SiteMarker(string id, Vector3 position, Vector3 scale)
    {
        CreateBox(id, position, scale, siteMaterial);
    }

    private void CreateBox(string id, Vector3 position, Vector3 scale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
        item.name = id;
        item.transform.SetParent(generated, false);
        item.transform.localPosition = position;
        item.transform.localScale = scale;
        if (material != null) item.GetComponent<Renderer>().sharedMaterial = material;
    }
}
