using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Image))]
public class MenuButtonHover : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("Sprites")]
    public Sprite normalSprite;
    public Sprite hoverSprite;

    private Image img;

    void Awake()
    {
        img = GetComponent<Image>();
        if (normalSprite == null)
            normalSprite = img.sprite;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverSprite != null)
            img.sprite = hoverSprite;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (normalSprite != null)
            img.sprite = normalSprite;
    }

#if UNITY_EDITOR
    void Reset()
    {
        TryAutoAssign();
    }

    void OnValidate()
    {
        if (hoverSprite == null)
            TryAutoAssign();
    }

    void TryAutoAssign()
    {
        var image = GetComponent<Image>();
        if (image == null || image.sprite == null) return;

        string spriteName = image.sprite.name;
        string spritePath = UnityEditor.AssetDatabase.GetAssetPath(image.sprite);

        if (string.IsNullOrEmpty(spritePath)) return;

        if (normalSprite == null)
            normalSprite = image.sprite;

        if (hoverSprite == null)
        {
            string folder = System.IO.Path.GetDirectoryName(spritePath).Replace('\\', '/');
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:Sprite Seleccionado", new[] { folder });

            foreach (var guid in guids)
            {
                string path   = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var    sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite != null)
                {
                    hoverSprite = sprite;
                    break;
                }
            }
        }
    }
#endif
}
