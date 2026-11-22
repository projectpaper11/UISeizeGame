using UnityEngine;
using Febucci.UI.Styles;
using Febucci.UI;
using Scriptables.Animations.Appearances._Core;

namespace Scriptables.Styles
{
    [System.Serializable]
    public struct Style
    {
        public string styleTag;

        [TextArea] public string openingTag;
        [TextArea] public string closingTag;
        
        public Style(string styleTag, string openingTag, string closingTag)
        {
            this.styleTag = styleTag;
            this.openingTag = openingTag;
            this.closingTag = closingTag;
        }
    }
}