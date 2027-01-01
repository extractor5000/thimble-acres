using UnityEngine;
using UnityEngine.UIElements;

namespace ThimbleAcres.Unity.Ui
{
    /// <summary>
    /// 100%-ban kód-alapú UI Toolkit stílus-segédosztály (makett fa/pergamen paletta, 0 OnGUI — PLAN 5.1).
    /// </summary>
    public static class UiThemeBuilder
    {
        public static readonly Color PanelBg = new Color(0.15f, 0.12f, 0.09f, 0.88f);
        public static readonly Color PanelBorder = new Color(0.58f, 0.44f, 0.26f, 0.95f);
        public static readonly Color BtnBg = new Color(0.28f, 0.21f, 0.14f, 0.95f);
        public static readonly Color BtnActiveBg = new Color(0.42f, 0.56f, 0.24f, 0.98f);
        public static readonly Color TextLight = new Color(0.96f, 0.93f, 0.86f, 1f);
        public static readonly Color AccentGold = new Color(0.96f, 0.78f, 0.28f, 1f);

        public static VisualElement CreatePanel(bool row = true)
        {
            VisualElement el = new VisualElement();
            el.style.flexDirection = row ? FlexDirection.Row : FlexDirection.Column;
            el.style.backgroundColor = PanelBg;
            el.style.borderTopWidth = 2;
            el.style.borderBottomWidth = 2;
            el.style.borderLeftWidth = 2;
            el.style.borderRightWidth = 2;
            el.style.borderTopColor = PanelBorder;
            el.style.borderBottomColor = PanelBorder;
            el.style.borderLeftColor = PanelBorder;
            el.style.borderRightColor = PanelBorder;
            el.style.borderTopLeftRadius = 8;
            el.style.borderTopRightRadius = 8;
            el.style.borderBottomLeftRadius = 8;
            el.style.borderBottomRightRadius = 8;
            el.style.paddingLeft = 10;
            el.style.paddingRight = 10;
            el.style.paddingTop = 6;
            el.style.paddingBottom = 6;
            return el;
        }

        public static Label CreateLabel(string text, int fontSize = 14, Color? color = null, bool bold = false)
        {
            Label lbl = new Label(text);
            lbl.style.fontSize = fontSize;
            lbl.style.color = color ?? TextLight;
            lbl.style.unityFontStyleAndWeight = bold ? FontStyle.Bold : FontStyle.Normal;
            lbl.style.marginLeft = 4;
            lbl.style.marginRight = 6;
            return lbl;
        }

        public static Button CreateButton(string text, System.Action onClick, bool active = false)
        {
            Button btn = new Button(onClick) { text = text };
            btn.style.backgroundColor = active ? BtnActiveBg : BtnBg;
            btn.style.color = TextLight;
            btn.style.fontSize = 13;
            btn.style.unityFontStyleAndWeight = FontStyle.Bold;
            btn.style.borderTopWidth = 1;
            btn.style.borderBottomWidth = 1;
            btn.style.borderLeftWidth = 1;
            btn.style.borderRightWidth = 1;
            btn.style.borderTopColor = PanelBorder;
            btn.style.borderBottomColor = PanelBorder;
            btn.style.borderLeftColor = PanelBorder;
            btn.style.borderRightColor = PanelBorder;
            btn.style.borderTopLeftRadius = 5;
            btn.style.borderTopRightRadius = 5;
            btn.style.borderBottomLeftRadius = 5;
            btn.style.borderBottomRightRadius = 5;
            btn.style.paddingLeft = 10;
            btn.style.paddingRight = 10;
            btn.style.paddingTop = 4;
            btn.style.paddingBottom = 4;
            btn.style.marginLeft = 3;
            btn.style.marginRight = 3;
            return btn;
        }
    }
}
