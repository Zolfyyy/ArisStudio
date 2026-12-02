using KoganeUnityLib;
using UnityEngine;

namespace ArisStudio.UI.Controller
{
    public class StoryDialogue : MonoBehaviour
    {
        public enum TextSize
        {
            Normal,
            Big,
            Small
        }

        public bool IsTyping => _isTyping;

        public float typeSpeed = 25f;

        [SerializeField]
        private TMP_Typewriter
            _nameTextWriter,
            _associationTextWriter,
            _contentTextWriter;
        [SerializeField] private DialogueIndicatorAnimation _continueIndicator;

        private bool _isTyping = false;

        void Start()
        {
            Reset();
        }

        public void Reset()
        {
            if (_isTyping)
            {
                _contentTextWriter.Skip();
            }

            _isTyping = false;
            _nameTextWriter.m_TMP_Text.text = "";
            _associationTextWriter.m_TMP_Text.text = "";
            _contentTextWriter.m_TMP_Text.text = "";
            _contentTextWriter.gameObject.SetActive(false);

            _continueIndicator.StopAnimate();
        }

        public void StartWriting(
            string name,
            string association,
            string text,
            TextSize textSize = TextSize.Normal)
        {
            _continueIndicator.StopAnimate();

            _nameTextWriter.gameObject.SetActive(true);
            _nameTextWriter.m_TMP_Text.text = name;
            _associationTextWriter.gameObject.SetActive(true);
            _associationTextWriter.m_TMP_Text.text = association;

            _isTyping = true;
            _contentTextWriter.m_TMP_Text.fontSize = GetTextSize(textSize);
            _contentTextWriter.gameObject.SetActive(true);
            _contentTextWriter.Play(
                text,
                typeSpeed,
                () =>
                {
                    _isTyping = false;
                    OnFinishedTyping();
                },
                false,
                true);
        }

        public void Skip()
        {
            if (!_isTyping)
            {
                return;
            }

            _contentTextWriter.Skip();
        }

        private void OnFinishedTyping()
        {
            _continueIndicator.StartAnimate();
        }

        private static float GetTextSize(TextSize textSize)
        {
            return textSize switch
            {
                TextSize.Big => 60,
                TextSize.Small => 32,
                _ => 42,
            };
        }
    }
}
