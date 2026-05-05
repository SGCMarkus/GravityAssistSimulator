using GravityAssistSimulator.Objects.Entities;
using GravityAssistSimulator.Utils;
using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GravityAssistSimulator
{
    partial class GravityAssistSimulator : GameWindow
    {
        private void ExecuteCommand(string cmd)
        {
            if (string.IsNullOrEmpty(cmd))
            {
                Console.WriteLine("Command cant be empty!");
                return;
            }

            string[] cmds = cmd.Split(" ");
            switch (cmds[0].ToLower())
            {
                case "manybody":
                    if(cmds.Length > 3)
                    {
                        DateTime startDate = DateTime.Now;
                        DateTime endDate = DateTime.Now;
                        DateTime.TryParse(cmds[1], out startDate);
                        DateTime.TryParse(cmds[2], out endDate);
                        Console.WriteLine("Calculating Many-Body starting with " + startDate.ToString("yyyy-MM-dd HH:mm"));
                        Console.WriteLine("Calculating Many-Body ending with   " + endDate.ToString("yyyy-MM-dd HH:mm"));
                        Console.WriteLine("Time step = " + cmds[3] + " s");

                        int dT = 1;
                        int.TryParse(cmds[3], out dT);

                        //DateTime endDate = startDate - new TimeSpan(0, 0, dT);
                        CalcManybody = true;
                        ManyBodyEndDate = endDate;
                        ManyBodyStartDate = startDate;
                        LoadEphemerisData(startDate, startDate + new TimeSpan(0, 0, 2*dT));
                    } else { Console.WriteLine("Not enough parameters!"); }
                    break;
                case "gen":
                case "generate":
                    GenerateCoordinates(cmds.SubArray(1, -1));
                    break;
                case "open":
                    DBWrapper.OpenConnection(cmds[1]);
                    break;
                case "load":
                    DateTime start = DateTime.Parse(cmds[1]);
                    DateTime end = DateTime.Parse(cmds[2]);
                    LoadEphemerisData(start, end);
                    CalcManybody = false;
                    break;
                //case "set":
                //    DateTime toSet = DateTime.Parse(cmds[1]);
                //    SetEphemerisDate(toSet);
                //    break;
                case "run":
                    runAnimation = true;
                    break;
                case "pause":
                    runAnimation = false;
                    break;
                case "cammove":
                case "set":
                    if(cmds.Length > 1)
                    {
                        switch(cmds[1])
                        {
                            case "date":
                                if(cmds.Length > 2)
                                {
                                    DateTime toSet = DateTime.Parse(cmds[2]);
                                    SetEphemerisDate(toSet, toSet + new TimeSpan(0,0,(int)DeltaT));
                                }
                                break;
                            case "cam":
                                if (cmds.Length > 2)
                                {
                                    if(cmds[2].Equals("speed"))
                                    {
                                        float.TryParse(cmds[3], out movementSpeed);
                                    } else if(cmds[2].Equals("pos"))
                                    {
                                        float x, y, z;
                                        float.TryParse(cmds[3], out x);
                                        float.TryParse(cmds[4], out y);
                                        float.TryParse(cmds[5], out z);
                                        cam.Position = new(x, y, z);
                                    }
                                }
                                break;
                            case "animation":
                            case "ani":
                                int.TryParse(cmds[2], out animationSpeed);
                                break;
                        }
                    }
                    
                    break;
                case "simulate":
                case "sim":
                    Spacecraft sc = null;
                    Vector3d earthVel = Earth.Velocity;
                    if (cmds.Length > 1)
                        switch(cmds[1].ToLower())
                        {
                            case "mercury":
                                
                                if(cmds.Length > 2 && cmds[2].ToLower().Equals("double"))
                                {
                                    sc = new Spacecraft(new Vector3d(57909050 * 2, 0, 0), new Vector3d(0, 0, 0))
                                    {
                                        Velocity = new Vector3d(0, 47.36, 0),
                                        Mass = 1000,
                                    };
                                } else
                                {
                                    sc = new Spacecraft(new Vector3d(57909050, 0, 0), new Vector3d(0, 0, 0))
                                    {
                                        Velocity = new Vector3d(0, 47.36, 0),
                                        Mass = 1000,
                                    };
                                }
                                break;
                            case "earth":
                                if(cmds.Length > 2)
                                {
                                    Vector3d posEarthSim = new();
                                    posEarthSim.X = Earth.Position.X;
                                    posEarthSim.Y = Earth.Position.Y;
                                    posEarthSim.Z = Earth.Position.Z;
                                    switch (cmds[2].ToLower())
                                    {
                                        case "geo":
                                            double geoHeight = 35786; // km
                                            double geoSpeed = 3.07; // km/s

                                            posEarthSim += Earth.Position.Normalized() * (PlanetConstants.EARTH_RADIUS + geoHeight);
                                            sc = new Spacecraft(posEarthSim, new Vector3d(0, 0, 0))
                                            {
                                                Velocity = Vector3d.Cross(posEarthSim.Normalized(), Vector3d.UnitZ) * geoSpeed + earthVel,
                                                Mass = 1000,
                                            };
                                            break;
                                        case "leo":
                                            posEarthSim.X -= 2500;
                                            posEarthSim.Y -= 5500;
                                            posEarthSim.Z += 3400;

                                            sc = new Spacecraft(posEarthSim, new Vector3d(0, 0, 0))
                                            {
                                                Velocity = new Vector3d(7.5, 0.0, 4.0) + earthVel,
                                                Mass = 1000,
                                            };

                                            break;
                                        case "moon":
                                            double moonHeight = 385000; // km
                                            double moonSpeed = 1.022; // km/s

                                            posEarthSim += Earth.Position.Normalized() * (PlanetConstants.EARTH_RADIUS + moonHeight);
                                            sc = new Spacecraft(posEarthSim, new Vector3d(0, 0, 0))
                                            {
                                                Velocity = Vector3d.Cross(posEarthSim.Normalized(), Vector3d.UnitZ) * moonSpeed + earthVel,
                                                Mass = 1000,
                                            };
                                            break;
                                        case "out":
                                            double outHeight = 35786;
                                            double outSpeed = +80;

                                            posEarthSim += Earth.Position.Normalized() * (PlanetConstants.EARTH_RADIUS + outHeight);
                                            Vector3d zCorrection = new(0,0,8);
                                            var plane = Vector3d.Cross(Jupiter.Position, Earth.Position);

                                            sc = new Spacecraft(posEarthSim, new Vector3d(0, 0, 0))
                                            {
                                                Velocity = Vector3d.Cross(posEarthSim.Normalized(), Vector3d.UnitZ) * outSpeed + earthVel + zCorrection,
                                                Mass = 1000,
                                            };
                                            break;
                                        default: break;
                                    }
                                }
                                break;
                            case "jupiter":
                                var jupVel = Jupiter.Velocity;
                                var jupSpeed = jupVel.Length;
                                var jupiterPos = new Vector3d(Jupiter.Position);

                                if (cmds.Length > 2)
                                {
                                    switch (cmds[2].ToLower())
                                    {
                                        case "4":
                                            Vector3d relPos = Jupiter.Position.Normalized() * (PlanetConstants.JUPITER_RADIUS + 280000);

                                            double rotAngle = MathHelper.DegreesToRadians(120);
                                            relPos = relPos * MathHelper.Cos(rotAngle) + Vector3d.Cross(Vector3d.UnitZ, relPos) * MathHelper.Sin(rotAngle)
                                                                         + Vector3d.UnitZ * (Vector3d.Dot(Vector3d.UnitZ, relPos)) * (1 - MathHelper.Cos(rotAngle));
                                            jupiterPos += relPos;

                                            var velDir = jupiterPos.Normalized();
                                            double velRotAngle = MathHelper.DegreesToRadians(-90);
                                            velDir = velDir * MathHelper.Cos(velRotAngle) + Vector3d.Cross(Vector3d.UnitZ, velDir) * MathHelper.Sin(velRotAngle)
                                                                         + Vector3d.UnitZ * (Vector3d.Dot(Vector3d.UnitZ, velDir)) * (1 - MathHelper.Cos(velRotAngle));

                                            sc = new Spacecraft(jupiterPos, Vector3d.Zero)
                                            {
                                                Velocity = velDir * 20,
                                                Mass = 2000,
                                            };

                                            break;
                                        case "3":
                                            Vector3d relPos2 = Jupiter.Position.Normalized() * (PlanetConstants.JUPITER_RADIUS + 1500000);

                                            double rotAngle2 = MathHelper.DegreesToRadians(30);
                                            relPos = relPos2 * MathHelper.Cos(rotAngle2) + Vector3d.Cross(Vector3d.UnitZ, relPos2) * MathHelper.Sin(rotAngle2)
                                                                         + Vector3d.UnitZ * (Vector3d.Dot(Vector3d.UnitZ, relPos2)) * (1 - MathHelper.Cos(rotAngle2));
                                            jupiterPos += relPos2;

                                            var velDir2 = Jupiter.Position.Normalized();

                                            sc = new Spacecraft(jupiterPos, Vector3d.Zero)
                                            {
                                                Velocity = velDir2 * -10,
                                                Mass = 1000,
                                            };

                                            break;
                                        case "2":
                                            jupiterPos += Jupiter.Position.Normalized() * (PlanetConstants.JUPITER_RADIUS + 1500000);


                                            sc = new Spacecraft(jupiterPos, new Vector3d(0, 0, 0))
                                            {
                                                Velocity = Vector3d.Zero,
                                                Mass = 1000,
                                            };
                                            break;
                                        case "1":
                                        default:
                                            Console.WriteLine("Jupiter velocity: " + jupVel.Length);
                                            double jupHeight = 280000; // km
                                            double scSpeed = 50; // km/s

                                            Vector3d scPos = new(129113103, -726860554, 76022800);
                                            Vector3d velVec = Vector3d.Cross(jupVel.Normalized(), Vector3d.UnitZ) * (scSpeed + jupSpeed);

                                            double angle = MathHelper.DegreesToRadians(30);

                                            velVec = velVec * MathHelper.Cos(angle) + Vector3d.Cross(Vector3d.UnitZ, velVec) * MathHelper.Sin(angle)
                                                                          + Vector3d.UnitZ * (Vector3d.Dot(Vector3d.UnitZ, velVec)) * (1 - MathHelper.Cos(angle));

                                            jupiterPos -= Jupiter.Position.Normalized() * (PlanetConstants.JUPITER_RADIUS + jupHeight);
                                            sc = new Spacecraft(scPos, new Vector3d(0, 0, 0))
                                            {
                                                Velocity = velVec,
                                                Mass = 1000,
                                            };
                                            break; ;
                                    }
                                }
                                break;
                            case "ga":
                                if (cmds.Length > 2)
                                {
                                    switch (cmds[2].ToLower())
                                    {
                                        case "4":
                                            sc = new Spacecraft(Earth.Position + Vector3d.UnitZ * 80000 + Vector3d.UnitX * 80000, new Vector3d(0, 0, 0))
                                            {
                                                Velocity = new Vector3d(0, 0, 10),
                                                Mass = 1000,
                                            };

                                            break;
                                        case "2":
                                        case "solo":

                                            break;

                                        case "3":
                                            Vector3d posEarthSim = new();
                                            posEarthSim.X = Earth.Position.X;
                                            posEarthSim.Y = Earth.Position.Y;
                                            posEarthSim.Z = Earth.Position.Z;

                                            double testSpeed = 5;
                                            double testHeight = 10000;

                                            posEarthSim -= Earth.Position.Normalized() * (PlanetConstants.EARTH_RADIUS + testHeight);

                                            sc = new Spacecraft(posEarthSim, new Vector3d(0, 0, 0))
                                            {
                                                //Velocity = Vector3d.Cross(posEarthSim.Normalized(), Vector3d.UnitZ) * testSpeed + earthVel,
                                                Velocity = Vector3d.Cross(posEarthSim.Normalized(), Vector3d.UnitZ) * testSpeed,
                                                Mass = 1000,
                                            };

                                            break;
                                        case "1":
                                        case "parker":
                                            Vector3d earthPosParker = new Vector3d(114994592.00393549, -98786680.30652186, 35599.1753638908267);

                                            double angleBetweenEarthPos = Vector3d.CalculateAngle(earthPosParker, Earth.Position);
                                            var plane = Vector3d.Cross(earthPosParker, Earth.Position).Normalized();

                                            Vector3d parkerStartPos = new();
                                            parkerStartPos.X = 1.14986 * Math.Pow(10, 8);
                                            parkerStartPos.Y = -9.87872 * Math.Pow(10, 7);
                                            parkerStartPos.Z = -2513.77;

                                            Vector3d parkerStartVel = new();
                                            parkerStartVel.X = 8.67732;
                                            parkerStartVel.Y = 11.9427;
                                            parkerStartVel.Z = -2.75667;

                                            Vector3d origVelPointer = parkerStartPos + parkerStartVel;

                                            double angleStartPosVel = Vector3d.CalculateAngle(parkerStartPos, parkerStartVel);

                                            Vector3d earthPosRot = earthPosParker * MathHelper.Cos(angleBetweenEarthPos) + Vector3d.Cross(plane, earthPosParker) * MathHelper.Sin(angleBetweenEarthPos)
                                                              + plane * (Vector3d.Dot(plane, earthPosParker)) * (1 - MathHelper.Cos(angleBetweenEarthPos));

                                            Console.WriteLine("Earth Pos Parker: " + earthPosParker);
                                            Console.WriteLine("Earth Pos Rotated: " + earthPosRot);
                                            Console.WriteLine("Earth Pos Own: " + Earth.Position);

                                            var earthPosDiff = Earth.Position - earthPosRot;
                                            Console.WriteLine("Earth Pos Diff: " + earthPosDiff);

                                            Vector3d parkerPosRot = parkerStartPos * MathHelper.Cos(angleBetweenEarthPos) + Vector3d.Cross(plane, parkerStartPos) * MathHelper.Sin(angleBetweenEarthPos)
                                                              + plane * (Vector3d.Dot(plane, parkerStartPos)) * (1 - MathHelper.Cos(angleBetweenEarthPos));
                                            parkerPosRot += earthPosDiff;

                                            Vector3d velPointerRot = origVelPointer * MathHelper.Cos(angleBetweenEarthPos) + Vector3d.Cross(plane, origVelPointer) * MathHelper.Sin(angleBetweenEarthPos)
                                                              + plane * (Vector3d.Dot(plane, origVelPointer)) * (1 - MathHelper.Cos(angleBetweenEarthPos));
                                            velPointerRot += earthPosDiff;

                                            Vector3d newParkerVel = velPointerRot - parkerPosRot;

                                            Console.WriteLine("Pos Parker: " + parkerStartPos);
                                            Console.WriteLine("Pos Parker Rotated: " + parkerPosRot);
                                            Console.WriteLine("Distance Parker Earth: " + Vector3d.Distance(parkerStartPos, earthPosParker));
                                            Console.WriteLine("Distance Parker Earth Rotated: " + Vector3d.Distance(parkerPosRot, Earth.Position));
                                            Console.WriteLine("Vel Parker: " + parkerStartVel + "; Abs: " + parkerStartVel.Length);
                                            Console.WriteLine("Vel Parker Rotated: " + newParkerVel + "; Abs: " + newParkerVel.Length);

                                            sc = new Spacecraft(parkerPosRot, new Vector3d(0, 0, 0))
                                            {
                                                Velocity = newParkerVel,
                                                Mass = 1000,
                                            };
                                            break;

                                        default:
                                            break;
                                    }
                                }
                                break;
                            default: break;
                        }
                    if(sc != null)
                    {
                        if(!CalcManybody)
                        {
                            GASMath.CalculateTrajectorySingleBody(sc, planetPositionData, planets, DeltaT);
                        } else
                        {
                            ManyBodyCalcDone = GASMath.CalculateTrajectoryManyBody(sc, planetPositionData, planets, ManyBodyStartDate, ManyBodyEndDate, DeltaT);
                        }
                        spacecraft = sc;

                    }
                    break;
                case "exit":
                case "quit":
                    Close();
                    break;
                case "test":
                    int ind = 0;
                    Console.WriteLine(Sun.Trajectory[ind]);
                    Console.WriteLine(Earth.Trajectory[ind]);
                    break;
                case "save":
                    if(cmds.Length > 1)
                    {
                        if (spacecraft != null)
                        {
                            SaveSCData(spacecraft, cmds[1]);
                        }

                    } else
                    {
                        Console.WriteLine("save command requires second parameter filename");
                    }
                    break;
                default:
                    Console.WriteLine("Command unknown: " + cmds[0]);
                    break;
            }
        }

        private void SaveSCData(Spacecraft spacecraft, string fileName)
        {
            int maxL = spacecraft.Trajectory.Length;
            if (spacecraft.TrajectoryEuler.Length > maxL) maxL = spacecraft.TrajectoryEuler.Length;
            if (spacecraft.TrajectoryRK2.Length > maxL) maxL = spacecraft.TrajectoryRK2.Length;

            string seperator = "#";

            if(!File.Exists(fileName))
            {
                Console.WriteLine("File " + fileName + " doesnt exist, creating...");
                //File.Create(fileName);
            }

            var fstream = File.OpenWrite(fileName);

            using(var swriter = new StreamWriter(fstream))
            {
                for (int i = 0; i < maxL; i++)
                {
                    StringBuilder sb = new();
                    try
                    {
                        sb.Append(spacecraft.ClosestPlanets[i]).Append(seperator);
                        sb.Append(spacecraft.GravitationalInfluences[i]).Append(seperator);
                        sb.Append(spacecraft.TrajectoryEuler[i].X).Append(seperator).Append(spacecraft.TrajectoryEuler[i].Y).Append(seperator).Append(spacecraft.TrajectoryEuler[i].Z).Append(seperator);
                        sb.Append(spacecraft.VelocityTrajectoryEuler[i].X).Append(seperator).Append(spacecraft.VelocityTrajectoryEuler[i].Y).Append(seperator).Append(spacecraft.VelocityTrajectoryEuler[i].Z).Append(seperator);
                        sb.Append(spacecraft.TrajectoryRK2[i].X).Append(seperator).Append(spacecraft.TrajectoryRK2[i].Y).Append(seperator).Append(spacecraft.TrajectoryRK2[i].Z).Append(seperator);
                        sb.Append(spacecraft.VelocityTrajectoryRK2[i].X).Append(seperator).Append(spacecraft.VelocityTrajectoryRK2[i].Y).Append(seperator).Append(spacecraft.VelocityTrajectoryRK2[i].Z).Append(seperator);
                        sb.Append(spacecraft.Trajectory[i].X).Append(seperator).Append(spacecraft.Trajectory[i].Y).Append(seperator).Append(spacecraft.Trajectory[i].Z).Append(seperator);
                        sb.Append(spacecraft.VelocityTrajectory[i].X).Append(seperator).Append(spacecraft.VelocityTrajectory[i].Y).Append(seperator).Append(spacecraft.VelocityTrajectory[i].Z).Append(seperator);
                        //sb.AppendLine();
                        swriter.WriteLine(sb.ToString());
                    } catch(Exception e) { Console.WriteLine(e.ToString()); } finally
                    {
                        if (i % 10000 == 0)
                        {
                            swriter.Flush();
                        }
                    }
                }
                swriter.Flush();
            }
            
        }

        private void GenerateCoordinates(string[] cmds, int timeBetweenEphemerisEntries = 0)
        {
            if (timeBetweenEphemerisEntries == 0)
                timeBetweenEphemerisEntries = EphemeriesConstants.DEFAULT_DELTA_T;

            DateTime startDate = DateTime.Parse(cmds[0]);
            DateTime endDate = DateTime.Parse(cmds[1]);

            if(cmds.Length >= 3)
            {
                timeBetweenEphemerisEntries = int.Parse(cmds[2]);
            }

            if(startDate > endDate) // make sure the end date is actually after the start date
            {
                var tmpDate = startDate;
                startDate = endDate;
                endDate = tmpDate;
            }

            TimeSpan splitDiff = new(1, 0, 0, 0);

            PyWrapper.GenerateEphemerisForDates(startDate, endDate, splitDiff, timeBetweenEphemerisEntries);

        }

        private void LoadEphemerisData(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate) // make sure the end date is actually after the start date
            {
                var tmpDate = startDate;
                startDate = endDate;
                endDate = tmpDate;
            }

            planetPositionData = DBWrapper.GetEphemerisForTimeSpan(startDate, endDate);
            var dates = new List<DateTime>(planetPositionData.Keys);
            dates.Sort();
            planetPositionDates = dates.ToArray();

            cam.Position = Vector3.UnitZ * 2000;

            double dT = 0;
            if (planetPositionDates.Length > 2)
            {
                Console.WriteLine("Test");
                var delta = planetPositionDates[1] - planetPositionDates[0];
                dT = delta.TotalSeconds;
            }
            DeltaT = dT;

            Console.WriteLine(DeltaT);
            Console.WriteLine(planetPositionDates.Length);

            DateTime nextDate = planetPositionDates[1];

            Console.WriteLine(startDate);
            Console.WriteLine(nextDate);

            SetEphemerisDate(startDate, nextDate);

            if(CalcManybody)
            {
                List<DateTime> newDates = new List<DateTime>();
                DateTime current = ManyBodyStartDate.Date;

                while(current < ManyBodyEndDate)
                {
                    newDates.Add(current);
                    current = current + new TimeSpan(0, 0, (int)DeltaT);
                }
                planetPositionDates = newDates.ToArray();
                Console.WriteLine("New Length: " + planetPositionDates.Length);
            }
        }

        private void SetEphemerisDate(DateTime toSet, DateTime nextDate)
        {
            if(planetPositionData.ContainsKey(toSet))
            {
                Sun.Position = planetPositionData[toSet][PlanetConstants.SUN];
                Mercury.Position = planetPositionData[toSet][PlanetConstants.MERCURY];
                Venus.Position = planetPositionData[toSet][PlanetConstants.VENUS];
                Earth.Position = planetPositionData[toSet][PlanetConstants.EARTH];
                Mars.Position = planetPositionData[toSet][PlanetConstants.MARS];
                Jupiter.Position = planetPositionData[toSet][PlanetConstants.JUPITER];
                Saturn.Position = planetPositionData[toSet][PlanetConstants.SATURN];
                Uranus.Position = planetPositionData[toSet][PlanetConstants.URANUS];
                Neptune.Position = planetPositionData[toSet][PlanetConstants.NEPTUNE];

                Sun.Velocity = (planetPositionData[nextDate][PlanetConstants.SUN] - Sun.Position) / (1 * DeltaT);
                Mercury.Velocity = (planetPositionData[nextDate][PlanetConstants.MERCURY] - Mercury.Position) / (1 * DeltaT);
                Venus.Velocity = (planetPositionData[nextDate][PlanetConstants.VENUS] - Venus.Position) / (1 * DeltaT);
                Earth.Velocity = (planetPositionData[nextDate][PlanetConstants.EARTH] - Earth.Position) / (1 * DeltaT);
                Mars.Velocity = (planetPositionData[nextDate][PlanetConstants.MARS] - Mars.Position) / (1 * DeltaT);
                Jupiter.Velocity = (planetPositionData[nextDate][PlanetConstants.JUPITER] - Jupiter.Position) / (1 * DeltaT);
                Saturn.Velocity = (planetPositionData[nextDate][PlanetConstants.SATURN] - Saturn.Position) / (1 * DeltaT);
                Uranus.Velocity = (planetPositionData[nextDate][PlanetConstants.URANUS] - Uranus.Position) / (1 * DeltaT);
                Neptune.Velocity = (planetPositionData[nextDate][PlanetConstants.NEPTUNE] - Neptune.Position) / (1 * DeltaT);

                currentPlanetPositionDateIndex = Array.IndexOf(planetPositionDates, toSet);
            }
        }

    }
}
