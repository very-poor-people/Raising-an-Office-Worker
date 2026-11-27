using System.Collections.Generic;
using OfficeWorker.Core;
using UnityEngine;
using UnityEngine.UI;

namespace OfficeWorker.Runtime
{
    public class TapFeedbackSpawner : MonoBehaviour
    {
        private class FloatingItem
        {
            public RectTransform Rect;
            public Text Label;
            public float Elapsed;
            public Vector2 StartPos;
            public Color BaseColor;
        }

        [SerializeField] private GameManager gameManager;
        [SerializeField] private RectTransform containerRect;
        [SerializeField] private RectTransform characterRect;

        private readonly Queue<FloatingItem> pool = new Queue<FloatingItem>();
        private readonly List<FloatingItem> active = new List<FloatingItem>();
        private float characterPunchTimer;

        private const float FloatDuration = 0.65f;
        private const float FloatDistance = 120f;

        public void Configure(GameManager manager, RectTransform container, RectTransform character)
        {
            if (gameManager != null)
            {
                gameManager.OnTapFeedback -= HandleTapFeedback;
            }

            gameManager = manager;
            containerRect = container;
            characterRect = character;

            if (isActiveAndEnabled && gameManager != null)
            {
                gameManager.OnTapFeedback += HandleTapFeedback;
            }
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnTapFeedback += HandleTapFeedback;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnTapFeedback -= HandleTapFeedback;
            }
        }

        private void HandleTapFeedback(Vector2 screenPos, double amount, bool isFever)
        {
            characterPunchTimer = 0.12f;

            if (containerRect == null)
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(containerRect, screenPos, null, out Vector2 localPos))
            {
                localPos = Vector2.zero;
            }

            FloatingItem item = pool.Count > 0 ? pool.Dequeue() : CreateFloatingItem();
            item.Elapsed = 0f;
            item.StartPos = localPos + new Vector2(Random.Range(-25f, 25f), 20f);
            item.BaseColor = isFever ? new Color(1f, 0.82f, 0.15f, 1f) : new Color(0.18f, 0.78f, 0.42f, 1f);
            item.Label.text = "+" + KoreanNumberFormatter.Format(amount);
            item.Label.color = item.BaseColor;
            item.Label.fontSize = isFever ? 42 : 34;
            item.Rect.anchoredPosition = item.StartPos;
            item.Rect.gameObject.SetActive(true);
            active.Add(item);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            if (characterRect != null)
            {
                if (characterPunchTimer > 0f)
                {
                    characterPunchTimer = Mathf.Max(0f, characterPunchTimer - dt);
                    float scale = 1f + 0.10f * (characterPunchTimer / 0.12f);
                    characterRect.localScale = new Vector3(scale, scale, 1f);
                }
                else if (characterRect.localScale != Vector3.one)
                {
                    characterRect.localScale = Vector3.one;
                }
            }

            for (int i = active.Count - 1; i >= 0; i--)
            {
                FloatingItem item = active[i];
                item.Elapsed += dt;
                float t = Mathf.Clamp01(item.Elapsed / FloatDuration);
                item.Rect.anchoredPosition = item.StartPos + new Vector2(0f, FloatDistance * t);

                Color c = item.BaseColor;
                c.a = 1f - t;
                item.Label.color = c;

                if (t >= 1f)
                {
                    item.Rect.gameObject.SetActive(false);
                    active.RemoveAt(i);
                    pool.Enqueue(item);
                }
            }
        }

        private FloatingItem CreateFloatingItem()
        {
            var go = new GameObject("FloatingIncomeText", typeof(RectTransform), typeof(Text), typeof(Outline));
            go.transform.SetParent(containerRect, false);

            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(360f, 64f);

            var label = go.GetComponent<Text>();
            label.font = KoreanFontProvider.GetFont();
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;

            var outline = go.GetComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.7f);
            outline.effectDistance = new Vector2(2f, -2f);

            return new FloatingItem
            {
                Rect = rect,
                Label = label
            };
        }
    }
}
