using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DDBIMTeklaCustomPropertiesPlugin
{
    public class ListBoxWithAutosize : ListBox
    {
        [DefaultValue(true)]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public new bool AutoSize { get => base.AutoSize; set => base.AutoSize = value; }

        public ListBoxWithAutosize()
        {
            this.AutoSize = true;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            int textWidth = MeasureTextWidth();
            int prefferedWidth = Math.Max(textWidth, 20) + 5 + SystemInformation.VerticalScrollBarWidth;
            var size = new Size(prefferedWidth, this.Height);
            CorrectSizeToMinMax(ref size);
            return size;
        }

        private void CorrectSizeToMinMax(ref System.Drawing.Size size)
        {
            var maxSize = this.MaximumSize;
            var minSize = this.MinimumSize;
            size.Width = maxSize.Width > 0 ? Math.Min(maxSize.Width, size.Width) : size.Width;
            size.Width = minSize.Width > 0 ? Math.Max(minSize.Width, size.Width) : size.Width;
            size.Height = maxSize.Height > 0 ? Math.Min(maxSize.Height, size.Height) : size.Height;
            size.Height = minSize.Height > 0 ? Math.Max(minSize.Height, size.Height) : size.Height;
        }

        private int MeasureTextWidth()
        {
            int maxWidth = 10;

            foreach (var obj in this.Items)
            {
                string txt = obj.ToString();
                int width = GetTextWidth(txt);

                if (width > maxWidth)
                {
                    maxWidth = width;
                }
            }
            return maxWidth;
        }

        private static readonly Dictionary<Font, Dictionary<string, Size>> itemSizes = new Dictionary<Font, Dictionary<string, Size>>();

        private int GetTextWidth(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 1;

            if (itemSizes.TryGetValue(this.Font, out Dictionary<string, Size> sizes) == false)
            {
                sizes = new Dictionary<string, Size>();
                itemSizes.Add(this.Font, sizes);
            }

            if (sizes.TryGetValue(text, out Size size) == false)
            {
                size = TextRenderer.MeasureText(text, this.Font);
                sizes.Add(text, size);
            }

            return size.Width;
        }
    }
}
