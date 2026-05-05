using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using OpenTK.Mathematics;

namespace GravityAssistSimulator.Utils
{
    public static class DBWrapper
    {
        private static bool dbExists = false;

        private static SqliteConnection connection;

        /*static DBWrapper()
        {
            OpenConnection(DatabaseConstants.DATABASE_DEFAULT_FILE);
        }*/

        public static bool IsConnectionOpen()
        {
            return (connection != null && connection.State == System.Data.ConnectionState.Open);
        }

        public static void OpenConnection(string filename = null)
        {
            if (filename == null)
                filename = DatabaseConstants.DATABASE_DEFAULT_FILE;

            if(IsConnectionOpen())
            {
                Console.WriteLine("Switching database from {0} to {1}", connection.DataSource, filename);
                connection.Close();
                dbExists = false;
            }

            if (File.Exists(filename))
            {
                dbExists = true;
            }

            var connectionString = new SqliteConnectionStringBuilder()
            {
                DataSource = filename,
                Mode = dbExists ? SqliteOpenMode.ReadWrite : SqliteOpenMode.ReadWriteCreate,
                Cache = SqliteCacheMode.Shared,
            }.ToString();

            Console.WriteLine(connectionString);

            connection = new SqliteConnection(connectionString);
            try
            {
                connection.Open();
            }
            catch (Exception e)
            {
                Console.WriteLine("Could not open database connection, generation failed");
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
            }
            finally
            {
                if (!dbExists)
                {
                    CreateEphemerisTable();
                }
            }
        }

        private static void CreateEphemerisTable()
        {
            if(!IsConnectionOpen())
            {
                OpenConnection();
            }

            SqliteCommand command;

            string createTable = string.Format(@"CREATE TABLE {0} (
timestamp DATETIME NOT NULL PRIMARY KEY,
sunX DOUBLE,
sunY DOUBLE,
sunZ DOUBLE,
mercuryX DOUBLE,
mercuryY DOUBLE,
mercuryZ DOUBLE,
venusX DOUBLE,
venusY DOUBLE,
venusZ DOUBLE,
earthX DOUBLE,
earthY DOUBLE,
earthZ DOUBLE,
marsX DOUBLE,
marsY DOUBLE,
marsZ DOUBLE,
jupiterX DOUBLE,
jupiterY DOUBLE,
jupiterZ DOUBLE,
saturnX DOUBLE,
saturnY DOUBLE,
saturnZ DOUBLE,
uranusX DOUBLE,
uranusY DOUBLE,
uranusZ DOUBLE,
neptuneX DOUBLE,
neptuneY DOUBLE,
neptuneZ DOUBLE
);", DatabaseConstants.TABLE_NAME);
            command = connection.CreateCommand();
            command.CommandText = createTable;
            command.ExecuteNonQuery();
        }

        public static bool InsertDataFromFile(string filename)
        {
            if (!IsConnectionOpen())
            {
                OpenConnection();
            }

            if (!File.Exists(filename))
                return false;

            bool ret = false;

            foreach(string line in File.ReadLines(filename))
            {
                if (InsertEphemerisFileLine(line)) ret = true;
            }

            return ret;
        }

        private static bool InsertEphemerisFileLine(string line)
        {
            string[] parts = line.Split("#");
            if (parts.Length != 28)
                return false;

            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = string.Format(@"INSERT INTO {0}
                                                    VALUES ('{1}', {2}, {3}, {4}, {5}, {6}, {7},
                                                    {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16},
                                                    {17}, {18}, {19}, {20}, {21}, {22}, {23}, {24}, {25},
                                                    {26}, {27}, {28})",
                                     DatabaseConstants.TABLE_NAME, parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], parts[6],
                                     parts[7], parts[8], parts[9], parts[10], parts[11], parts[12], parts[13], parts[14],
                                     parts[15], parts[16], parts[17], parts[18], parts[19], parts[20], parts[21], parts[22],
                                     parts[23], parts[24], parts[25], parts[26], parts[27]);
            try
            {
                var insertedRows = insertCmd.ExecuteNonQuery();
                if (insertedRows <= 0) return false;
                return true;
            } catch(Exception e)
            {
                Console.WriteLine("Error inserting: ");
                Console.WriteLine(insertCmd.CommandText);
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                return false;
            }
        }

        public static Dictionary<DateTime, Dictionary<string, Vector3d>> GetEphemerisForTimeSpan(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate) // make sure the end date is actually after the start date
            {
                var tmpDate = startDate;
                startDate = endDate;
                endDate = tmpDate;
            }

            var readCmd = connection.CreateCommand();
            readCmd.CommandText = string.Format(@"SELECT * FROM {0}
                                                  WHERE timestamp BETWEEN '{1}' AND '{2}'                                                  
                                                  ORDER BY timestamp ASC;", DatabaseConstants.TABLE_NAME,
                                                  startDate.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                                                  endDate.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            Console.WriteLine(readCmd.CommandText);
            var reader = readCmd.ExecuteReader();

            Dictionary<DateTime, Dictionary<string, Vector3d>> retDic = new();
            while (reader.Read())
            {
                try
                {
                    var time = DateTime.Parse((string)reader[DatabaseConstants.EPHEMERIES_TIMESTAMPS]);


                    Dictionary<string, Vector3d> tmp = new();

                    tmp.Add(PlanetConstants.SUN, new Vector3d(
                        (double)reader[DatabaseConstants.EPHEMERIES_SUNX],
                        (double)reader[DatabaseConstants.EPHEMERIES_SUNY],
                        (double)reader[DatabaseConstants.EPHEMERIES_SUNZ]
                        ));

                    tmp.Add(PlanetConstants.MERCURY, new Vector3d(
                        (double)reader[DatabaseConstants.EPHEMERIES_MERCURYX],
                        (double)reader[DatabaseConstants.EPHEMERIES_MERCURYY],
                        (double)reader[DatabaseConstants.EPHEMERIES_MERCURYZ]
                        ));

                    tmp.Add(PlanetConstants.VENUS, new Vector3d(
                        (double)reader[DatabaseConstants.EPHEMERIES_VENUSX],
                        (double)reader[DatabaseConstants.EPHEMERIES_VENUSY],
                        (double)reader[DatabaseConstants.EPHEMERIES_VENUSZ]
                        ));

                    tmp.Add(PlanetConstants.EARTH, new Vector3d(
                        (double)reader[DatabaseConstants.EPHEMERIES_EARTHX],
                        (double)reader[DatabaseConstants.EPHEMERIES_EARTHY],
                        (double)reader[DatabaseConstants.EPHEMERIES_EARTHZ]
                        ));

                    tmp.Add(PlanetConstants.MARS, new Vector3d(
                        (double)reader[DatabaseConstants.EPHEMERIES_MARSX],
                        (double)reader[DatabaseConstants.EPHEMERIES_MARSY],
                        (double)reader[DatabaseConstants.EPHEMERIES_MARSZ]
                        ));

                    tmp.Add(PlanetConstants.JUPITER, new Vector3d(
                        (double)reader[DatabaseConstants.EPHEMERIES_JUPITERX],
                        (double)reader[DatabaseConstants.EPHEMERIES_JUPITERY],
                        (double)reader[DatabaseConstants.EPHEMERIES_JUPITERZ]
                        ));

                    tmp.Add(PlanetConstants.SATURN, new Vector3d(
                        (double)reader[DatabaseConstants.EPHEMERIES_SATURNX],
                        (double)reader[DatabaseConstants.EPHEMERIES_SATURNY],
                        (double)reader[DatabaseConstants.EPHEMERIES_SATURNZ]
                        ));

                    tmp.Add(PlanetConstants.URANUS, new Vector3d(
                        (double)reader[DatabaseConstants.EPHEMERIES_URANUSX],
                        (double)reader[DatabaseConstants.EPHEMERIES_URANUSY],
                        (double)reader[DatabaseConstants.EPHEMERIES_URANUSZ]
                        ));

                    tmp.Add(PlanetConstants.NEPTUNE, new Vector3d(
                        (double)reader[DatabaseConstants.EPHEMERIES_NEPTUNEX],
                        (double)reader[DatabaseConstants.EPHEMERIES_NEPTUNEY],
                        (double)reader[DatabaseConstants.EPHEMERIES_NEPTUNEZ]
                        ));

                    retDic.Add(time, tmp);
                } catch
                {
                    Console.WriteLine("Skipping leap second " + (string)reader[DatabaseConstants.EPHEMERIES_TIMESTAMPS]);
                }
            }
            return retDic;
        }

    }
}
