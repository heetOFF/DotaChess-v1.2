using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp3
{
    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            // Enable default double buffering and other styles for flicker reduction
            this.DoubleBuffered = true; // This works inside a derived class
            this.SetStyle(ControlStyles.UserPaint |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.ResizeRedraw |
                          ControlStyles.OptimizedDoubleBuffer,
                          true);
        }
    }
}


