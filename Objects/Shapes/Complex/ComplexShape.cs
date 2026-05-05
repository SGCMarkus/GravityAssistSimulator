using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GravityAssistSimulator.Objects.Shapes.Complex
{
    public abstract class ComplexShape
    {
        public Color color = Color.White;
        public int textureID = 0;

        public abstract void Draw();
    }
}
