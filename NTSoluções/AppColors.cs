using System;
using System.Collections.Generic;
using System.Text;

namespace NTSoluções
{
    internal class AppColors
    {
        public static readonly Color RedDebit = Color.FromArgb(200, 0, 0);
        public static readonly Color GreenRevenue = Color.FromArgb(0, 200, 0);

        public static readonly Color LightGreen = Color.FromArgb(146, 198, 100);

        public static readonly Color LightYellow = Color.FromArgb(255, 255, 39);

        public static readonly Color Success = Color.FromArgb(245, 130, 33);
        public static readonly Color Warning = Color.FromArgb(255, 193, 7);
        public static readonly Color Danger = Color.FromArgb(244, 67, 54);

        public static class Light
        {
            public static readonly Color Primary = Color.FromArgb(230, 230, 230);
            public static readonly Color Secondary = Color.FromArgb(245, 130, 33);
            public static readonly Color Background = Color.FromArgb(0, 0, 0);
            public static readonly Color BackgroundWhite = Color.FromArgb(255, 255, 255);

            public static readonly Color TextPrimary = Color.FromArgb(20, 20, 20);
            public static readonly Color TextSecondary = Color.FromArgb(230, 230, 230);
        }

        public static class Dark
        {
            public static readonly Color Primary = Color.FromArgb(120, 120, 120);
            public static readonly Color Secondary = Color.FromArgb(245, 130, 33);
            public static readonly Color Background = Color.FromArgb(60, 60, 60);
            public static readonly Color BackgroundWhite = Color.FromArgb(30, 30, 30);


            public static readonly Color TextSecondary = Color.FromArgb(245, 130, 33);
            public static readonly Color TextPrimary = Color.FromArgb(220, 220, 220);
        }
    }

    public static class AppFonts
    {
        public static Font Default => new Font("Segoe UI", 10f);
        
        public static Font Bold => new Font("Segoe UI", 10f, FontStyle.Bold);
        public static Font TitleBold => new Font("Segoe UI", 20f, FontStyle.Bold);

    }
}
