using GravityAssistSimulator.Objects.Entities;
using MathNet.Numerics.LinearAlgebra;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using MathNet.Numerics.OdeSolvers;

namespace GravityAssistSimulator.Utils
{
    public static class GASMath
    {
        public static Vector3d CbrtRadialVec(Vector3d vec)
        {
            return vec.Normalized() * Math.Cbrt(vec.Length);
        }

        public static Vector3d[] CbrtRadialVec(Vector3d[] vec)
        {
            Vector3d[] outVec = new Vector3d[vec.Length];
            for(int i = 0; i < outVec.Length; i++)
            {
                outVec[i] = vec[i].Normalized() * Math.Cbrt(vec[i].Length);
            }
            return outVec;
        }

        public static Vector3d SqrtRadialVec(Vector3d vec)
        {
            return vec.Normalized() * Math.Sqrt(vec.Length);
        }

        public static Vector3d[] SqrtRadialVec(Vector3d[] vec)
        {
            Vector3d[] outVec = new Vector3d[vec.Length];
            for (int i = 0; i < outVec.Length; i++)
            {
                Vector3d direction = vec[i].Normalized();

                outVec[i] = direction * Math.Sqrt(vec.Length);
            }
            return outVec;
        }

        public static Vector<double>[] EulerIntegration(Vector<double> y0, int start, int end, int steps, Func<double, Vector<double>, Vector<double>> func)
        {
            List<Vector<double>> ret = new();

            double stepSize = (end - start - 1) / (double)steps;

            Vector<double> current = y0;
            Vector<double> next;

            ret.Add(Vector<double>.Build.Dense(current.ToArray()));

            for (double i = start; i < end-1; i += stepSize)
            {
                next = func(i, current);
                current = current + next;
                ret.Add(Vector<double>.Build.Dense(current.ToArray()));
            }

            return ret.ToArray();
        }

        public static bool CalculateTrajectoryManyBody(Spacecraft sc, Dictionary<DateTime, Dictionary<string, Vector3d>> planetPositionData, List<Planet> planets, DateTime startDate, DateTime endDate, double deltaT)
        {
            int arraySize = 6 + 6 * planets.Count;
            var numSteps = (endDate - startDate).TotalSeconds / deltaT;

            var initVec1 = new double[arraySize];
            initVec1[0] = sc.Position.X; initVec1[1] = sc.Position.Y; initVec1[2] = sc.Position.Z;
            initVec1[3] = sc.Velocity.X; initVec1[4] = sc.Velocity.Y; initVec1[5] = sc.Velocity.Z;

            Console.WriteLine("Calculating for Spacecraft with: ");
            Console.WriteLine("Speed: " + sc.Velocity.Length + " km/s");
            Console.WriteLine("Mass: " + sc.Mass + " kg");
            Console.WriteLine("From " + startDate.ToString("yyyy-MM-dd HH:mm") + " to " + endDate.ToString("yyyy-MM-dd HH:mm") + " every " + deltaT + " s");
            //Console.WriteLine(planets[1].Name + " speed: " + planets[1].Velocity.Length);

            for (int i = 6, j = 0; i < arraySize; i += 6, j++)
            {
                initVec1[i] = planets[j].Position.X;
                initVec1[i + 1] = planets[j].Position.Y;
                initVec1[i + 2] = planets[j].Position.Z;
                initVec1[i + 3] = planets[j].Velocity.X;
                initVec1[i + 4] = planets[j].Velocity.Y;
                initVec1[i + 5] = planets[j].Velocity.Z;
            }

            sc.IsCollided = new bool[(int)numSteps];
            sc.GravitationalInfluences = new Planet[(int)numSteps];
            sc.ClosestPlanets = new Planet[(int)numSteps];

            var initVec = Vector<double>.Build.Dense(initVec1);
            int startIndex = 0;
            int endIndex = (int)numSteps - 1;

            Func<double, Vector<double>, Vector<double>> manyBodyFunc = (index, stateVec) => 
            {
                Vector3d sc_pos = new(stateVec[0], stateVec[1], stateVec[2]);

                double[] X_ddot = new double[arraySize / 6];
                double[] Y_ddot = new double[arraySize / 6];
                double[] Z_ddot = new double[arraySize / 6];

                double maxSCAcc = 0;
                double minDist = double.MaxValue;

                for (int i = 0, k = 6; i < planets.Count; i++, k += 6)
                {
                    double mu = PlanetConstants.G_km * planets[i].Mass;

                    Vector3d planet1Pos = new();

                    planet1Pos.X = stateVec[k];
                    planet1Pos.Y = stateVec[k + 1];
                    planet1Pos.Z = stateVec[k + 2];

                    double planet1_x_acc = 0;
                    double planet1_y_acc = 0;
                    double planet1_z_acc = 0;

                    for (int j = 0, l = 6; j < planets.Count; j++, l += 6)
                    {
                        if (i == j) continue;
                        double mv = PlanetConstants.G_km * planets[j].Mass;
                        Vector3d planet2Pos = new();
                        planet2Pos.X = stateVec[l];
                        planet2Pos.Y = stateVec[l + 1];
                        planet2Pos.Z = stateVec[l + 2];

                        double r_planet = Vector3d.Distance(planet1Pos, planet2Pos);
                        double r2_planet = MathHelper.Pow(r_planet, 2);
                        Vector3d dirVecPlanets = Vector3d.Normalize(planet1Pos - planet2Pos);

                        planet1_x_acc += -mv * dirVecPlanets.X / r2_planet;
                        planet1_y_acc += -mv * dirVecPlanets.Y / r2_planet;
                        planet1_z_acc += -mv * dirVecPlanets.Z / r2_planet;
                    }
                    double r = Vector3d.Distance(sc_pos, planet1Pos);
                    double r2 = MathHelper.Pow(r, 2);
                    Vector3d dirVec = Vector3d.Normalize(sc_pos - planet1Pos);

                    double sc_x_acc = -mu * dirVec.X / r2;
                    double sc_y_acc = -mu * dirVec.Y / r2;
                    double sc_z_acc = -mu * dirVec.Z / r2;

                    double currAcc = new Vector3d(sc_x_acc, sc_y_acc, sc_z_acc).Length;
                    if (currAcc > maxSCAcc)
                    {
                        maxSCAcc = currAcc;
                        sc.GravitationalInfluences[(int)index] = planets[i];
                    }

                    if (r < minDist)
                    {
                        minDist = r;
                        sc.ClosestPlanets[(int)index] = planets[i];
                    }

                    if (r < planets[i].Radius)
                    {
                        sc.IsCollided[(int)index] = true;
                    }

                    X_ddot[0] += sc_x_acc;
                    Y_ddot[0] += sc_y_acc;
                    Z_ddot[0] += sc_z_acc;

                    double sc_mass = PlanetConstants.G_km * sc.Mass;
                    dirVec = Vector3d.Normalize(planet1Pos - sc_pos);
                    planet1_x_acc += -sc_mass * dirVec.X / r2;
                    planet1_y_acc += -sc_mass * dirVec.Y / r2;
                    planet1_z_acc += -sc_mass * dirVec.Z / r2;

                    X_ddot[i + 1] += planet1_x_acc;
                    Y_ddot[i + 1] += planet1_y_acc;
                    Z_ddot[i + 1] += planet1_z_acc;

                    Vector3d acc = new(X_ddot[i], Y_ddot[i], Z_ddot[i]);
                }

                double[] outVec = new double[arraySize];
                outVec[0] = stateVec[3] * deltaT; outVec[1] = stateVec[4] * deltaT; outVec[2] = stateVec[5] * deltaT;
                outVec[3] = X_ddot[0] * deltaT; outVec[4] = Y_ddot[0] * deltaT; outVec[5] = Z_ddot[0] * deltaT;

                for (int i = 6, j = 1; i < arraySize; i += 6, j++)
                {
                    outVec[i] = stateVec[i + 3] * deltaT;
                    outVec[i + 1] = stateVec[i + 4] * deltaT;
                    outVec[i + 2] = stateVec[i + 5] * deltaT;
                    outVec[i + 3] = X_ddot[j] * deltaT;
                    outVec[i + 4] = Y_ddot[j] * deltaT;
                    outVec[i + 5] = Z_ddot[j] * deltaT;
                }

                return Vector<double>.Build.Dense(outVec);
            };

            Vector<double>[] resultEuler = EulerIntegration(initVec, startIndex, endIndex, (int)numSteps, manyBodyFunc);
            Vector<double>[] resultSecondOrderRungeKutta = RungeKutta.SecondOrder(initVec, startIndex, endIndex, (int)numSteps, manyBodyFunc);
            Vector<double>[] resultFourthOrderRungeKutta = RungeKutta.FourthOrder(initVec, startIndex, endIndex, (int)numSteps, manyBodyFunc);

            var posRK4 = new Vector3d[resultFourthOrderRungeKutta.Length];
            var velRK4 = new Vector3d[resultFourthOrderRungeKutta.Length];
            var posRK2 = new Vector3d[resultSecondOrderRungeKutta.Length];
            var velRK2 = new Vector3d[resultSecondOrderRungeKutta.Length];
            var posEuler = new Vector3d[resultEuler.Length];
            var velEuler = new Vector3d[resultEuler.Length];
            var strongestPull = new Vector3d[resultFourthOrderRungeKutta.Length];

            Dictionary<Planet, Vector3d[]> planetPos = new();
            Dictionary<Planet, Vector3d[]> planetVel = new();

            foreach (Planet p in planets)
            {
                planetPos.Add(p, new Vector3d[resultFourthOrderRungeKutta.Length]);
                planetVel.Add(p, new Vector3d[resultFourthOrderRungeKutta.Length]);
            }

            for (int i = 0; i < resultFourthOrderRungeKutta.Length; i++)
            {
                posRK4[i] = new Vector3d(resultFourthOrderRungeKutta[i][0], resultFourthOrderRungeKutta[i][1], resultFourthOrderRungeKutta[i][2]);
                velRK4[i] = new Vector3d(resultFourthOrderRungeKutta[i][3], resultFourthOrderRungeKutta[i][4], resultFourthOrderRungeKutta[i][5]);

                for (int j = 0, k = 6; j < planets.Count; j++, k += 6)
                {
                    planetPos[planets[j]][i] = new Vector3d(resultFourthOrderRungeKutta[i][k], resultFourthOrderRungeKutta[i][k + 1], resultFourthOrderRungeKutta[i][k + 2]);
                    planetVel[planets[j]][i] = new Vector3d(resultFourthOrderRungeKutta[i][k + 3], resultFourthOrderRungeKutta[i][k + 4], resultFourthOrderRungeKutta[i][k + 5]);
                }
            }

            for (int i = 0; i < resultSecondOrderRungeKutta.Length; i++)
            {
                posRK2[i] = new Vector3d(resultSecondOrderRungeKutta[i][0], resultSecondOrderRungeKutta[i][1], resultSecondOrderRungeKutta[i][2]);
                velRK2[i] = new Vector3d(resultSecondOrderRungeKutta[i][3], resultSecondOrderRungeKutta[i][4], resultSecondOrderRungeKutta[i][5]);
            }

            for (int i = 0; i < resultEuler.Length; i++)
            {
                posEuler[i] = new Vector3d(resultEuler[i][0], resultEuler[i][1], resultEuler[i][2]);
                velEuler[i] = new Vector3d(resultEuler[i][3], resultEuler[i][4], resultEuler[i][5]);
            }

            foreach (var p in planets)
            {
                p.Trajectory = planetPos[p];
                p.VelocityTrajectory = planetVel[p];
            }

            sc.Trajectory = posRK4;
            sc.VelocityTrajectory = velRK4;

            sc.TrajectoryRK2 = posRK2;
            sc.VelocityTrajectoryRK2 = velRK2;

            sc.TrajectoryEuler = posEuler;
            sc.VelocityTrajectoryEuler = velEuler;

            Console.WriteLine("Euler length: " + resultEuler.Length);
            Console.WriteLine("RK2 length: " + resultSecondOrderRungeKutta.Length);
            Console.WriteLine("RK4 length: " + resultFourthOrderRungeKutta.Length);

            Console.WriteLine("Calculations done...");
            return true;
        }

        public static void CalculateTrajectorySingleBody(Spacecraft sc, Dictionary<DateTime, Dictionary<string, Vector3d>> planetPositionData, List<Planet> planets, double deltaT)
        {
            var initVec = Vector<double>.Build.Dense(new[] { sc.Position.X, sc.Position.Y, sc.Position.Z,
                                                             sc.Velocity.X, sc.Velocity.Y, sc.Velocity.Z});
            Console.WriteLine(initVec);
            int startIndex = 0;
            int endIndex = planetPositionData.Count - 1;
            var datesArray = new DateTime[planetPositionData.Count];
            planetPositionData.Keys.CopyTo(datesArray, 0);

            sc.IsCollided = new bool[planetPositionData.Count];
            sc.GravitationalInfluences = new Planet[planetPositionData.Count];
            sc.ClosestPlanets = new Planet[planetPositionData.Count];

            Console.WriteLine("dT: " + deltaT);
            Console.WriteLine("Starting calculations...");
            var resultFourthOrderRungeKutta = RungeKutta.FourthOrder(initVec, startIndex, endIndex, planetPositionData.Count, (index, stateVec) =>
            {
                var curDate = datesArray[(int)index];

                double X = stateVec[0];
                double Y = stateVec[1];
                double Z = stateVec[2];
                Vector3d posVec = new(X, Y, Z);

                double X_dot = stateVec[3];
                double Y_dot = stateVec[4];
                double Z_dot = stateVec[5];

                double X_ddot = 0;
                double Y_ddot = 0;
                double Z_ddot = 0;

                double maxAcc = 0;
                double minDist = double.MaxValue;

                foreach (Planet p in planets)
                {
                    double mu = PlanetConstants.G_km * p.Mass;
                    Vector3d planetPos = planetPositionData[curDate][p.Name];

                    double r = Vector3d.Distance(posVec, planetPos);
                    double r2 = MathHelper.Pow(r, 2);
                    Vector3d dirVec = Vector3d.Normalize(posVec - planetPos);

                    if (r < minDist)
                    {
                        minDist = r;
                        sc.ClosestPlanets[(int)index] = p;
                    }

                    if (r < p.Radius)
                    {
                        sc.IsCollided[(int)index] = true;
                    }

                    double x_acc = -mu * dirVec.X / r2;
                    double y_acc = -mu * dirVec.Y / r2;
                    double z_acc = -mu * dirVec.Z / r2;
                    double currAcc = new Vector3d(x_acc, y_acc, z_acc).Length;
                    if (currAcc > maxAcc)
                    {
                        maxAcc = currAcc;
                        sc.GravitationalInfluences[(int)index] = p;
                    }

                    X_ddot += x_acc;
                    Y_ddot += y_acc;
                    Z_ddot += z_acc;
                }

                var outVec = Vector<double>.Build.Dense(new[] { X_dot * deltaT, Y_dot * deltaT, Z_dot * deltaT, X_ddot * deltaT, Y_ddot * deltaT, Z_ddot * deltaT });

                return outVec;
            });

            var pos = new Vector3d[resultFourthOrderRungeKutta.Length];
            var vel = new Vector3d[resultFourthOrderRungeKutta.Length];
            var strongestPull = new Vector3d[resultFourthOrderRungeKutta.Length];

            Console.WriteLine("Count1: " + planetPositionData.Count);

            Console.WriteLine("Count2: " + resultFourthOrderRungeKutta.Length);

            for (int i = 0; i < resultFourthOrderRungeKutta.Length; i++)
            {
                pos[i] = new Vector3d(resultFourthOrderRungeKutta[i][0], resultFourthOrderRungeKutta[i][1], resultFourthOrderRungeKutta[i][2]);
                vel[i] = new Vector3d(resultFourthOrderRungeKutta[i][3], resultFourthOrderRungeKutta[i][4], resultFourthOrderRungeKutta[i][5]);
            }

            sc.Trajectory = pos;
            sc.VelocityTrajectory = vel;
            Console.WriteLine("Calculations done...");
        }

    }
}
