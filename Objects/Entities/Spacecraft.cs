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
    public class Spacecraft : Entity
    {
        public bool[] IsCollided { get; set; }
        public Planet[] GravitationalInfluences { get; set; }
        public Planet CurrentGravitationalInfluence { get; set; }
        public Planet[] ClosestPlanets { get; set; }
        public Planet ClosestPlanet { get; set; }


        private double width = 2;
        private double height = 2;
        private double length = 6;

        public Spacecraft(Vector3d pos, Vector3d s) : base(pos, s)
        {
            
        }

        public void DrawTrajectory(int curIndex)
        {
            GL.PushMatrix();
            {
                int offset = 100000000;
                offset = 60*10000;
                int minI = curIndex - offset;
                if (minI < 0) minI = 0;
                int maxI = curIndex + offset;
                if (maxI > _drawingTrajectory.Length)
                    maxI = _drawingTrajectory.Length;

                GL.Color3(Color.White);
                GL.Begin(PrimitiveType.LineStrip);
                for (int i = minI; i < maxI; i += 1*60)
                {
                    if (GravitationalInfluences != null && GravitationalInfluences[i] != null && GravitationalInfluences[i].Name.Equals(PlanetConstants.SUN))
                    {
                        GL.Vertex3(_drawingTrajectory[i]);
                    }
                    else if (GravitationalInfluences[i] != null && CurrentGravitationalInfluence != null)
                    {
                        var curPlanet = GravitationalInfluences[i].Trajectory[i];
                        //Console.WriteLine(GravitationalInfluences[i].Name);
                        GL.Vertex3(GASMath.CbrtRadialVec(curPlanet) + GASMath.CbrtRadialVec(_trajectory[i] - curPlanet));
                        //GL.Translate(curPlanet);
                        //GL.Vertex3( + GASMath.CbrtRadialVec(_trajectory[i] - curPlanet));
                    }
                }
                GL.End();
            }
            GL.End();
        }

        public void DrawTrajectory(int curIndex, Dictionary<DateTime, Dictionary<string, Vector3d>> planetPositionData, DateTime[] planetPositionDates)
        {
            GL.PushMatrix();
            {
                int offset = 100000000;
                offset = 10000;
                int minI = curIndex - offset;
                if (minI < 0) minI = 0;
                int maxI = curIndex + offset;
                if (maxI > _drawingTrajectory.Length)
                    maxI = _drawingTrajectory.Length;

                GL.Color3(Color.White);
                GL.Begin(PrimitiveType.LineStrip);
                for (int i = minI; i < maxI; i += 1)
                {
                    //Console.WriteLine(i);
                    if (GravitationalInfluences != null && GravitationalInfluences[i].Name.Equals(PlanetConstants.SUN))
                    {
                        GL.Vertex3(_drawingTrajectory[i]);
                    }
                    else if (GravitationalInfluences[i] != null && CurrentGravitationalInfluence != null)
                    {
                        var curPlanet = planetPositionData[planetPositionDates[i]][GravitationalInfluences[i].Name];

                        GL.Vertex3(GASMath.CbrtRadialVec(curPlanet) + GASMath.CbrtRadialVec(_trajectory[i] - curPlanet));
                    }
                    
                    //GL.Vertex3(_drawingTrajectory[i]);
                }
                GL.End();
            }
            GL.End();
        }

        public override void Draw()
        {
            GL.PushMatrix();
            {
                var origOrient = Vector3d.UnitY;
                var newOrient = Velocity.Normalized();

                if (CurrentGravitationalInfluence != null && CurrentGravitationalInfluence.Name.Equals(PlanetConstants.SUN))
                {
                    GL.Translate(DrawingPosition);

                } else if (CurrentGravitationalInfluence != null)
                {
                    GL.Translate(CurrentGravitationalInfluence.DrawingPosition);
                    GL.Translate(GASMath.CbrtRadialVec(Position - CurrentGravitationalInfluence.Position));
                    //Console.WriteLine(CurrentGravitationalInfluence.Velocity);
                    newOrient = (Velocity - CurrentGravitationalInfluence.Velocity).Normalized();

                } else
                {
                    GL.Translate(GravitationalInfluences[0].DrawingPosition);
                    GL.Translate(GASMath.CbrtRadialVec(Position - GravitationalInfluences[0].Position));
                    //Console.WriteLine(GravitationalInfluences[0].Velocity);
                    newOrient = (Velocity - GravitationalInfluences[0].Velocity).Normalized();
                }

                var angle = MathHelper.RadiansToDegrees(Vector3d.CalculateAngle(origOrient, newOrient));
                var plane = Vector3d.Cross(origOrient, newOrient);

                GL.Rotate(angle, plane);

                GL.Begin(PrimitiveType.Quads);
                #region Body
                GL.Vertex3(-width / 2, +length / 2 - length / 4, +height / 2);
                GL.Vertex3(-width / 2, -length / 2, +height / 2);
                GL.Vertex3(+width / 2, -length / 2, +height / 2);
                GL.Vertex3(+width / 2, +length / 2 - length / 4, +height / 2);

                GL.Vertex3(+width / 2, +length / 2 - length / 4, +height / 2);
                GL.Vertex3(+width / 2, -length / 2, +height / 2);
                GL.Vertex3(+width / 2, -length / 2, -height / 2);
                GL.Vertex3(+width / 2, +length / 2 - length / 4, -height / 2);

                GL.Vertex3(+width / 2, +length / 2 - length / 4, -height / 2);
                GL.Vertex3(+width / 2, -length / 2, -height / 2);
                GL.Vertex3(-width / 2, -length / 2, -height / 2);
                GL.Vertex3(-width / 2, +length / 2 - length / 4, -height / 2);

                GL.Vertex3(-width / 2, +length / 2 - length / 4, -height / 2);
                GL.Vertex3(-width / 2, -length / 2, -height / 2);
                GL.Vertex3(-width / 2, -length / 2, +height / 2);
                GL.Vertex3(-width / 2, +length / 2 - length / 4, +height / 2);

                GL.Vertex3(-width / 2, -length / 2, +height / 2);
                GL.Vertex3(-width / 2, -length / 2, -height / 2);
                GL.Vertex3(+width / 2, -length / 2, -height / 2);
                GL.Vertex3(+width / 2, -length / 2, +height / 2);
                #endregion Body
                GL.End();

                GL.Begin(PrimitiveType.Triangles);
                #region Top
                GL.Vertex3(0, +length / 2, 0);
                GL.Vertex3(-width / 2, +length / 2 - length / 4, +height/2);
                GL.Vertex3(+width / 2, +length / 2 - length / 4, +height / 2);

                GL.Vertex3(0, +length / 2, 0);
                GL.Vertex3(+width / 2, +length / 2 - length / 4, +height / 2);
                GL.Vertex3(+width / 2, +length / 2 - length / 4, -height / 2);

                GL.Vertex3(0, +length / 2, 0);
                GL.Vertex3(+width / 2, +length / 2 - length / 4, -height / 2);
                GL.Vertex3(-width / 2, +length / 2 - length / 4, -height / 2);

                GL.Vertex3(0, +length / 2, 0);
                GL.Vertex3(-width / 2, +length / 2 - length / 4, -height / 2);
                GL.Vertex3(-width / 2, +length / 2 - length / 4, +height / 2);
                #endregion Top

                #region Fins
                GL.Vertex3(0, -length / 6, +height / 2);
                GL.Vertex3(0, -length / 6 - length / 4, +height / 2);
                GL.Vertex3(0, -length / 6 - length / 4, +height);
                GL.Vertex3(0, -length / 6 - length / 4, +height);
                GL.Vertex3(0, -length / 6 - length / 4, +height / 2);
                GL.Vertex3(0, -length / 6, +height / 2);

                GL.Vertex3(+width / 2, -length / 6, 0);
                GL.Vertex3(+width / 2, -length / 6 - length / 4, 0);
                GL.Vertex3(+width, -length / 6 - length / 4, 0);
                GL.Vertex3(+width, -length / 6 - length / 4, 0);
                GL.Vertex3(+width / 2, -length / 6 - length / 4, 0);
                GL.Vertex3(+width / 2, -length / 6, 0);

                GL.Vertex3(0, -length / 6, -height / 2);
                GL.Vertex3(0, -length / 6 - length / 4, -height / 2);
                GL.Vertex3(0, -length / 6 - length / 4, -height);
                GL.Vertex3(0, -length / 6 - length / 4, -height);
                GL.Vertex3(0, -length / 6 - length / 4, -height / 2);
                GL.Vertex3(0, -length / 6, -height / 2);

                GL.Vertex3(-width / 2, -length / 6, 0);
                GL.Vertex3(-width / 2, -length / 6 - length / 4, 0);
                GL.Vertex3(-width, -length / 6 - length / 4, 0);
                GL.Vertex3(-width, -length / 6 - length / 4, 0);
                GL.Vertex3(-width / 2, -length / 6 - length / 4, 0);
                GL.Vertex3(-width / 2, -length / 6, 0);

                #endregion Fins
                GL.End();
            }
            GL.PopMatrix();
        }
    }
}
