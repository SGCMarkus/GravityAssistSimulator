using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GravityAssistSimulator.Utils
{
    public static class PyWrapper
    {
        public static bool GenerateEphemerisForDates(DateTime startDate, DateTime endDate, TimeSpan splitDiff, int deltaTime)
        {
            List<DateTime> dateList = new();
            dateList.Add(startDate);
            DateTime tmp = startDate + splitDiff;

            Console.WriteLine("Generating for: " + startDate.ToString("yyyy-MM-dd HH:mm") + " to " + endDate.ToString("yyyy-MM-dd HH:mm"));

            dateList.Add(tmp);
            while (tmp < endDate)
            {
                tmp = tmp + splitDiff;
                Console.WriteLine("Datelist added: " + tmp.ToString("yyyy-MM-dd HH:mm"));
                dateList.Add(tmp);
            }

            if (!DBWrapper.IsConnectionOpen())
                DBWrapper.OpenConnection();

            var maxThreads = Environment.ProcessorCount;

            Parallel.ForEach(dateList, new ParallelOptions { MaxDegreeOfParallelism = maxThreads }, date =>
            {
                string startDateString = date.ToString("yyyy-MM-dd");
                string endDateString = date.Add(splitDiff).ToString("yyyy-MM-dd");
                string filename = string.Format("ephemeris_{0}_{1}.list",
                                                startDateString,
                                                endDateString);

                Process python = new();
                StringBuilder args = new StringBuilder("create_ephemeris.py ");
                args.Append(startDateString).Append(" ");
                args.Append(endDateString).Append(" ");
                args.Append(filename).Append(" ");
                args.Append(deltaTime);
                python.StartInfo.FileName = "python";
                python.StartInfo.Arguments = args.ToString();
                python.StartInfo.CreateNoWindow = true;
                python.EnableRaisingEvents = true;
                python.Exited += (sender, e) =>
                {
                    if(DBWrapper.InsertDataFromFile(filename))
                    {
                        File.Delete(filename);
                    }
                    PythonConstants.PYTHON_PROCESSES.Remove((Process)sender);
                };
                PythonConstants.PYTHON_PROCESSES.Add(python);
                python.Start();
                python.WaitForExit();
            });


            return true;
        }

    }
}
