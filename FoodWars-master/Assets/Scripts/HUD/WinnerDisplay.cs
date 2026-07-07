using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class WinnerDisplay : MonoBehaviour
{
    public GameObject[]    characterPrefabs;
    public AnimationClip[] waveClips;

    [Header("Encuadre")]
    public Vector2 viewSize        = new Vector2(560f, 760f);
    public Vector2 viewAnchoredPos = new Vector2(0f, 40f);
    public float   framingMargin   = 1.35f;
    public float   modelYRotation  = 160f;

    private const int WinnerLayer = 30;

    private PlayableGraph         _graph;
    private AnimationClipPlayable _clipPlayable;
    private float                 _clipLength;

    void Start()
    {
        int winner  = PlayerPrefs.GetInt("Winner", 1);
        int p1Index = PlayerPrefs.GetInt("P1_AssetIndex", 0);
        int p2Index = PlayerPrefs.GetInt("P2_AssetIndex", 1);
        int index   = winner == 1 ? p1Index : p2Index;

        if (characterPrefabs == null || index < 0 || index >= characterPrefabs.Length)
            return;
        if (characterPrefabs[index] == null) return;

        Vector3 anchor = new Vector3(1000f, 1000f, 1000f);

        GameObject model = Instantiate(characterPrefabs[index], anchor, Quaternion.Euler(0, modelYRotation, 0));
        model.transform.localScale = Vector3.one;
        StripGameplay(model);
        SetLayerRecursive(model, WinnerLayer);

        foreach (var smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            smr.updateWhenOffscreen = true;

        PlayWave(model, index);

        Bounds bounds = CalculateBounds(model, anchor);

        var rt = new RenderTexture(512, 700, 24, RenderTextureFormat.ARGB32);
        rt.antiAliasing = 2;
        rt.Create();

        var camGo = new GameObject("WinnerCamera");
        var cam   = camGo.AddComponent<Camera>();
        cam.clearFlags      = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0, 0, 0, 0);
        cam.cullingMask     = 1 << WinnerLayer;
        cam.targetTexture   = rt;
        cam.fieldOfView     = 35f;
        cam.nearClipPlane   = 0.05f;
        cam.farClipPlane    = 50f;

        float height   = Mathf.Max(bounds.size.y, 0.5f);
        float distance = (height * framingMargin) / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        Vector3 center = bounds.center;
        camGo.transform.position = center + new Vector3(0f, 0f, -distance);
        camGo.transform.LookAt(center);

        var lightGo = new GameObject("WinnerLight");
        var light   = lightGo.AddComponent<Light>();
        light.type            = LightType.Directional;
        light.intensity       = 1.3f;
        light.cullingMask     = 1 << WinnerLayer;
        lightGo.transform.rotation = Quaternion.Euler(30f, 200f, 0f);

        var mainCam = Camera.main;
        if (mainCam != null) mainCam.cullingMask &= ~(1 << WinnerLayer);

        CreateRawImage(rt);
    }

    Bounds CalculateBounds(GameObject model, Vector3 fallback)
    {
        var renderers = model.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return new Bounds(fallback + Vector3.up, Vector3.one * 2f);

        Bounds b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);
        return b;
    }

    void CreateRawImage(RenderTexture rt)
    {
        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Transform parent = canvas.transform;
        var panel = canvas.transform.Find("VictoryPanel");
        if (panel != null) parent = panel;

        var go  = new GameObject("WinnerView");
        go.transform.SetParent(parent, false);
        go.transform.SetSiblingIndex(0);

        var raw = go.AddComponent<RawImage>();
        raw.texture       = rt;
        raw.raycastTarget = false;

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin        = new Vector2(0.5f, 0.5f);
        rect.anchorMax        = new Vector2(0.5f, 0.5f);
        rect.pivot            = new Vector2(0.5f, 0.5f);
        rect.sizeDelta        = viewSize;
        rect.anchoredPosition = viewAnchoredPos;
    }

    void PlayWave(GameObject model, int index)
    {
        var animator = model.GetComponentInChildren<Animator>();
        if (animator == null) animator = model.AddComponent<Animator>();
        animator.applyRootMotion           = false;
        animator.runtimeAnimatorController  = null;
        animator.cullingMode               = AnimatorCullingMode.AlwaysAnimate;

        AnimationClip clip = (waveClips != null && index < waveClips.Length) ? waveClips[index] : null;
        if (clip == null) return;

        _clipLength = clip.length;
        _graph = PlayableGraph.Create("WinnerWave");
        var output = AnimationPlayableOutput.Create(_graph, "out", animator);
        _clipPlayable = AnimationClipPlayable.Create(_graph, clip);
        output.SetSourcePlayable(_clipPlayable);
        _graph.Play();
        _graph.Evaluate(0f);
    }

    void Update()
    {
        if (_graph.IsValid() && _clipLength > 0f)
        {
            if (_clipPlayable.GetTime() >= _clipLength)
                _clipPlayable.SetTime(0);
        }
    }

    void OnDestroy()
    {
        if (_graph.IsValid()) _graph.Destroy();
    }

    static void StripGameplay(GameObject go)
    {
        foreach (var c in go.GetComponentsInChildren<Collider>()) Destroy(c);
        foreach (var rb in go.GetComponentsInChildren<Rigidbody>()) Destroy(rb);
        var pc = go.GetComponent<PlayerController>();
        if (pc != null) Destroy(pc);
        var ai = go.GetComponent<AIController>();
        if (ai != null) Destroy(ai);
        var h = go.GetComponent<Health>();
        if (h != null) Destroy(h);
    }

    static void SetLayerRecursive(GameObject go, int layer)
    {
        go.layer = layer;
        foreach (Transform t in go.transform)
            SetLayerRecursive(t.gameObject, layer);
    }
}
