using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Encapsulate.WinForms.View
{
    public class ButtonColoring
    {
        private char buttonColorState = 'I';
        public char ButtonColorState { get { return buttonColorState; } set { buttonColorState = value; } }
        private char buttonHoveringColorState = 'R';
        public char ButtonHoveringColorState { get { return buttonHoveringColorState; } set { buttonHoveringColorState = value; } }

        
    }
}
