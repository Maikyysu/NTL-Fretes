using NTSoluções.Session;
using NTSoluções.Utilitys;
using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace NTSoluções.UI.Base
{
    public abstract class CardBaseControl : UserControl
    {
        protected readonly HoverShadowBehavior Hover;

        protected Rectangle EditIconRect;
        protected Rectangle DeleteIconRect;

        protected const int MaxShadowOffset = 8;

        protected virtual bool ShowAccentBar => false;
        protected virtual Color AccentBarColor => Color.Transparent;
        protected virtual int AccentBarWidth => 6;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsClickableCard { get; set; } = false;

        public CardLayoutType LayoutType { get; }

        public event Action? OnEdit;
        public event Action? OnDelete;
        public event Action? OnOpen;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowEditIcon { get; set; } = true;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowDeleteIcon { get; set; } = true;

        protected virtual Size DefaultSize =>
            LayoutType == CardLayoutType.Row
                ? new Size(0, 72)
                : new Size(180, 180);

        protected virtual Padding ContentPadding =>
            LayoutType == CardLayoutType.Row
                ? new Padding(12, 8, 12, 8)
                : new Padding(12);

        protected int CornerRadius =>
            LayoutType == CardLayoutType.Row ? 6 : 10;

        private enum ActionIconType
        {
            None,
            Edit,
            Delete
        }

        public enum ActionIconAlignment
        {
            TopRight,
            RightCenter,
            BottomRight
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ActionIconAlignment ActionIconsAlignment { get; set; }
            = ActionIconAlignment.TopRight;

        private ActionIconType _hoveredActionIcon = ActionIconType.None;

        protected bool IsDarkTheme =>
            UserSession.CurrentUser?.Theme == ThemeMode.Dark;

        protected Color PageBackColor =>
            IsDarkTheme
                ? AppColors.Dark.Background
                : AppColors.Light.Primary;

        protected Color CardBackColor =>
            IsDarkTheme
                ? AppColors.Dark.BackgroundWhite
                : AppColors.Light.BackgroundWhite;

        protected Color CardMainTextColor =>
            IsDarkTheme
                ? AppColors.Dark.TextPrimary
                : AppColors.Light.TextPrimary;

        protected Color CardMutedTextColor =>
            IsDarkTheme
                ? Color.Gainsboro
                : Color.DimGray;

        protected Color CardAccentColor =>
            IsDarkTheme
                ? AppColors.Dark.Primary
                : AppColors.LightYellow;

        protected Color CardBorderColor =>
            IsDarkTheme
                ? Color.FromArgb(85, 85, 85)
                : Color.Gainsboro;

        protected Color CardShadowColor =>
            IsDarkTheme
                ? Color.FromArgb(90, 0, 0, 0)
                : Color.FromArgb(80, 0, 0, 0);

        protected virtual string EditIconGlyph => "\uE70F";
        protected virtual string DeleteIconGlyph => "\uE74D";

        protected CardBaseControl(CardLayoutType layoutType)
        {
            LayoutType = layoutType;

            Size = DefaultSize;

            if (LayoutType == CardLayoutType.Row)
                Dock = DockStyle.Top;
            else
                Dock = DockStyle.None;

            Hover = new HoverShadowBehavior(this);
            Hover.OnInvalidate += Invalidate;

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true
            );

            UpdateStyles();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            BackColor = Parent?.BackColor ?? PageBackColor;

            if (LayoutType == CardLayoutType.Row && Parent != null)
            {
                Width = Parent.ClientSize.Width;
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int shadowOffset = Hover.ShadowOffset;
            int radius = CornerRadius;

            var animatedCardRect = new Rectangle(
                shadowOffset,
                shadowOffset,
                ClientRectangle.Width - shadowOffset * 2,
                ClientRectangle.Height - shadowOffset * 2
            );

            var contentRect = new Rectangle(
                MaxShadowOffset,
                MaxShadowOffset,
                ClientRectangle.Width - MaxShadowOffset * 2,
                ClientRectangle.Height - MaxShadowOffset * 2
            );

            DrawShadow(e.Graphics, animatedCardRect, radius, shadowOffset);
            DrawBackground(e.Graphics, animatedCardRect, radius);

            if (ShowAccentBar)
                DrawAccentBar(e.Graphics, animatedCardRect, radius);

            DrawBorder(e.Graphics, animatedCardRect, radius);

            DrawContent(e.Graphics, contentRect);
            DrawActionIcons(e.Graphics);

            base.OnPaint(e);
        }

        #region Drawing pipeline

        protected virtual void DrawShadow(
            Graphics g,
            Rectangle cardRect,
            int radius,
            int shadowOffset)
        {
            using var shadowBrush = new SolidBrush(CardShadowColor);

            var shadowRect = cardRect;
            shadowRect.Offset(shadowOffset / 2, shadowOffset / 2);

            using var path = GraphicsExtensions.RoundedRect(shadowRect, radius);

            g.FillPath(shadowBrush, path);
        }

        protected virtual void DrawBackground(
            Graphics g,
            Rectangle cardRect,
            int radius)
        {
            using var brush = new SolidBrush(CardBackColor);
            using var path = GraphicsExtensions.RoundedRect(cardRect, radius);

            g.FillPath(brush, path);
        }

        protected virtual void DrawBorder(
            Graphics g,
            Rectangle cardRect,
            int radius)
        {
            using var pen = new Pen(
                Hover.IsHovered ? CardAccentColor : CardBorderColor,
                1.4f);

            using var path = GraphicsExtensions.RoundedRect(cardRect, radius);

            g.DrawPath(pen, path);
        }

        protected abstract void DrawContent(Graphics g, Rectangle cardRect);

        protected virtual void DrawActionIcons(Graphics g)
        {
            int size = LayoutType == CardLayoutType.Row ? 26 : 30;
            int spacing = 6;
            int safeInset = MaxShadowOffset + CornerRadius + 6;

            int y;

            if (ActionIconsAlignment == ActionIconAlignment.TopRight)
            {
                y = safeInset;
            }
            else if (ActionIconsAlignment == ActionIconAlignment.RightCenter)
            {
                y = (Height - size) / 2;
            }
            else
            {
                y = Height - safeInset - size;
            }

            int xDelete = Width - safeInset - size;
            int xEdit = xDelete - size - spacing;

            if (ShowEditIcon)
            {
                EditIconRect = new Rectangle(xEdit, y, size, size);

                DrawIcon(
                    g,
                    EditIconRect,
                    EditIconGlyph,
                    _hoveredActionIcon == ActionIconType.Edit,
                    0.62f);
            }
            else
            {
                EditIconRect = Rectangle.Empty;
            }

            if (ShowDeleteIcon)
            {
                DeleteIconRect = new Rectangle(xDelete, y, size, size);

                DrawIcon(
                    g,
                    DeleteIconRect,
                    DeleteIconGlyph,
                    _hoveredActionIcon == ActionIconType.Delete,
                    0.62f);
            }
            else
            {
                DeleteIconRect = Rectangle.Empty;
            }
        }

        protected virtual void DrawAccentBar(
            Graphics g,
            Rectangle cardRect,
            int radius)
        {
            using var path = GraphicsExtensions.RoundedRect(cardRect, radius);

            var previousClip = g.Clip.Clone();

            g.SetClip(path);

            var barRect = new Rectangle(
                cardRect.X,
                cardRect.Y,
                AccentBarWidth,
                cardRect.Height
            );

            using var brush = new SolidBrush(AccentBarColor);

            g.FillRectangle(brush, barRect);

            g.SetClip(previousClip, CombineMode.Replace);

            previousClip.Dispose();
        }

        #endregion

        #region Mouse handling

        protected virtual bool ShouldHandleCardClick(MouseEventArgs e)
        {
            return true;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {

            if (e.Button != MouseButtons.Left)
                return;

            if (ShowEditIcon && EditIconRect.Contains(e.Location))
            {
                OnEdit?.Invoke();
                return;
            }

            if (ShowDeleteIcon && DeleteIconRect.Contains(e.Location))
            {
                OnDelete?.Invoke();
                return;
            }

            if (IsClickableCard && ShouldHandleCardClick(e))
            {
                OnOpen?.Invoke();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            var previous = _hoveredActionIcon;

            if (ShowEditIcon && EditIconRect.Contains(e.Location))
                _hoveredActionIcon = ActionIconType.Edit;
            else if (ShowDeleteIcon && DeleteIconRect.Contains(e.Location))
                _hoveredActionIcon = ActionIconType.Delete;
            else
                _hoveredActionIcon = ActionIconType.None;

            Cursor = (_hoveredActionIcon != ActionIconType.None || IsClickableCard)
                ? Cursors.Hand
                : Cursors.Default;

            if (previous != _hoveredActionIcon)
                Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            _hoveredActionIcon = ActionIconType.None;
            Cursor = Cursors.Default;

            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color back = Parent?.BackColor ?? PageBackColor;

            using var brush = new SolidBrush(back);

            e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        #endregion

        #region Helpers

        public void SetContextMenu(ContextMenuStrip menu)
        {
            ContextMenuStrip = menu;
        }

        protected void DrawIcon(
            Graphics g,
            Rectangle rect,
            string glyph,
            bool hovered,
            float scale = 0.65f)
        {
            if (hovered)
            {
                var hoverRect = rect;
                hoverRect.Inflate(4, 4);

                using var brush = new SolidBrush(
                    Color.FromArgb(40, CardAccentColor));

                g.FillEllipse(brush, hoverRect);
            }

            using var font = new Font(
                "Segoe MDL2 Assets",
                rect.Height * scale);

            TextRenderer.DrawText(
                g,
                glyph,
                font,
                rect,
                CardMainTextColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter
            );
        }

        #endregion
    }
}