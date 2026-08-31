using System;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame
{
    public class BuildVersionText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI versionText;
        private void Awake()
        {
            versionText.text = $"version {Application.version}";
        }
    }
}