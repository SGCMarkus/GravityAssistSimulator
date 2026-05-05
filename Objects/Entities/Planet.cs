using GravityAssistSimulator.Objects.Shapes.Complex;
using GravityAssistSimulator.Utils;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GravityAssistSimulator.Objects.Entities
{
    public class Planet : Entity
    {
        public string Name { get; set; }

        private double _radius;
        public double Radius { get { return _radius; }
            set { _radius = value;
            DrawingRadius = Math.Cbrt(value);
                Console.WriteLine(DrawingRadius);
            }
        }

        public Color OrbitColor { get; set; }
        public int OrbitOffset { get; set; }

        public double DrawingRadius { get; private set; }

        private Sphere sphere;

        public Planet(Vector3d pos, double rad) : base(pos, new Vector3d(0, 0, 0))
        {
            Radius = rad;

            sphere = new Sphere(DrawingRadius, PlanetConstants.DRAWING_ACCURACY);
        }

        public Planet(Vector3d pos, double rad, int textureID) : base(pos, new Vector3d(0, 0, 0))
        {
            Radius = rad;
            sphere = new Sphere(DrawingRadius, PlanetConstants.DRAWING_ACCURACY, textureID);
        }

        public void DrawTrajectory(int curIndex)
        {
            GL.PushMatrix();
            {
                int offset = OrbitOffset * 60;
                int minI = curIndex - offset;
                if (minI < 0) minI = 0;
                int maxI = curIndex + offset;
                if (maxI > _drawingTrajectory.Length)
                    maxI = _drawingTrajectory.Length;

                //Console.WriteLine(_drawingTrajectory.Length);
                //Console.WriteLine(_drawingTrajectory[0]);
                //Console.WriteLine(_trajectory[0]);
                GL.Color3(OrbitColor);
                GL.Begin(PrimitiveType.LineStrip);
                for (int i = minI; i < maxI; i += offset/100/60)
                {
                    //Console.WriteLine(_drawingTrajectory[i]);
                    GL.Vertex3(_drawingTrajectory[i]);
                }
                GL.End();
            }
            GL.End();
        }

        public override void Draw()
        {
            //Objects.drawSphere(position, radius, 20);
            GL.PushMatrix();
            {
                GL.Translate(DrawingPosition);
                sphere.Draw();
            }
            GL.PopMatrix();
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
