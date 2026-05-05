using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Graphics.OpenGL;
using OpenTK.Graphics;
using System.Runtime.InteropServices;
using GravityAssistSimulator.Objects.Shapes.Primitive;
using OpenTK.Mathematics;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using Color = System.Drawing.Color;

namespace GravityAssistSimulator.Objects.Storage
{
    class TextStorage
    {

        public struct FontChar
        {
            public FontChar(int textureID, float width, float height)
            {
                TextureID = textureID;
                Width = width;
                Height = height;
            }

            public int TextureID { get; }
            public float Width { get; }
            public float Height { get; }

            public override string ToString() => "TextureID: " + TextureID + "; Width: " + Width + "; Height: " + Height;

        }

        private static readonly int FONT_RENDER_SIZE = 128;

        public static readonly string TIMES_NEW_ROMAN = "Times New Roman";
        public static readonly string ARIAL = "Arial";

        // Dictionary for different font types (string), and supported characters (char), and texture id (int)
        private static Dictionary<Font, Dictionary<char, FontChar>> textTextures = new Dictionary<Font, Dictionary<char, FontChar>>();

        private const string _supportedCharacters = @"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZßẞ0123456789.:,;_!§$%&()?@€<>|µ+-* ={}~#'`´ "; ///={}\~#'´` ";

        private static Font[] _supportedFonts;

        public static string SupportedCharacters { get { return _supportedCharacters; } }

        public static Font[] SupportedFonts { get { return _supportedFonts; } }

        public static Font getFont(string fontName)
        {
            foreach(Font f in _supportedFonts)
            {
                if(f.Name.Equals(fontName))
                {
                    return f;
                }
            }
            return null;
        }

        static TextStorage()
        {
            FontFamily times_new_romanFF = SystemFonts.Get(TIMES_NEW_ROMAN);
            FontFamily arialFF = SystemFonts.Get(ARIAL);
            _supportedFonts = new Font[] { new Font(times_new_romanFF, FONT_RENDER_SIZE, FontStyle.Regular),
                                           new Font(arialFF, FONT_RENDER_SIZE, FontStyle.Regular) };
            
            foreach (Font f in _supportedFonts)
            {
                Dictionary<char, FontChar> dic = new Dictionary<char, FontChar>();
                foreach (char c in _supportedCharacters)
                {
                    dic.Add(c, GenerateTextureID(f, c));
                }
                textTextures.Add(f, dic);
            }
        }

        public static FontChar getTextureIDforChar(Font f, char c)
        {
            return textTextures[f][c];
        }

        public static void drawText(string text, float X, float Y, Font font, int fontSize = 12)
        {
            drawText(text, X, Y, font, Color.White, fontSize);
        }

        public static void drawText(string text, float X, float Y, Font font, Color color, int fontSize = 12)
        {
            if(textTextures.ContainsKey(font))
            {
                //GL.PushMatrix();
                {
                    var dic = textTextures[font];
                    float runningWidth = 0;
                    foreach (char c in text)
                    {
                        if (dic.ContainsKey(c))
                        {
                            FontChar fc = dic[c];

                            float w = fc.Width * fontSize / fc.Height;

                            Shapes2D.DrawQuad2D(X + runningWidth, Y, w, fontSize, color, fc.TextureID);

                            runningWidth += fc.Width * fontSize / fc.Height;
                        } else
                        {
                            Console.WriteLine("Error: Character " + c.ToString() + " not supported, skipping...");
                        }
                        
                    }
                }
                //GL.PopMatrix();

            } else
            {
                Console.WriteLine("Error: Font " + font.Name + " not supported, not drawing text...");
            }
        }

        public static float getTextWidth(string text, Font font, int fontSize = 12)
        {
            float width = 0;

            if (textTextures.ContainsKey(font))
            {
                {
                    var dic = textTextures[font];
                    float runningWidth = 0;
                    foreach (char c in text)
                    {
                        if (dic.ContainsKey(c))
                        {
                            FontChar fc = dic[c];
                            float w = fc.Width * fontSize / fc.Height;
                            runningWidth += fc.Width * fontSize / fc.Height;
                        }
                        else
                        {
                            Console.WriteLine("Error: Character " + c.ToString() + " not supported, skipping...");
                        }

                    }
                    width = runningWidth;
                }
            }
            else
            {
                Console.WriteLine("Error: Font " + font.Name + " not supported, not drawing text...");
            }

            return width;
        }

        private static FontChar GenerateTextureID(Font f, char c)
        {
            int id = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, id);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

            TextOptions textOptions = new TextOptions(f)
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
            };

            FontRectangle rect = TextMeasurer.MeasureSize(c.ToString(), textOptions);

            Image<Rgba32> image = new Image<Rgba32>((int)rect.Width, (int)rect.Height);

            image.Mutate(x => x.DrawText(c.ToString(), f, SixLabors.ImageSharp.Color.White, new PointF(0, 0)));

            var pixels = new List<byte>(4 * image.Width * image.Height);

            image.ProcessPixelRows(pixelAccessor =>
            {
                for (int y = 0; y < pixelAccessor.Height; y++)
                {
                    var row = pixelAccessor.GetRowSpan(y);

                    for (int x = 0; x < pixelAccessor.Width; x++)
                    {
                        pixels.Add(row[x].R);
                        pixels.Add(row[x].G);
                        pixels.Add(row[x].B);
                        pixels.Add(row[x].A);
                    }
                }
            });

            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, image.Width, image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, pixels.ToArray());

            return new FontChar(id, image.Width, image.Height);
        }
    }
}
