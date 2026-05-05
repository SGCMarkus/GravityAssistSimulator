using GravityAssistSimulator.Objects.Storage;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Common.Input;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GravityAssistSimulator
{
    class Program
    {
        private static GameWindowSettings gameWindowSettings;
        private static NativeWindowSettings nativeWindowSettings;
        //private static WindowIcon windowIcon;

        private const string TITLE_CONST = "Gravity Assist Simulator";
        private static string TITLE = TITLE_CONST;
        private static int WIDTH = 1200;
        private static int HEIGHT = 800;

        static void Main(string[] args)
        {

            gameWindowSettings = new GameWindowSettings
            {
                //IsMultiThreaded = true,
                //RenderFrequency = 60,
                UpdateFrequency = 60,
            };
            nativeWindowSettings = new NativeWindowSettings
            {
                IsEventDriven = false,
                WindowState = WindowState.Normal,
                Size = new Vector2i(WIDTH, HEIGHT),
                StartFocused = true,
                StartVisible = true,
                Title = TITLE,
                APIVersion = Version.Parse("3.3"),
                Profile = ContextProfile.Compatability,
            };

            Console.WriteLine("GLFW Version: " + GLFW.GetVersionString());
            //Image icon = new Image();

            //windowIcon = new WindowIcon()

            //nativeWindowSettings.Icon = windowIcon;

            new GravityAssistSimulator(gameWindowSettings, nativeWindowSettings);
        }

    }
}
