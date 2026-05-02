using UnityEngine;
using TMPro;

namespace UI
{
    public class FloatingChitText : MonoBehaviour
    {
        public TMP_Text text;
        public float floatSpeed = 50f;
        public float fadeSpeed = .5f;

        private CanvasGroup canvasGroup;

        void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        public void SetValue(float value)
        {
            text.text = $"+{value:0}";
        }

        void Update()
        {
            var rt = GetComponent<RectTransform>();
            rt.localPosition += Vector3.up * floatSpeed * Time.deltaTime;
            
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            canvasGroup.alpha -= fadeSpeed * Time.deltaTime;

            if (canvasGroup.alpha <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}