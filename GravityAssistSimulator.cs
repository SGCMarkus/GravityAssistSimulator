using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using GravityAssistSimulator.Objects.Global;
using GravityAssistSimulator.Objects.Shapes.Primitive;
using GravityAssistSimulator.Objects.Storage;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Common.Input;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Input.Hid;
using static GravityAssistSimulator.Objects.Storage.TextStorage;
using System.Diagnostics;
using GravityAssistSimulator.Objects.Entities;
using SixLabors.Fonts;
using GravityAssistSimulator.Utils;
using System.Collections.Generic;

namespace GravityAssistSimulator
{
    public partial class GravityAssistSimulator : GameWindow
    {

        private bool running;
        private readonly GameWindow window;
        private readonly Thread consoleThread;
        private readonly Camera cam;

        private readonly Font textFont;

        public readonly Planet Sun, Mercury, Venus, Earth;
        public readonly Planet Mars, Jupiter, Saturn;
        public readonly Planet Uranus, Neptune;

        private readonly List<Planet> planets = new List<Planet>();

        private Dictionary<DateTime, Dictionary<string, Vector3d>> planetPositionData;
        private DateTime[] planetPositionDates;
        private int currentPlanetPositionDateIndex = 0;

        private readonly string[] planetNames = new string[] { PlanetConstants.MERCURY,
                                                               PlanetConstants.VENUS,
                                                               PlanetConstants.EARTH,
                                                               PlanetConstants.MARS,
                                                               PlanetConstants.JUPITER,
                                                               PlanetConstants.SATURN,
                                                               PlanetConstants.URANUS,
                                                               PlanetConstants.NEPTUNE };

        private readonly Dictionary<string, Color> planetColors = new();
        private readonly Dictionary<string, int> orbitOffsetDictionary = new();

        private double _deltaT;
        private double DeltaT {
            get
            {
                return _deltaT;
            }
            set
            {
                if(value <= 0)
                {
                    _deltaT = 1;
                } else
                {
                    _deltaT = value;
                }
            }
        }

        private Spacecraft spacecraft;

        private bool _calcManybody = false;
        private bool CalcManybody {
        get { return _calcManybody; }
            set { _calcManybody = value;
                if (value) Console.WriteLine("Many body calculation is on!");
                else Console.WriteLine("Many body calculation is off!");
            }
        }

        private DateTime ManyBodyStartDate { get; set; }
        private DateTime ManyBodyEndDate { get; set; }
        private bool ManyBodyCalcDone { get; set; }

        public GravityAssistSimulator(GameWindowSettings gameWindowSettings,
                                      NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings)
        {
            string command;
            running = true;

            consoleThread = new Thread(new ThreadStart(() =>
            {
                while (running)
                {
                    command = Console.ReadLine();
                    ExecuteCommand(command);
                }
            }));
            consoleThread.Start();
            Console.WriteLine("OpenGL Version: " + GL.GetString(StringName.Version));

            cam = new Camera(Vector3.UnitZ * 100, Size.X / (float)Size.Y);
            window = this;
            window.WindowBorder = WindowBorder.Fixed;
            textFont = TextStorage.getFont(TextStorage.ARIAL);

            orbitOffsetDictionary.Add(PlanetConstants.SUN, 0);
            orbitOffsetDictionary.Add(PlanetConstants.MERCURY, 20000);
            orbitOffsetDictionary.Add(PlanetConstants.VENUS, 40000);
            orbitOffsetDictionary.Add(PlanetConstants.EARTH, 60000);
            orbitOffsetDictionary.Add(PlanetConstants.MARS, 100000);
            orbitOffsetDictionary.Add(PlanetConstants.JUPITER, 200000);
            orbitOffsetDictionary.Add(PlanetConstants.SATURN, 600000);
            orbitOffsetDictionary.Add(PlanetConstants.URANUS, 1000000);
            orbitOffsetDictionary.Add(PlanetConstants.NEPTUNE, 1400000);

            Sun = new Planet(new Vector3d(0, 0, 0), PlanetConstants.SUN_RADIUS, TextureStorage.LoadTexture(@"models/sun_tex.jpg"))
            {
                Mass = PlanetConstants.SUN_MASS,
                Name = PlanetConstants.SUN,
                OrbitOffset = orbitOffsetDictionary[PlanetConstants.SUN],
                OrbitColor = Color.Yellow
            };

            Mercury = new Planet(new Vector3d(0, 0, 0), PlanetConstants.MERCURY_RADIUS, TextureStorage.LoadTexture(@"models/mercury_tex.jpg"))
            {
                Mass = PlanetConstants.MERCURY_MASS,
                Name = PlanetConstants.MERCURY,
                OrbitOffset = orbitOffsetDictionary[PlanetConstants.MERCURY],
                OrbitColor = Color.Gray
            };
            planetColors.Add(PlanetConstants.MERCURY, Color.Gray);
            Venus = new Planet(new Vector3d(0, 0, 0), PlanetConstants.VENUS_RADIUS, TextureStorage.LoadTexture(@"models/venus_tex.jpg"))
            {
                Mass = PlanetConstants.VENUS_MASS,
                Name = PlanetConstants.VENUS,
                OrbitOffset = orbitOffsetDictionary[PlanetConstants.VENUS],
                OrbitColor = Color.Orange
            };
            planetColors.Add(PlanetConstants.VENUS, Color.Orange);
            Earth = new Planet(new Vector3d(0, 0, 0), PlanetConstants.EARTH_RADIUS, TextureStorage.LoadTexture(@"models/earth_tex.jpg"))
            {
                Mass = PlanetConstants.EARTH_MASS,
                Name = PlanetConstants.EARTH,
                OrbitOffset = orbitOffsetDictionary[PlanetConstants.EARTH],
                OrbitColor = Color.Blue
            };
            planetColors.Add(PlanetConstants.EARTH, Color.Blue);
            Mars = new Planet(new Vector3d(0, 0, 0), PlanetConstants.MARS_RADIUS, TextureStorage.LoadTexture(@"models/mars_tex.jpg"))
            {
                Mass = PlanetConstants.MARS_MASS,
                Name = PlanetConstants.MARS,
                OrbitOffset = orbitOffsetDictionary[PlanetConstants.MARS],
                OrbitColor = Color.Red
            };
            planetColors.Add(PlanetConstants.MARS, Color.Red);
            Jupiter = new Planet(new Vector3d(0, 0, 0), PlanetConstants.JUPITER_RADIUS, TextureStorage.LoadTexture(@"models/jupiter_tex.jpg"))
            {
                Mass = PlanetConstants.JUPITER_MASS,
                Name = PlanetConstants.JUPITER,
                OrbitOffset = orbitOffsetDictionary[PlanetConstants.JUPITER],
                OrbitColor = Color.LightGoldenrodYellow
            };
            planetColors.Add(PlanetConstants.JUPITER, Color.LightGoldenrodYellow);
            Saturn = new Planet(new Vector3d(0, 0, 0), PlanetConstants.SATURN_RADIUS, TextureStorage.LoadTexture(@"models/saturn_tex.jpg"))
            {
                Mass = PlanetConstants.SATURN_MASS,
                Name = PlanetConstants.SATURN,
                OrbitOffset = orbitOffsetDictionary[PlanetConstants.SATURN],
                OrbitColor = Color.Wheat
            };
            planetColors.Add(PlanetConstants.SATURN, Color.Wheat);
            Uranus = new Planet(new Vector3d(0, 0, 0), PlanetConstants.URANUS_RADIUS, TextureStorage.LoadTexture(@"models/uranus_tex.jpg"))
            {
                Mass = PlanetConstants.URANUS_MASS,
                Name = PlanetConstants.URANUS,
                OrbitOffset = orbitOffsetDictionary[PlanetConstants.URANUS],
                OrbitColor = Color.SkyBlue
            };
            planetColors.Add(PlanetConstants.URANUS, Color.SkyBlue);
            Neptune = new Planet(new Vector3d(0, 0, 0), PlanetConstants.NEPTUNE_RADIUS, TextureStorage.LoadTexture(@"models/neptune_tex.jpg"))
            {
                Mass = PlanetConstants.NEPTUNE_MASS,
                Name = PlanetConstants.NEPTUNE,
                OrbitOffset = orbitOffsetDictionary[PlanetConstants.NEPTUNE],
                OrbitColor = Color.DarkBlue
            };
            planetColors.Add(PlanetConstants.NEPTUNE, Color.DarkBlue);

            planets.Add(Sun); planets.Add(Mercury); planets.Add(Venus);
            planets.Add(Earth); planets.Add(Mars); planets.Add(Jupiter);
            planets.Add(Saturn); planets.Add(Uranus); planets.Add(Neptune);
            window.Run();
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            //window.CursorState = CursorState.Grabbed;
            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.AlphaTest);
            GL.Enable(EnableCap.CullFace);
            GL.Enable(EnableCap.Texture2D);
            GL.Enable(EnableCap.Multisample);
            GL.Enable(EnableCap.Blend);
            GL.Enable(EnableCap.ProgramPointSize);
            //GL.DepthFunc(DepthFunction.Less);
            //GL.DepthMask(true);
            
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            Console.WriteLine("Closing");
            running = false;
            foreach(var proc in PythonConstants.PYTHON_PROCESSES)
            {
                if(!proc.HasExited)
                {
                    proc.Kill();
                }
            }
        }

        private string DATE_RENDER_STRING = "";
        private int DATE_RENDER_INDEX = 0;

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();

            var viewMatrix = cam.GetViewMatrix();
            GL.LoadMatrix(ref viewMatrix);
            GL.PushMatrix(); // 3D content
            {
                lock (this)
                {
                    GL.Color3(Color.White);

                    if(!CalcManybody)
                    {
                        if (planetPositionDates != null && planetPositionDates.Length > 0)
                            DrawOrbits();

                        foreach (Planet p in planets)
                        {
                            p.Draw();
                        }

                        if (spacecraft != null)
                            spacecraft.Draw();
                    } else if(ManyBodyCalcDone)
                    {
                        //Console.WriteLine(planetPositionDates);
                        if (planetPositionDates != null && planetPositionDates.Length > 0)
                            DrawOrbitsManyBody();
                        foreach (Planet p in planets)
                        {
                            p.Draw();
                        }
                        if (spacecraft != null)
                            spacecraft.Draw();
                    }
                    //Shapes3D.DrawTestCube();
                }

            }
            GL.PopMatrix();
            
            GL.Disable(EnableCap.DepthTest); // 2D overlay
            {
                GL.MatrixMode(MatrixMode.Projection);
                GL.PushMatrix();
                GL.LoadIdentity();
                GL.Ortho(0, Size.X, Size.Y, 0, -1, 1);
                GL.MatrixMode(MatrixMode.Modelview);
                GL.LoadIdentity();

                GL.PushMatrix();
                {
                    TextStorage.drawText("Current Date: " + DATE_RENDER_STRING, 10, Size.Y - 80, textFont, fontSize:26);
                    //TextStorage.drawText("Current Date Index: " + DATE_RENDER_INDEX, 10, 60, textFont, fontSize: 26);
                    TextStorage.drawText("Animationspeed: " + animationSpeed, 10, Size.Y - 50, textFont, fontSize: 26);
                    //TextStorage.drawText("Hello World!", 100, 100, textFont, fontSize:30);
                    if(spacecraft != null)
                    {
                        TextStorage.drawText(string.Format("Spacecraft Position: {0,8:F0}; {1,8:F0}; {2,8:F0} km", spacecraft.Position.X, spacecraft.Position.Y, spacecraft.Position.Z), 10, 30, textFont, 26);
                        TextStorage.drawText(string.Format("Spacecraft Speed: {0,3:F3}; {1,3:F3}; {2,3:F3} => {3,5:F3} kmps", spacecraft.Velocity.X, spacecraft.Velocity.Y, spacecraft.Velocity.Z, spacecraft.Velocity.Length), 10, 60, textFont, 26);
                        TextStorage.drawText("Spacecraft Influenced by: " + spacecraft.GravitationalInfluences[currentPlanetPositionDateIndex], 10, 90, textFont, 26);
                        if(spacecraft.CurrentGravitationalInfluence != null)
                        {
                            TextStorage.drawText(string.Format("Highest acceleration from {0,7} ({1,10:F0} km)", spacecraft.CurrentGravitationalInfluence.Name, (spacecraft.CurrentGravitationalInfluence.Position - spacecraft.Position).Length), 10, 120, textFont, 26);
                        }
                        if(spacecraft.ClosestPlanet != null)
                        {
                            TextStorage.drawText(string.Format("Closest Planet: {0,7} ({1,10:F0} km)", spacecraft.ClosestPlanet.Name, (spacecraft.ClosestPlanet.Position - spacecraft.Position).Length), 10, 150, textFont, 26);
                        }
                        //if(Earth.Velocity != null)
                        //{
                        //    TextStorage.drawText("Earth v: " + Earth.Velocity.Length, 10, 210, textFont, 26);
                        //}
                    }

                    if(!runAnimation)
                    {
                        float textWidth = TextStorage.getTextWidth("PAUSED", textFont, fontSize:40);
                        TextStorage.drawText("PAUSED", Size.X / 2 - textWidth/2, Size.Y - 150, textFont, fontSize: 40);
                    }

                }
                GL.PopMatrix();
            }
            
            GL.Enable(EnableCap.DepthTest);
            GL.MatrixMode(MatrixMode.Projection);
            GL.PopMatrix();
            GL.MatrixMode(MatrixMode.Modelview);

            window.SwapBuffers();
        }

        private void DrawOrbitsManyBody()
        {
            GL.PushMatrix();
            {
                foreach (Planet p in planets)
                {
                    if(p != null)
                    {
                        //Console.WriteLine("Draw Planet trajectory");
                        p.DrawTrajectory(currentPlanetPositionDateIndex);
                    }
                }

                if (spacecraft != null)
                {
                    spacecraft.DrawTrajectory(currentPlanetPositionDateIndex);
                }

            }
            GL.PopMatrix();
        }

        private void DrawOrbits()
        {
            GL.PushMatrix();
            {
                foreach (string name in planetNames)
                {
                    int offset = orbitOffsetDictionary[name];
                    int minI = currentPlanetPositionDateIndex - offset;
                    if (minI < 0) minI = 0;
                    int maxI = currentPlanetPositionDateIndex + offset;
                    if (maxI > planetPositionDates.Length)
                        maxI = planetPositionDates.Length;

                    GL.Color3(planetColors[name]);
                    GL.Begin(PrimitiveType.LineStrip);
                    for (int i = minI; i < maxI; i += offset/200)
                    {
                        GL.Vertex3(GASMath.CbrtRadialVec(planetPositionData[planetPositionDates[i]][name]));
                    }
                    GL.End();
                }

                if(spacecraft != null)
                {
                    spacecraft.DrawTrajectory(currentPlanetPositionDateIndex, planetPositionData, planetPositionDates);
                }

            }
            GL.PopMatrix();
        }

        private long oldTime = 0;
        //private float movementSpeed = 0.005f;
        private float movementSpeed = 0.5f;
        private float sprintMultiplicator = 2;
        private bool cameraMovementEnabled = true;
        private bool runAnimation = false;
        private int animationSpeed = 1;

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            long time = Stopwatch.GetTimestamp();

            float dTime = time - oldTime;
            dTime /= 100000000000;
            
            /*
             * Camera movement
             */
            if(cameraMovementEnabled)
            {
                if (aPressed)
                {
                    cam.StrafeLeft(movementSpeed * dTime * (shiftPressed ? sprintMultiplicator : 1));
                }
                if (dPressed)
                {
                    cam.StrafeRight(movementSpeed * dTime * (shiftPressed ? sprintMultiplicator : 1));
                }
                if (wPressed)
                {
                    cam.WalkForward(movementSpeed * dTime * (shiftPressed ? sprintMultiplicator : 1));
                }
                if (sPressed)
                {
                    cam.WalkBackwards(movementSpeed * dTime * (shiftPressed ? sprintMultiplicator : 1));
                }
                if (spacePressed)
                {
                    cam.MoveUp(movementSpeed * dTime * (shiftPressed ? sprintMultiplicator : 1));
                }
                if (ctrlPressed)
                {
                    cam.MoveDown(movementSpeed * dTime * (shiftPressed ? sprintMultiplicator : 1));
                }

                if (window.IsFocused && CursorState == CursorState.Grabbed)
                {
                    Vector2 mouseD = window.MouseState.Delta;

                    cam.Yaw += mouseD.X / 10;
                    cam.Pitch -= mouseD.Y / 10;
                }
            }
            
            if(runAnimation)
            {
                if(!CalcManybody)
                {
                    DATE_RENDER_STRING = planetPositionDates[currentPlanetPositionDateIndex].ToString("yyyy-MM-dd HH:mm");
                    DATE_RENDER_INDEX = currentPlanetPositionDateIndex;

                    if (dTime > 1)
                    {
                        currentPlanetPositionDateIndex += animationSpeed;

                        if (currentPlanetPositionDateIndex < 0)
                            currentPlanetPositionDateIndex = planetPositionDates.Length;

                        if (currentPlanetPositionDateIndex >= planetPositionDates.Length)
                        {
                            currentPlanetPositionDateIndex = 0;
                            runAnimation = false;
                        }
                    }
                    var posDicCurrent = planetPositionData[planetPositionDates[currentPlanetPositionDateIndex]];
                    var posDicPrevious = planetPositionData[planetPositionDates[currentPlanetPositionDateIndex > 0 ? currentPlanetPositionDateIndex - 1 : 0]];

                    foreach (Planet p in planets)
                    {
                        p.Position = posDicCurrent[p.Name];

                        if (planetPositionDates != null && planetPositionDates.Length > 0)
                            p.Velocity = (p.Position - posDicPrevious[p.Name]) / DeltaT;
                    }

                    if (spacecraft != null)
                    {
                        spacecraft.Position = spacecraft.Trajectory[currentPlanetPositionDateIndex];
                        spacecraft.Velocity = spacecraft.VelocityTrajectory[currentPlanetPositionDateIndex];
                        spacecraft.CurrentGravitationalInfluence = spacecraft.GravitationalInfluences[currentPlanetPositionDateIndex];
                        spacecraft.ClosestPlanet = spacecraft.ClosestPlanets[currentPlanetPositionDateIndex];

                        if (spacecraft.IsCollided[currentPlanetPositionDateIndex] && animationSpeed >= 0)
                        {
                            runAnimation = false;
                        }
                    }
                } else
                {
                    DATE_RENDER_STRING = planetPositionDates[currentPlanetPositionDateIndex].ToString("yyyy-MM-dd HH:mm");
                    DATE_RENDER_INDEX = currentPlanetPositionDateIndex;
                    //Console.WriteLine(dTime);
                    if (dTime > 0.1)
                    {
                        currentPlanetPositionDateIndex += animationSpeed;
                        if (currentPlanetPositionDateIndex < 0)
                            currentPlanetPositionDateIndex = Sun.Trajectory.Length;

                        if (currentPlanetPositionDateIndex >= Sun.Trajectory.Length)
                        {
                            currentPlanetPositionDateIndex = 0;
                            runAnimation = false;
                        }
                    }

                    foreach (Planet p in planets)
                    {
                        if (p.Trajectory != null && p.VelocityTrajectory != null)
                        {
                            //Console.WriteLine("Planet position update: " + currentPlanetPositionDateIndex);

                            p.Position = p.Trajectory[currentPlanetPositionDateIndex];
                            p.Velocity = p.VelocityTrajectory[currentPlanetPositionDateIndex];

                            //if(p.Name.Equals(PlanetConstants.JUPITER)) Console.WriteLine(p.Position);
                        }
                    }

                    if (spacecraft != null)
                    {
                        spacecraft.Position = spacecraft.Trajectory[currentPlanetPositionDateIndex];
                        spacecraft.Velocity = spacecraft.VelocityTrajectory[currentPlanetPositionDateIndex];
                        spacecraft.CurrentGravitationalInfluence = spacecraft.GravitationalInfluences[currentPlanetPositionDateIndex];
                        spacecraft.ClosestPlanet = spacecraft.ClosestPlanets[currentPlanetPositionDateIndex];

                        if (spacecraft.IsCollided[currentPlanetPositionDateIndex] && animationSpeed >= 0)
                        {
                            runAnimation = false;
                        }
                    }

                }
            }
            

            base.OnUpdateFrame(e);
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            cam.AspectRatio = Size.X / (float)Size.Y;

            var perspective = cam.GetProjectionMatrix();
            GL.MultMatrix(ref perspective);

            GL.Viewport(0, 0, Size.X, Size.Y);


            base.OnResize(e);
        }

        private bool aPressed;
        private bool sPressed;
        private bool dPressed;
        private bool wPressed;
        private bool spacePressed;
        private bool ctrlPressed;
        private bool shiftPressed;

        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            switch (e.Key)
            {
                #region Camera Control
                case Keys.A: aPressed = true; break;
                case Keys.S: sPressed = true; break;
                case Keys.D: dPressed = true; break;
                case Keys.W: wPressed = true; break;
                case Keys.Space: spacePressed = true; break;
                case Keys.LeftControl: ctrlPressed = true; break;
                case Keys.LeftShift: shiftPressed = true; break;
                #endregion Camera Control
                case Keys.KeyPadAdd:
                    animationSpeed += 1;
                    break;
                case Keys.KeyPadSubtract:
                    animationSpeed -= 1;
                    break;
                default: break;
            }

            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyboardKeyEventArgs e)
        {
            switch (e.Key)
            {
                #region Camera Control
                case Keys.A: aPressed = false; break;
                case Keys.S: sPressed = false; break;
                case Keys.D: dPressed = false; break;
                case Keys.W: wPressed = false; break;
                case Keys.Space: spacePressed = false; break;
                case Keys.LeftControl: ctrlPressed = false; break;
                case Keys.LeftShift: shiftPressed = false; break;
                #endregion Camera Control
                case Keys.Escape: CursorState = CursorState.Normal; break;

                case Keys.P:
                    if (planetPositionDates != null && planetPositionDates.Length > 0)
                        runAnimation = !runAnimation;
                    break;
                default: break;
            }

            base.OnKeyUp(e);
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            CursorState = CursorState.Grabbed;

            base.OnMouseDown(e);
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);

            //cam2.Fov -= e.OffsetY;
        }

    }
}
