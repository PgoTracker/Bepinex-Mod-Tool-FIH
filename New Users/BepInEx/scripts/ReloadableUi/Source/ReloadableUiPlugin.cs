// A using line lets us write the short names of types from a library.
// For example, we can write GameObject instead of UnityEngine.GameObject.
using BepInEx;                  // The BepInPlugin label that identifies our mod.
using BepInEx.Unity.IL2CPP;      // BasePlugin for this game's mod loader.
using Il2CppInterop.Runtime;     // Il2CppType tells Unity which component type to add.
using UnityEngine;              // GameObject, RectTransform, Vector2, and Color.
using UnityEngine.UI;           // Image draws the blue rectangle.

// An attribute is a label in square brackets that adds information about the
// class below it. This one gives the mod loader our unique ID, display name,
// and version, in that order. The ID should be unique to this mod.
[BepInPlugin("fih.examples.reloadableui", "Reloadable UI Example", "1.0.0")]
public sealed class ReloadableUiPlugin : BasePlugin
{
    // A class groups the mod's data and actions. "public" makes this class
    // accessible from outside it. "sealed" prevents inheritance from this class.
    // ": BasePlugin" means it starts with the features of a BepInEx plugin.

    // A field stores a value between method calls. This one remembers the
    // parent of all our UI so Unload() can find it later. "private" limits
    // access to this class. The underscore is a naming convention for a
    // private field. C# does not give it any special meaning.
    private GameObject _uiRoot;

    // ScriptEngine calls Load() when it enables or reloads the mod.
    // "override" supplies our version of a method from BasePlugin.
    // "void" means this method returns no value.
    public override void Load()
    {
        // "new" creates an object. The text is its name in Unity. A
        // RectTransform gives UI an area it can use for positioning and size.
        // Il2CppType.Of<RectTransform>() gives Unity the type of that component.
        _uiRoot = new GameObject("Reloadable UI Example", Il2CppType.Of<RectTransform>());

        // Normally Unity removes objects when a scene changes. Keep this
        // root when a player enters a level. Our Unload() must remove it.
        UnityEngine.Object.DontDestroyOnLoad(_uiRoot);

        // AddComponent creates a component and returns it. "var" lets the
        // compiler work out the type of the variable from the right side.
        // This variable is a Canvas, which draws UI under it.
        var canvas = _uiRoot.AddComponent<Canvas>();
        // This mode draws on the screen. Moving the game camera will not
        // move our panel around.
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        // Put the panel under the UI root. "false" tells Unity not to preserve
        // its previous world position. We'll position it inside the canvas.
        // As a child, the panel will be destroyed along with the root.
        var panel = new GameObject("Blue panel", Il2CppType.Of<RectTransform>());
        panel.transform.SetParent(_uiRoot.transform, false);

        // GetComponent finds a component that is already on the object.
        // We created this RectTransform when we created the panel.
        var rect = panel.GetComponent<RectTransform>();

        // A Vector2 holds two numbers, x and y. Anchors are measured from
        // 0 to 1 across the parent. x = 0 means left and y = 1 means top.
        // Matching anchors pin the panel to one corner without stretching it.
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);

        // The pivot is the point on the panel we position. Choose its
        // top-left corner, then move it 20 units right and 20 down.
        // Down is negative because Unity's UI y-axis points up.
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(20, -20);

        // With both anchors together, sizeDelta sets width and height.
        rect.sizeDelta = new Vector2(180, 36);

        // Image makes the panel visible. Color takes red, green, blue,
        // and opacity in that order. The "f" makes a number a float,
        // which is the type the Color constructor expects.
        var image = panel.AddComponent<Image>();
        image.color = new Color(0.15f, 0.45f, 0.9f, 0.9f);

        // Let clicks go through this decorative panel to the game underneath.
        image.raycastTarget = false;
    }

    // ScriptEngine calls Unload() when it disables or replaces the mod.
    // "bool" means the method returns true or false.
    public override bool Unload()
    {
        // "!=" means "is not equal to". "null" represents no object.
        // Load() could have stopped early, so check before using the field.
        if (_uiRoot != null)
        {
            // Destroy usually finishes at the end of the frame. Hide our
            // old panel now so it cannot overlap a newly loaded copy.
            _uiRoot.SetActive(false);

            // Destroy the root and all its children. We only remove UI
            // created by this mod. The game's own UI is a separate object.
            UnityEngine.Object.Destroy(_uiRoot);
            _uiRoot = null;
        }

        // Report that we have undone what this mod set up.
        return true;
    }
}
