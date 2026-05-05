using GravityAssistSimulator.Objects.Shapes.Primitive;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OpenTK.Mathematics.MathHelper;

namespace GravityAssistSimulator.Objects.Shapes.Complex
{
    public class Sphere : ComplexShape
    {
        private Square[] squares;

        public Sphere(double radius, double accuracy)
        {
            List<Square> s = new List<Square>();

            if (accuracy == 0) accuracy = 1;

            double accPhi = (Pi) / accuracy;
            double accTheta = (TwoPi / accuracy);

            for (double phi = -PiOver2; phi < PiOver2; phi += accPhi)
            {
                for (double theta = 0; theta < TwoPi; theta += accTheta)
                {
                    Vector3d v1 = Shapes3D.GetXYZTransformation(radius, theta, phi);
                    Vector3d v2 = Shapes3D.GetXYZTransformation(radius, theta, phi + accPhi);
                    Vector3d v3 = Shapes3D.GetXYZTransformation(radius, theta + accTheta, phi + accPhi);
                    Vector3d v4 = Shapes3D.GetXYZTransformation(radius, theta + accTheta, phi);

                    Color c = Color.FromArgb(255, (int)((theta / Pi) * 255), (int)((phi / (2 * Pi)) * 255));
                    GL.Color3(c);
                    s.Add(new Square(v1, v2, v3, v4, c));
                }

            }
            squares = s.ToArray();
        }

        public Sphere(double radius, double accuracy, Color color)
        {
            List<Square> s = new List<Square>();

            if (accuracy == 0) accuracy = 1;

            double accPhi = (Pi) / accuracy;
            double accTheta = (TwoPi / accuracy);

            for (double phi = -PiOver2; phi < PiOver2; phi += accPhi)
            {
                for (double theta = 0; theta < TwoPi; theta += accTheta)
                {
                    Vector3d v1 = Shapes3D.GetXYZTransformation(radius, theta, phi);
                    Vector3d v2 = Shapes3D.GetXYZTransformation(radius, theta, phi + accPhi);
                    Vector3d v3 = Shapes3D.GetXYZTransformation(radius, theta + accTheta, phi + accPhi);
                    Vector3d v4 = Shapes3D.GetXYZTransformation(radius, theta + accTheta, phi);

                    GL.Color3(color);
                    s.Add(new Square(v1, v2, v3, v4, color));
                }

            }
            squares = s.ToArray();
        }

        public Sphere(double radius, double accuracy, int textureID)
        {
            List<Square> s = new List<Square>();

            if (accuracy == 0) accuracy = 1;

            double accPhi = (Pi) / accuracy;
            double accTheta = (TwoPi / accuracy);

            for (double phi = -PiOver2; phi < PiOver2; phi += accPhi)
            {
                for (double theta = 0; theta < TwoPi; theta += accTheta)
                {
                    Vector3d v1 = Shapes3D.GetXYZTransformation(radius, theta, phi);
                    Vector3d v2 = Shapes3D.GetXYZTransformation(radius, theta + accTheta, phi);
                    Vector3d v3 = Shapes3D.GetXYZTransformation(radius, theta + accTheta, phi + accPhi);
                    Vector3d v4 = Shapes3D.GetXYZTransformation(radius, theta, phi + accPhi);

                    double texX1 = theta / TwoPi;
                    double texX2 = (theta + accTheta) / TwoPi;
                    double texY1 = (phi + PiOver2) / Pi;
                    double texY2 = (phi + accPhi + PiOver2) / Pi;

                    if (texX1 < 0) texX1 = 0;
                    if (texX2 < 0) texX2 = 0;
                    if (texY1 < 0) texY1 = 0;
                    if (texY2 < 0) texY2 = 0;
                    if (texX1 > 1) texX1 = 1;
                    if (texX2 > 1) texX2 = 1;
                    if (texY1 > 1) texY1 = 1;
                    if (texY2 > 1) texY2 = 1;

                    s.Add(new Square(v1, v2, v3, v4, textureID,
                        new Vector2d(texX1, texY1), new Vector2d(texX2, texY1),
                        new Vector2d(texX2, texY2), new Vector2d(texX1, texY2)));
                }

            }
            squares = s.ToArray();
        }

        public override void Draw()
        {
            GL.PushMatrix();
            {
                GL.Color3(color);
                foreach (Square s in squares)
                {
                    s.Draw();
                }
            }
            GL.PopMatrix();
        }
    }
}
