using OpenTK.Graphics.OpenGL;
using System.Drawing;

namespace GravityAssistSimulator.Objects.Shapes.Primitive
{
    class Shapes2D
    {
        public static void DrawQuad2D(float X, float Y, float Width, float Height)
        {
            GL.PushMatrix();
            {
                GL.Translate(X, Y, 0);
                GL.Begin(PrimitiveType.Quads);
                {
                    GL.Vertex2(0, 0);
                    GL.Vertex2(0, Height);
                    GL.Vertex2(Width, Height);
                    GL.Vertex2(Width, 0);
                }
                GL.End();
            }
            GL.PopMatrix();
        }

        public static void DrawQuad2D(float X, float Y, float Width, float Height, Color color)
        {
            GL.PushMatrix();
            {
                GL.Translate(X, Y, 0);
                GL.Color3(color);
                GL.Begin(PrimitiveType.Quads);
                {
                    GL.Vertex2(0, 0);
                    GL.Vertex2(0, Height);
                    GL.Vertex2(Width, Height);
                    GL.Vertex2(Width, 0);
                }
                GL.End();
            }
            GL.PopMatrix();
        }

        public static void DrawQuad2D(float X, float Y, float Width, float Height, int TextureID)
        {
            GL.PushMatrix();
            {
                GL.Translate(X, Y, 0);
                GL.BindTexture(TextureTarget.Texture2D, TextureID);
                GL.Begin(PrimitiveType.Quads);
                {
                    GL.Color3(Color.White);
                    GL.TexCoord2(0f, 0f);
                    GL.Vertex2(0, 0);
                    GL.TexCoord2(0f, 1f);
                    GL.Vertex2(0, Height);
                    GL.TexCoord2(1f, 1f);
                    GL.Vertex2(Width, Height);
                    GL.TexCoord2(1f, 0f);
                    GL.Vertex2(Width, 0);
                }
                GL.End();
                GL.BindTexture(TextureTarget.Texture2D, 0);
            }
            GL.PopMatrix();
        }

        public static void DrawQuad2D(float X, float Y, float Width, float Height, Color color, int TextureID)
        {
            GL.PushMatrix();
            {
                GL.Translate(X, Y, 0);
                GL.BindTexture(TextureTarget.Texture2D, TextureID);
                GL.Color3(color);
                GL.Begin(PrimitiveType.Quads);
                {
                    GL.Color3(Color.White);
                    GL.TexCoord2(0f, 0f);
                    GL.Vertex2(0, 0);
                    GL.TexCoord2(0f, 1f);
                    GL.Vertex2(0, Height);
                    GL.TexCoord2(1f, 1f);
                    GL.Vertex2(Width, Height);
                    GL.TexCoord2(1f, 0f);
                    GL.Vertex2(Width, 0);
                }
                GL.End();
                GL.BindTexture(TextureTarget.Texture2D, 0);
            }
            GL.PopMatrix();
        }

        public static void DrawQuad2D(float X, float Y, float Width, float Height, int TextureID, float angel, float[] axis)
        {
            GL.PushMatrix();
            {
                GL.Translate(X + Width / 2, Y + Height / 2, 0);
                GL.Rotate(angel, axis[0], axis[1], axis[2]);
                GL.Translate(-(X + Width / 2), -(Y + Height / 2), 0);
                GL.Translate(X, Y, 0);
                GL.BindTexture(TextureTarget.Texture2D, TextureID);
                GL.Begin(PrimitiveType.Quads);
                {
                    GL.Color3(Color.White);
                    GL.TexCoord2(0f, 0f);
                    GL.Vertex2(0, 0);
                    GL.TexCoord2(1f, 0f);
                    GL.Vertex2(0, Height);
                    GL.TexCoord2(1f, 1f);
                    GL.Vertex2(Width, Height);
                    GL.TexCoord2(0f, 1f);
                    GL.Vertex2(Width, 0);
                }
                GL.End();
                GL.BindTexture(TextureTarget.Texture2D, 0);
            }
            GL.PopMatrix();
        }

        public static void DrawTriangle2D(float X1, float Y1, float X2, float Y2, float X3, float Y3)
        {
            GL.PushMatrix();
            {
                GL.Begin(PrimitiveType.Triangles);
                {
                    GL.Vertex2(X1, Y1);
                    GL.Vertex2(X2, Y2);
                    GL.Vertex2(X3, Y3);
                }
                GL.End();
            }
            GL.PopMatrix();
        }

        public static void DrawTriangle2D(float X1, float Y1, float X2, float Y2, float X3, float Y3, Color color)
        {
            GL.PushMatrix();
            {
                GL.Color3(color);
                GL.Begin(PrimitiveType.Triangles);
                {
                    GL.Vertex2(X1, Y1);
                    GL.Vertex2(X2, Y2);
                    GL.Vertex2(X3, Y3);
                }
                GL.End();
            }
        }

        public static void DrawPoint2D(float X, float Y)
        {
            GL.PushMatrix();
            {
                GL.Begin(PrimitiveType.Points);
                {
                    GL.Vertex2(X, Y);
                }
                GL.End();
            }
            GL.PopMatrix();
        }

        public static void DrawPoint2D(float X, float Y, Color color)
        {
            GL.PushMatrix();
            {
                GL.Color3(color);
                GL.Begin(PrimitiveType.Points);
                {
                    GL.Vertex2(X, Y);
                }
                GL.End();
            }
            GL.PopMatrix();
        }
    }
}
