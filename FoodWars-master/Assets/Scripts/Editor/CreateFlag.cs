using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class CreateFlag
{
    [MenuItem("FoodWars/Create Mast Flag")]
    public static void Create()
    {
        var mastil = GameObject.Find("Mástil");
        if (mastil == null)
        {
            Debug.LogError("[FoodWars] No se encontró 'Mástil' en la escena activa.");
            return;
        }

        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Assets/ToyWarsAzul.png");
        if (tex == null)
        {
            Debug.LogError("[FoodWars] No se encontró Assets/Assets/ToyWarsAzul.png");
            return;
        }

        var flagGo = new GameObject("Bandera");
        flagGo.transform.parent = mastil.transform;

        flagGo.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        flagGo.transform.localRotation = Quaternion.identity;
        flagGo.transform.localScale    = Vector3.one;

        float w = 5f;
        float h = 3f;

        Vector3[] verts = new Vector3[]
        {
            new Vector3(0f, 0f,  0f),
            new Vector3(w,  h * 0.5f, 0f),
            new Vector3(0f, h,   0f),
            new Vector3(0f, 0f,  0f),
            new Vector3(w,  h * 0.5f, 0f),
            new Vector3(0f, h,   0f),
        };

        Vector2[] uvs = new Vector2[]
        {
            new Vector2(0f, 0f),
            new Vector2(1f, 0.5f),
            new Vector2(0f, 1f),
            new Vector2(0f, 0f),
            new Vector2(1f, 0.5f),
            new Vector2(0f, 1f),
        };

        int[] tris = new int[] { 0, 2, 1,  3, 4, 5 };

        var mesh = new Mesh();
        mesh.name = "FlagMesh";
        mesh.vertices  = verts;
        mesh.uv        = uvs;
        mesh.triangles = tris;
        mesh.RecalculateNormals();

        string meshPath = "Assets/Assets/FlagMesh.asset";
        AssetDatabase.CreateAsset(mesh, meshPath);

        var mf = flagGo.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;

        var mr = flagGo.AddComponent<MeshRenderer>();

        var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
        var mat = new Material(shader);
        mat.SetTexture("_BaseMap", tex);
        mat.SetColor("_BaseColor", Color.white);

        string matPath = "Assets/Assets/BanderaMat.mat";
        AssetDatabase.CreateAsset(mat, matPath);
        AssetDatabase.SaveAssets();

        mr.sharedMaterial = mat;

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("[FoodWars] Bandera creada y asignada al Mástil.");
    }
}
