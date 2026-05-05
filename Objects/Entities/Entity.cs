using GravityAssistSimulator.Utils;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GravityAssistSimulator.Objects.Entities
{
    public abstract class Entity
    {
        // ------------ RK4 ----------------------
        protected Vector3d[] _drawingTrajectory;
        protected Vector3d[] _trajectory;
        public Vector3d[] Trajectory
        {
            get
            {
                return _trajectory;
            }
            set
            {
                _trajectory = value;
                _drawingTrajectory = GASMath.CbrtRadialVec(value);
            }
        }
        public Vector3d[] VelocityTrajectory { get; set; }

        // ----------------- RK2 -------------------
        public Vector3d[] TrajectoryRK2 { get; set; }
        public Vector3d[] VelocityTrajectoryRK2 { get; set; }

        // ------------------ Euler -------------------
        public Vector3d[] TrajectoryEuler { get; set; }
        public Vector3d[] VelocityTrajectoryEuler { get; set; }

        private Vector3d _position = new Vector3d();
        public Vector3d Position {
            get { return _position; }
            set { 
                _position = value;
                DrawingPosition = GASMath.CbrtRadialVec(value);
            } }

        public Vector3d DrawingPosition { get; private set; }

        public Vector3d Size { get; set; }

        public Vector3d Velocity { get; set; }

        public Vector3d Acceleration { get; set; }

        public double Mass { get; set; }

        public bool[,] moveable;

        public Entity(Vector3d pos, Vector3d s)
        {
            Position = pos;
            Size = s;
            moveable = new bool[,] { { true, true, true }, { true, true, true } };
        }

        public abstract void Draw();


    }
}
