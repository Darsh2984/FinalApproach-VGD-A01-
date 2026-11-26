using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FinalApproach.Story
{
    /// <summary>
    /// A readable, camera-facing waypoint for required story interactions.
    /// Visibility is driven by story flags so the player only sees relevant destinations.
    /// </summary>
    public sealed class StoryWorldMarker : MonoBehaviour
    {
        [SerializeField] private string label = "OBJECTIVE";
        [SerializeField] private string[] requiredFlags = Array.Empty<string>();
        [SerializeField] private string completionFlag;
        [SerializeField] private float markerHeight = 2f;
        [SerializeField] private float maxVisibleDistance = 120f;
        [SerializeField] private bool optional;

        private Transform visualRoot;
        private Transform player;
        private Camera mainCamera;
        private float baseHeight;

        public void ConfigureMarker(string markerLabel, string[] requirements, string completedFlag,
            float height, bool isOptional = false)
        {
            label = markerLabel;
            requiredFlags = requirements ?? Array.Empty<string>();
            completionFlag = completedFlag;
            markerHeight = height;
            optional = isOptional;
        }

        private void Start()
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
            mainCamera = Camera.main;
            BuildVisual();
            EvaluateVisibility();
        }

        private void Update()
        {
            EvaluateVisibility();
            if (visualRoot == null || !visualRoot.gameObject.activeSelf)
                return;

            if (mainCamera == null)
                mainCamera = Camera.main;
            if (mainCamera != null)
                visualRoot.rotation = mainCamera.transform.rotation;

            float bob = Mathf.Sin(Time.unscaledTime * 2.5f) * 0.12f;
            visualRoot.position = transform.position + Vector3.up * (baseHeight + bob);

            if (mainCamera != null)
            {
                float distance = Vector3.Distance(mainCamera.transform.position, visualRoot.position);
                float scale = 0.0055f * Mathf.Clamp(distance / 9f, 0.9f, 2.2f);
                visualRoot.localScale = Vector3.one * scale;
            }
        }

        private void EvaluateVisibility()
        {
            if (visualRoot == null)
                return;

            StoryStateManager state = StoryStateManager.Instance;
            bool requirementsMet = state != null && state.HasAllFlags(requiredFlags);
            bool completed = state != null && !string.IsNullOrWhiteSpace(completionFlag) && state.HasFlag(completionFlag);
            bool inRange = player == null || Vector3.Distance(player.position, transform.position) <= maxVisibleDistance;
            visualRoot.gameObject.SetActive(requirementsMet && !completed && inRange);
        }

        private void BuildVisual()
        {
            baseHeight = markerHeight;
            Renderer[] targetRenderers = GetComponentsInChildren<Renderer>(true);
            if (targetRenderers.Length > 0)
            {
                Bounds targetBounds = targetRenderers[0].bounds;
                for (int index = 1; index < targetRenderers.Length; index++)
                    targetBounds.Encapsulate(targetRenderers[index].bounds);
                baseHeight = Mathf.Max(baseHeight, targetBounds.max.y - transform.position.y + markerHeight * 0.25f);
            }
            GameObject root = new("ObjectiveMarker_Visual", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            visualRoot = root.transform;
            visualRoot.position = transform.position + Vector3.up * baseHeight;

            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;
            canvas.worldCamera = mainCamera;
            RectTransform canvasRect = root.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(430f, 135f);

            Image background = CreateImage("Background", root.transform, new Color(0.025f, 0.055f, 0.10f, 0.92f));
            SetRect(background.rectTransform, Vector2.zero, new Vector2(430f, 108f));

            Image accent = CreateImage("GoldAccent", background.transform, new Color(1f, 0.68f, 0.12f, 1f));
            RectTransform accentRect = accent.rectTransform;
            accentRect.anchorMin = new Vector2(0f, 0f);
            accentRect.anchorMax = new Vector2(0f, 1f);
            accentRect.pivot = new Vector2(0f, 0.5f);
            accentRect.sizeDelta = new Vector2(12f, 0f);
            accentRect.anchoredPosition = Vector2.zero;

            TextMeshProUGUI heading = CreateText("Heading", background.transform,
                optional ? "OPTIONAL" : "CURRENT OBJECTIVE", 22f, FontStyles.Bold);
            heading.color = new Color(1f, 0.72f, 0.18f, 1f);
            heading.rectTransform.anchorMin = new Vector2(0f, 0.58f);
            heading.rectTransform.anchorMax = new Vector2(1f, 1f);
            heading.rectTransform.offsetMin = new Vector2(28f, 0f);
            heading.rectTransform.offsetMax = new Vector2(-18f, -6f);

            TextMeshProUGUI body = CreateText("Label", background.transform, label + "  •  APPROACH + PRESS E", 25f,
                FontStyles.Bold);
            body.rectTransform.anchorMin = new Vector2(0f, 0f);
            body.rectTransform.anchorMax = new Vector2(1f, 0.62f);
            body.rectTransform.offsetMin = new Vector2(28f, 8f);
            body.rectTransform.offsetMax = new Vector2(-18f, 0f);

            Image pointer = CreateImage("Pointer", root.transform, new Color(1f, 0.68f, 0.12f, 1f));
            SetRect(pointer.rectTransform, new Vector2(0f, -64f), new Vector2(30f, 30f));
            pointer.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        }

        private void OnDestroy()
        {
            if (visualRoot != null)
                Destroy(visualRoot.gameObject);
        }

        private static Image CreateImage(string name, Transform parent, Color color)
        {
            GameObject target = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            target.transform.SetParent(parent, false);
            Image image = target.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static TextMeshProUGUI CreateText(string name, Transform parent, string value, float size,
            FontStyles style)
        {
            GameObject target = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            target.transform.SetParent(parent, false);
            TextMeshProUGUI text = target.GetComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }

        private static void SetRect(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}
