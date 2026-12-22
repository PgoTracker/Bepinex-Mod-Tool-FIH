using Il2CppInterop.Runtime;
using TMPro;
using UnityEngine;

namespace HelloFlipping
{
    // This class keeps the UI code in one place. The mod calls Show when it
    // loads and Hide when ScriptEngine disables it or replaces the DLL.
    internal sealed class ActiveLabel
    {
        // Keep the parent object so we can remove the whole UI together.
        private GameObject _root;

        internal void Show(string message)
        {
            // A RectTransform positions and sizes objects on a Unity canvas.
            _root = new GameObject("Hello Flipping UI", Il2CppType.Of<RectTransform>());
            Object.DontDestroyOnLoad(_root);
            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var labelObject = new GameObject("Active status", Il2CppType.Of<RectTransform>());
            // A child moves with its parent and is destroyed along with it.
            labelObject.transform.SetParent(_root.transform, false);
            var rect = labelObject.GetComponent<RectTransform>();

            // Anchor to the top-left corner, 20 units right and 20 down,
            // matching the original UI example. Unity's y-axis points up.
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(20, -20);
            rect.sizeDelta = new Vector2(420, 36);

            var label = labelObject.AddComponent<TextMeshProUGUI>();
            label.text = message;
            label.fontSize = 22;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            // Let clicks pass through this label to the game underneath.
            label.raycastTarget = false;
        }

        internal void Hide()
        {
            if (_root == null) return;

            // Unity destroys it at the end of the frame. Hide it immediately
            // so old text cannot overlap the new text during a reload.
            _root.SetActive(false);
            Object.Destroy(_root);
            _root = null;
        }
    }
}
