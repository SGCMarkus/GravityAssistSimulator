using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using static OpenTK.Mathematics.MathHelper;
using System;
using System.Drawing;
//using static System.Math;

namespace GravityAssistSimulator.Objects.Shapes.Primitive
{
    class Shapes3D
    {
        public static void DrawTestCube()
        {
            GL.PushMatrix();
            {
                GL.Begin(PrimitiveType.Quads);

                GL.Color3(Color.Silver);
                GL.Vertex3(-1.0f, -1.0f, -1.0f);
                GL.Vertex3(-1.0f, 1.0f, -1.0f);
                GL.Vertex3(1.0f, 1.0f, -1.0f);
                GL.Vertex3(1.0f, -1.0f, -1.0f);

                GL.Color3(Color.Honeydew);
                GL.Vertex3(-1.0f, -1.0f, -1.0f);
                GL.Vertex3(1.0f, -1.0f, -1.0f);
                GL.Vertex3(1.0f, -1.0f, 1.0f);
                GL.Vertex3(-1.0f, -1.0f, 1.0f);

                GL.Color3(Color.Moccasin);

                GL.Vertex3(-1.0f, -1.0f, -1.0f);
                GL.Vertex3(-1.0f, -1.0f, 1.0f);
                GL.Vertex3(-1.0f, 1.0f, 1.0f);
                GL.Vertex3(-1.0f, 1.0f, -1.0f);

                GL.Color3(Color.IndianRed);
                GL.Vertex3(-1.0f, -1.0f, 1.0f);
                GL.Vertex3(1.0f, -1.0f, 1.0f);
                GL.Vertex3(1.0f, 1.0f, 1.0f);
                GL.Vertex3(-1.0f, 1.0f, 1.0f);

                GL.Color3(Color.PaleVioletRed);
                GL.Vertex3(-1.0f, 1.0f, -1.0f);
                GL.Vertex3(-1.0f, 1.0f, 1.0f);
                GL.Vertex3(1.0f, 1.0f, 1.0f);
                GL.Vertex3(1.0f, 1.0f, -1.0f);

                GL.Color3(Color.ForestGreen);
                GL.Vertex3(1.0f, -1.0f, -1.0f);
                GL.Vertex3(1.0f, 1.0f, -1.0f);
                GL.Vertex3(1.0f, 1.0f, 1.0f);
                GL.Vertex3(1.0f, -1.0f, 1.0f);

                GL.End();
            }
            GL.PopMatrix();
        }

        public static void DrawQuad3D(Vector3d[] points)
        {
            DrawQuad3D(points[0], points[1], points[2], points[3]);
        }

        public static void DrawQuad3D(Vector3d[] points, Color color)
        {
            DrawQuad3D(points[0], points[1], points[2], points[3], color);
        }

        public static void DrawQuad3D(Vector3d[] points, int textureID)
        {
            DrawQuad3D(points[0], points[1], points[2], points[3], textureID);
        }

        public static void DrawQuad3D(Vector3d[] points, Color color, int textureID)
        {
            DrawQuad3D(points[0], points[1], points[2], points[3], color, textureID);
        }

        public static void DrawQuad2D(double X, double Y, double Width, double Height, Color color)
        {
            Vector3d[] vec = {new Vector3d(X, Y, 0),
                new Vector3d(X, Y + Height, 0),
                new Vector3d(X + Width, Y + Height, 0),
                new Vector3d(X + Width, Y, 0) };
            DrawQuad3D(vec, color);
        }

        public static void DrawQuad3D(Vector3d v1, Vector3d v2, Vector3d v3, Vector3d v4)
        {
            GL.PushMatrix();
            {
                GL.Begin(PrimitiveType.Quads);

                GL.Vertex3(v1);
                GL.Vertex3(v2);
                GL.Vertex3(v3);
                GL.Vertex3(v4);

                GL.End();
            }
            GL.PopMatrix();
        }

        public static void DrawQuad3D(Vector3d v1, Vector3d v2, Vector3d v3, Vector3d v4, int textureID)
        {
            GL.BindTexture(TextureTarget.Texture2D, textureID);
            GL.PushMatrix();
            {
                GL.Begin(PrimitiveType.Quads);

                GL.TexCoord2(0.0f, 0.0f); GL.Vertex3(v1);
                GL.TexCoord2(0.0f, 1.0f); GL.Vertex3(v2);
                GL.TexCoord2(1.0f, 1.0f); GL.Vertex3(v3);
                GL.TexCoord2(1.0f, 0.0f); GL.Vertex3(v4);

                GL.End();
            }
            GL.PopMatrix();
            GL.BindTexture(TextureTarget.Texture2D, 0);
        }

        public static void DrawQuad3D(Vector3d v1, Vector3d v2, Vector3d v3, Vector3d v4, int textureID, bool parts)
        {
            GL.BindTexture(TextureTarget.Texture2D, textureID);
            GL.PushMatrix();
            {
                GL.Begin(PrimitiveType.Quads);

                GL.TexCoord2(0.0f, 0.0f); GL.Vertex3(v1);
                GL.TexCoord2(0.0f, .5f); GL.Vertex3(v2);
                GL.TexCoord2(.5f, .5f); GL.Vertex3(v3);
                GL.TexCoord2(.5f, 0.0f); GL.Vertex3(v4);

                GL.End();
            }
            GL.PopMatrix();
            GL.BindTexture(TextureTarget.Texture2D, 0);
        }

        public static void DrawQuad3D(Vector3d v1, Vector3d v2, Vector3d v3, Vector3d v4, Color color)
        {
            GL.Color3(color);
            DrawQuad3D(v1, v2, v3, v4);
        }

        public static void DrawQuad3D(Vector3d v1, Vector3d v2, Vector3d v3, Vector3d v4, Color color, int textureID)
        {
            GL.Color3(color);
            DrawQuad3D(v1, v2, v3, v4, textureID);
        }

        public static void DrawSphere3D(Vector3d center, double radius, double accuracy)
        {
            GL.PushMatrix();
            {
                if (accuracy == 0) accuracy = 1;

                double accPhi = (Pi) / accuracy;
                double accTheta = (TwoPi / accuracy);

                GL.Translate(center);

                for (double phi = -PiOver2; phi < PiOver2; phi += accPhi)
                {
                    for (double theta = 0; theta < TwoPi; theta += accTheta)
                    {
                        Vector3d v1 = GetXYZTransformation(radius, theta, phi);
                        Vector3d v2 = GetXYZTransformation(radius, theta, phi + accPhi);
                        Vector3d v3 = GetXYZTransformation(radius, theta + accTheta, phi + accPhi);
                        Vector3d v4 = GetXYZTransformation(radius, theta + accTheta, phi);

                        Color c = Color.FromArgb(255, (int)((theta / TwoPi) * 255), (int)(((phi + PiOver2) / (Pi)) * 255));

                        DrawQuad3D(v1, v2, v3, v4, c);
                    }
                }
                GL.Translate(-center);
            }
            GL.PopMatrix();
        }

        public static void DrawSphere3D(Vector3d center, double radius, double accuracy, Color color)
        {
            GL.PushMatrix();
            {
                if (accuracy == 0) accuracy = 1;

                double accPhi = (Pi) / accuracy;
                double accTheta = (TwoPi / accuracy);

                GL.Translate(center);

                for (double phi = -PiOver2; phi < PiOver2; phi += accPhi)
                {
                    for (double theta = 0; theta < TwoPi; theta += accTheta)
                    {
                        Vector3d v1 = GetXYZTransformation(radius, theta, phi);
                        Vector3d v2 = GetXYZTransformation(radius, theta, phi + accPhi);
                        Vector3d v3 = GetXYZTransformation(radius, theta + accTheta, phi + accPhi);
                        Vector3d v4 = GetXYZTransformation(radius, theta + accTheta, phi);

                        DrawQuad3D(v1, v2, v3, v4, color);
                    }

                }

                GL.Translate(-center);
            }
            GL.PopMatrix();
        }

        public static void DrawSphere3D(Vector3d center, double radius, double accuracy, int textureID)
        {
            GL.PushMatrix();
            {
                if (accuracy == 0) accuracy = 1;
                // theta = logitude in rad
                // phi = latitude in rad
                double accPhi = (Pi) / accuracy;
                double accTheta = (TwoPi / accuracy);

                GL.Translate(center);
                GL.BindTexture(TextureTarget.Texture2D, textureID);
                for (double phi = -PiOver2; phi < PiOver2; phi += accPhi)
                {
                    for (double theta = 0; theta < TwoPi; theta += accTheta)
                    {
                        Vector3d v1 = GetXYZTransformation(radius, theta, phi);
                        Vector3d v2 = GetXYZTransformation(radius, theta, phi + accPhi);
                        Vector3d v3 = GetXYZTransformation(radius, theta + accTheta, phi + accPhi);
                        Vector3d v4 = GetXYZTransformation(radius, theta + accTheta, phi);

                        GL.Begin(PrimitiveType.Quads);

                        double texX1 = theta / TwoPi;
                        double texX2 = (theta + accTheta) / TwoPi;
                        //double texY1 = Log(Tan((phi + PiOver2) / 2));
                        //double texY2 = Log(Tan((phi + accPhi + PiOver2) / 2));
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

                        GL.TexCoord2(texX1, texY1); GL.Vertex3(v1);
                        GL.TexCoord2(texX1, texY2); GL.Vertex3(v2);
                        GL.TexCoord2(texX2, texY2); GL.Vertex3(v3);
                        GL.TexCoord2(texX2, texY1); GL.Vertex3(v4);

                        GL.End();
                    }

                }
                GL.BindTexture(TextureTarget.Texture2D, 0);
                GL.Translate(-center);
            }
            GL.PopMatrix();
        }

        public static Vector3d GetXYZTransformation(double radius, double theta, double phi)
        {
            Vector3d r = new Vector3d();
            r.X = radius * Cos(phi) * Cos(theta);
            r.Y = radius * Cos(phi) * Sin(theta);
            r.Z = radius * Sin(phi);
            return r;
        }
    }
}
