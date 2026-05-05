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
    public class Orbit
    {
        private Vector3d[] _drawingOrbitCoordinates;
        private Vector3d[] _orbitCoordinates;

        public Vector3d[] OrbitCoordinates { 
            get { return _orbitCoordinates; }
            private set {
                _orbitCoordinates = value;
                _drawingOrbitCoordinates = GASMath.CbrtRadialVec(value);
            } }
        public Color color { get; }

        public Orbit(Color color)
        {
            OrbitCoordinates = new Vector3d[0];
            this.color = color;
        }

        public Orbit(List<Vector3d> coordinates)
        {
            OrbitCoordinates = coordinates.ToArray();
            this.color = Color.White;
        }

        public Orbit(List<Vector3d> coordinates, Color color)
        {
            OrbitCoordinates = coordinates.ToArray();
            this.color = color;
        }

        public void SetOrbitCoordinates(List<Vector3d> coords)
        {
            lock(this)
            {
                OrbitCoordinates = coords.ToArray();
            }
        }

        public void Draw(int index)
        {
            GL.PushMatrix();
            {
                GL.Color3(color);
                
                if(_drawingOrbitCoordinates.Length > 0)
                {
                    GL.Begin(PrimitiveType.LineStrip);
                    lock(this)
                    {
                        int i = index - 10000;
                        if (i < 0) i = 0;
                        int maxI = index + 10000;
                        if (maxI > _drawingOrbitCoordinates.Length)
                            maxI = _drawingOrbitCoordinates.Length;

                        for (; i < maxI; i += 300)
                        {
                            GL.Vertex3(_drawingOrbitCoordinates[i]);
                        }
                    }
                    GL.End();
                }

                GL.Color3(Color.White);
            }
            GL.PopMatrix();
        }

    }
}
