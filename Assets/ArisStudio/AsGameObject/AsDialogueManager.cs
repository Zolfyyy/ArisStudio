using System.Collections.Generic;
using ArisStudio.Core;
using ArisStudio.UI.Controller;
using ArisStudio.Utils;
using KoganeUnityLib;
using UnityEngine;

namespace ArisStudio.AsGameObject
{
    public class AsDialogueManager : Singleton<AsDialogueManager>
    {
        [SerializeField] private StoryDialogue _storyDialogue;
        [SerializeField] TMP_Typewriter m_MiddleText, m_BottomText;

        List<TMP_Typewriter> currentlyTyping = new List<TMP_Typewriter>(); // store TMP that currently typing.

        void Start()
        {
        }

        /// <summary>
        /// Initialize the dialogue components.
        /// </summary>
        public void AsDialogueInit()
        {
            m_MiddleText.transform.parent.gameObject.SetActive(true);
            m_BottomText.transform.parent.gameObject.SetActive(true);

            m_MiddleText.m_TMP_Text.text = "";
            m_MiddleText.gameObject.SetActive(false);
            m_BottomText.m_TMP_Text.text = "";
            m_BottomText.gameObject.SetActive(false);
        }

        /// <summary>
        /// Make a typing effect on a TMP.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="tmp_typewriter"></param>
        private void TypingText(string text, TMP_Typewriter tmp_typewriter)
        {
            MainManager.Instance.IsTyping = true;
            currentlyTyping.Add(tmp_typewriter);

            tmp_typewriter.Play
            (
                text: text.Replace("<br>", "\n"),
                speed: SettingsManager.Instance.currentTypingSpeed,
                onComplete: () =>
                {
                    MainManager.Instance.IsTyping = false;
                },
                // ルビがある行とない行で高さが変動しないようにするにはtrue
                fixedLineHeight: false,
                // 1行目にルビがある時、TextMeshProのMargin機能を使って位置調整
                autoMarginTop: true
            );
        }

        /// <summary>
        /// Skip all registered typing text.
        /// </summary>
        public void SkipTypingText()
        {
            foreach (TMP_Typewriter typewriter in currentlyTyping)
                typewriter.Skip();

            currentlyTyping.Clear();

            if (_storyDialogue.enabled)
            {
                _storyDialogue.Skip();
            }
        }

        private void SetDefaultDialogueText(string[] asDialogueCommand, int offset = 0)
        {
            string name = string.Empty;
            string association = string.Empty;
            string text = string.Empty;

            switch (asDialogueCommand.Length)
            {
                case 1:
                    break;
                case 2:
                    text = asDialogueCommand[1 + offset];
                    break;
                case 3:
                    name = asDialogueCommand[1 + offset];
                    text = asDialogueCommand[2 + offset];
                    break;
                default:
                    name = asDialogueCommand[1 + offset];
                    association = asDialogueCommand[2 + offset];
                    text = asDialogueCommand[3 + offset];
                    break;
            }

            _storyDialogue.gameObject.SetActive(true);
            _storyDialogue.StartWriting(name, association, text);
        }

        private void SetDefaultDialogueTextSize(string size)
        {
            /*
            m_ContentText.m_TMP_Text.text = "";
            m_ContentText.m_TMP_Text.fontSize = size switch
            {
                "big" => 60,
                "small" => 32,
                "medium" => 42,
                _ => m_ContentText.m_TMP_Text.fontSize
            };
            */
        }

        public void AsDialogueCommand(string[] asDialogueCommand)
        {
            switch (asDialogueCommand[0])
            {
                case "mt":
                case "middle_text":
                case "mtc":
                    m_MiddleText.gameObject.SetActive(true);
                    TypingText(asDialogueCommand[1], m_MiddleText);
                    break;

                case "bt":
                case "bottom_text":
                case "btc":
                    m_BottomText.gameObject.SetActive(true);
                    TypingText(asDialogueCommand[1], m_BottomText);
                    break;

                case "t":
                case "txt":
                case "tc":
                    SetDefaultDialogueText(asDialogueCommand);
                    break;

                case "th":
                    SetDefaultDialogueText(asDialogueCommand, 1);
                    break;

                case "text":
                    switch (asDialogueCommand[1])
                    {
                        case "hide":
                            _storyDialogue.gameObject.SetActive(false);
                            break;

                        case "speed": // formerly interval
                            _storyDialogue.typeSpeed = float.Parse(asDialogueCommand[2]);
                            break;

                        case "size":
                            SetDefaultDialogueTextSize(asDialogueCommand[2]);
                            break;
                    }
                    break;
            }
        }
    }
}
