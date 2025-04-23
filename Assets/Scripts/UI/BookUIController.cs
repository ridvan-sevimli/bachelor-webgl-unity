using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
    public class BookUIController : MonoBehaviour
    {
        private Label _contentLabel;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            // Referenzen holen
            _contentLabel = root.Q<Label>("ContentLabel");

            root.Q<Button>("Chapter1Button").clicked += () =>
                ShowContent("Willkommen zu Kapitel 1\nHier beginnt deine Reise...");

            root.Q<Button>("Chapter2Button").clicked += () =>
                ShowContent("Kapitel 2\nDu findest ein altes Geheimnis...");

            root.Q<Button>("Chapter3Button").clicked += () =>
                ShowContent("Kapitel 3\nDer letzte Kampf steht bevor.");
        }

        void ShowContent(string text)
        {
            _contentLabel.text = text;
        }
    }
}