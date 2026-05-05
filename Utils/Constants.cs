using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OpenTK.Mathematics.MathHelper;

namespace GravityAssistSimulator.Utils
{
    public static class PlanetConstants
    {
        public static readonly string SUN = "sun";
        public static readonly string MERCURY = "mercury";
        public static readonly string VENUS = "venus";
        public static readonly string EARTH = "earth";
        public static readonly string MARS = "mars";
        public static readonly string JUPITER = "jupiter";
        public static readonly string SATURN = "saturn";
        public static readonly string URANUS = "uranus";
        public static readonly string NEPTUNE = "neptune";

        public static readonly int DRAWING_ACCURACY = 30;

        public static readonly float SUN_RADIUS = 696340f; // km
        public static readonly float MERCURY_RADIUS = 2439.7f; // km
        public static readonly float VENUS_RADIUS = 6051.8f; // km
        public static readonly float EARTH_RADIUS = 6371f; // km
        public static readonly float MARS_RADIUS = 3389.5f; // km
        public static readonly float JUPITER_RADIUS = 69911f; // km
        public static readonly float SATURN_RADIUS = 58232f; // km
        public static readonly float URANUS_RADIUS = 25362f; // km
        public static readonly float NEPTUNE_RADIUS = 24622f; // km

        public static readonly double SUN_DRAWING_RADIUS = Math.Cbrt(SUN_RADIUS); // km
        public static readonly double MERCURY_DRAWING_RADIUS = Math.Cbrt(MERCURY_RADIUS); // km
        public static readonly double VENUS_DRAWING_RADIUS = Math.Cbrt(VENUS_RADIUS); // km
        public static readonly double EARTH_DRAWING_RADIUS = Math.Cbrt(EARTH_RADIUS); // km
        public static readonly double MARS_DRAWING_RADIUS = Math.Cbrt(MARS_RADIUS); // km
        public static readonly double JUPITER_DRAWING_RADIUS = Math.Cbrt(JUPITER_RADIUS); // km
        public static readonly double SATURN_DRAWING_RADIUS = Math.Cbrt(SATURN_RADIUS); // km
        public static readonly double URANUS_DRAWING_RADIUS = Math.Cbrt(URANUS_RADIUS); // km
        public static readonly double NEPTUNE_DRAWING_RADIUS = Math.Cbrt(NEPTUNE_RADIUS); // km

        public static readonly double SUN_MASS = 1.98847 * Math.Pow(10, 30); // kg
        public static readonly double MERCURY_MASS = 3.3011 * Math.Pow(10, 23); // kg
        public static readonly double VENUS_MASS = 4.86755 * Math.Pow(10, 24); // kg
        public static readonly double EARTH_MASS = 5.97237 * Math.Pow(10, 24); // kg
        public static readonly double MARS_MASS = 6.4171 * Math.Pow(10, 23); // kg
        public static readonly double JUPITER_MASS = 1.8982 * Math.Pow(10, 27); // kg
        public static readonly double SATURN_MASS = 5.6834 * Math.Pow(10, 26); // kg
        public static readonly double URANUS_MASS = 8.681 * Math.Pow(10, 25); // kg
        public static readonly double NEPTUNE_MASS = 1.02413 * Math.Pow(10, 26); // kg

        public static readonly double G = 6.67259 * Math.Pow(10, -11); // m³ / kg s²
        public static readonly double G_km = G * Math.Pow(10, -9); // km³ / kg s²

    }

    public static class DatabaseConstants
    {
        public static readonly string DATABASE_DEFAULT_FILE = "ephemeries_data.db";
        public static readonly string TABLE_NAME = "ephemeries";

        public static readonly string EPHEMERIES_TIMESTAMPS = "timestamp";
        public static readonly string EPHEMERIES_SUNX = "sunX";
        public static readonly string EPHEMERIES_SUNY = "sunY";
        public static readonly string EPHEMERIES_SUNZ = "sunZ";

        public static readonly string EPHEMERIES_MERCURYX = "mercuryX";
        public static readonly string EPHEMERIES_MERCURYY = "mercuryY";
        public static readonly string EPHEMERIES_MERCURYZ = "mercuryZ";

        public static readonly string EPHEMERIES_VENUSX = "venusX";
        public static readonly string EPHEMERIES_VENUSY = "venusY";
        public static readonly string EPHEMERIES_VENUSZ = "venusZ";

        public static readonly string EPHEMERIES_EARTHX = "earthX";
        public static readonly string EPHEMERIES_EARTHY = "earthY";
        public static readonly string EPHEMERIES_EARTHZ = "earthZ";

        public static readonly string EPHEMERIES_MARSX = "marsX";
        public static readonly string EPHEMERIES_MARSY = "marsY";
        public static readonly string EPHEMERIES_MARSZ = "marsZ";

        public static readonly string EPHEMERIES_JUPITERX = "jupiterX";
        public static readonly string EPHEMERIES_JUPITERY = "jupiterY";
        public static readonly string EPHEMERIES_JUPITERZ = "jupiterZ";

        public static readonly string EPHEMERIES_SATURNX = "saturnX";
        public static readonly string EPHEMERIES_SATURNY = "saturnY";
        public static readonly string EPHEMERIES_SATURNZ = "saturnZ";

        public static readonly string EPHEMERIES_URANUSX = "uranusX";
        public static readonly string EPHEMERIES_URANUSY = "uranusY";
        public static readonly string EPHEMERIES_URANUSZ = "uranusZ";

        public static readonly string EPHEMERIES_NEPTUNEX = "neptuneX";
        public static readonly string EPHEMERIES_NEPTUNEY = "neptuney";
        public static readonly string EPHEMERIES_NEPTUNEZ = "neptuneZ";
    }

    public static class EphemeriesConstants
    {
        /* default delta t in seconds */
        public static readonly int DEFAULT_DELTA_T = 20 * 60;


    }

    public static class PythonConstants
    {
        public static List<Process> PYTHON_PROCESSES = new();
    }

}
