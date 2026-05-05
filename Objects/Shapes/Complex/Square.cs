using GravityAssistSimulator.Objects.Shapes.Primitive;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GravityAssistSimulator.Objects.Shapes.Complex
{
    public class Square : ComplexShape
    {
        private Vector3d[] points = new Vector3d[4];
        private Vector2d[] texPoints = new Vector2d[4];

        public Square(Vector3d v1, Vector3d v2, Vector3d v3, Vector3d v4)
        {
            points[0] = v1;
            points[1] = v2;
            points[2] = v3;
            points[3] = v4;
        }

        public Square(Vector3d v1, Vector3d v2, Vector3d v3, Vector3d v4, Color c)
        {
            points[0] = v1;
            points[1] = v2;
            points[2] = v3;
            points[3] = v4;
            color = c;
        }

        public Square(Vector3d v1, Vector3d v2, Vector3d v3, Vector3d v4, int texID, Vector2d tex1, Vector2d tex2, Vector2d tex3, Vector2d tex4)
        {
            points[0] = v1;
            points[1] = v2;
            points[2] = v3;
            points[3] = v4;
            textureID = texID;
            texPoints[0] = tex1;
            texPoints[1] = tex2;
            texPoints[2] = tex3;
            texPoints[3] = tex4;
        }

        public Square(Vector3d v1, Vector3d v2, Vector3d v3, Vector3d v4, Color c, int texID)
        {
            points[0] = v1;
            points[1] = v2;
            points[2] = v3;
            points[3] = v4;
            color = c;
            textureID = texID;
        }

        public override void Draw()
        {
            GL.PushMatrix();
            {
                GL.Color3(color);
                GL.BindTexture(TextureTarget.Texture2D, textureID);
                GL.Begin(PrimitiveType.Quads);

                if(textureID != 0)
                {
                    GL.TexCoord2(texPoints[0]); GL.Vertex3(points[0]);
                    GL.TexCoord2(texPoints[1]); GL.Vertex3(points[1]);
                    GL.TexCoord2(texPoints[2]); GL.Vertex3(points[2]);
                    GL.TexCoord2(texPoints[3]); GL.Vertex3(points[3]);
                } else
                {
                    GL.Vertex3(points[0]);
                    GL.Vertex3(points[1]);
                    GL.Vertex3(points[2]);
                    GL.Vertex3(points[3]);
                }
                GL.End();
            }
            GL.PopMatrix();
            GL.BindTexture(TextureTarget.Texture2D, 0);
        }
    }
}
