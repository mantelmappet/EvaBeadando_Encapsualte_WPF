using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encaplsulate.Model
{
    public class Tile
    {
        private Size notButtonSize;
        public Size NotButtonSize { get { return notButtonSize; } set { notButtonSize = value; } }
        private Point location;
        public Point Location { get { return location; } set { location = value; } }
        private char backColor;
        public char BackColor { get { return backColor; } set { backColor = value; } }
        private (int, int) tag;
        public (int, int) Tag { get { return tag; } set { tag = value; } }
    }
}
