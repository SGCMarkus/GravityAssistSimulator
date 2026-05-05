import sys, re
from os import path
import numpy as np
from astropy import coordinates as coord
from astropy.coordinates import solar_system_ephemeris
from astropy.coordinates import get_body
from sunpy.coordinates import HeliocentricInertial

VERSION = 0.1
DATE_FORMAT_PATTERN = "[1-2][0-9][0-9][0-9]-[0-1][0-9]-[0-3][0-9]"

def getX(obj):
    return obj.distance.value * np.cos(obj.lat) * np.cos(obj.lon)

def getY(obj):
    return obj.distance.value * np.cos(obj.lat) * np.sin(obj.lon)

def getZ(obj):
    return obj.distance.value * np.sin(obj.lat)

def printHelp(name):
    print("Python ephemeris calculator v{}".format(VERSION))
    print("Usage: {} START_DATE END_DATE FILE [DELTA_T]".format(name))
    print("   or: {} [OPTIONS]".format(name))
    print("")
    print("Arguments: ")
    print("-a, --accuracy      followed by DELTA_T in seconds, default is 1 min")
    print("-e, --end           followed by END_DATE")
    print("-f, --file          followed by FILE")
    print("-h, --help          print this help")
    print("-s, --start         followed by START_DATE")
    print("")
    exit(0)

def generateEphemeris(start_date, end_date, out_file, deltaT):
    from astropy.time import Time, TimeDelta
    start_date = Time(start_date)
    end_date = Time(end_date)

    if(start_date > end_date):
        # if the start date is later than the end date, exchange them
        c = end_date
        end_date = start_date
        start_date = c
    
    dt = TimeDelta(deltaT, format="sec")

    print("Generating times...")
    times = []
    times.append(start_date)
    index = 0
    while times[index] < end_date:
        times.append(times[index] + dt)
        index += 1

    times = times[0:-1]
    if(path.exists(out_file)):
        file = open(out_file, "a")
    else:
        file = open(out_file, "w")

    solar_system_ephemeris.set('de430')
    
    buffer = []
    for t in times:
        sun = get_body('sun', t).transform_to(HeliocentricInertial())
        mercury = get_body('mercury', t).transform_to(HeliocentricInertial())
        venus = get_body('venus', t).transform_to(HeliocentricInertial())
        earth = get_body('earth', t).transform_to(HeliocentricInertial())
        mars = get_body('mars', t).transform_to(HeliocentricInertial())
        jupiter = get_body('jupiter', t).transform_to(HeliocentricInertial())
        saturn = get_body('saturn', t).transform_to(HeliocentricInertial())
        uranus = get_body('uranus', t).transform_to(HeliocentricInertial())
        neptune = get_body('neptune', t).transform_to(HeliocentricInertial())

        outStr = f"{t}#{getX(sun)}#{getY(sun)}#{getZ(sun)}#{getX(mercury)}#{getY(mercury)}#{getZ(mercury)}#{getX(venus)}#{getY(venus)}#{getZ(venus)}\
#{getX(earth)}#{getY(earth)}#{getZ(earth)}#{getX(mars)}#{getY(mars)}#{getZ(mars)}#{getX(jupiter)}#{getY(jupiter)}#{getZ(jupiter)}\
#{getX(saturn)}#{getY(saturn)}#{getZ(saturn)}#{getX(uranus)}#{getY(uranus)}#{getZ(uranus)}#{getX(neptune)}#{getY(neptune)}#{getZ(neptune)}\n"
        buffer.append(outStr)

        if(len(buffer) > 100):
            file.writelines(buffer)
            buffer.clear()

    if(len(buffer) > 0):
        file.writelines(buffer)
    file.close()
    buffer.clear()


if __name__ == "__main__":
    assert len(sys.argv) > 1, "Arguments missing, check help -h"

    start_date = ""
    end_date = ""
    out_file = ""
    deltaT = 60

    if(len(sys.argv) == 4 or len(sys.argv) == 5):
        try:
            new_start_date = sys.argv[1]
            assert re.match(DATE_FORMAT_PATTERN, new_start_date)
            print("Using {} as start date".format(new_start_date))
            start_date = new_start_date
        except:
            print("Error, invalid start date format")

        try:
            new_end_date = sys.argv[2]
            assert re.match(DATE_FORMAT_PATTERN, new_end_date)
            print("Using {} as end date".format(new_end_date))
            end_date = new_end_date
        except:
            print("Error, invalid end date format")
        
        if(len(sys.argv) == 5):
            try:
                new_deltaT = int(sys.argv[4])
                print("Using a deltaT of {} s".format(new_deltaT))
                deltaT = new_deltaT
            except:
                print("Error, can't convert accuracy argument")

        out_file = sys.argv[3]
        print("Saving to {}".format(out_file))
    else:
        for i in range(1, len(sys.argv[1:])+1):
            arg = sys.argv[i]
            if(arg == "-h" or arg == "--help"): printHelp(sys.argv[0])

            if(arg == "-a" or arg == "--accuracy"):
                try:
                    new_deltaT = int(sys.argv[i+1])
                    print("Using a deltaT of {} s".format(new_deltaT))
                    deltaT = new_deltaT
                except:
                    print("Error, can't convert accuracy argument")
                i += 1
                continue

            if(arg == "-e" or arg == "--end"):
                try:
                    new_end_date = sys.argv[i+1]
                    assert re.match(DATE_FORMAT_PATTERN, new_end_date)
                    print("Using {} as end date".format(new_end_date))
                    end_date = new_end_date
                except:
                    print("Error, invalid end date format")
                i += 1
                continue

            if(arg == "-s" or arg == "--start"):
                try:
                    new_start_date = sys.argv[i+1]
                    assert re.match(DATE_FORMAT_PATTERN, new_start_date)
                    print("Using {} as start date".format(new_start_date))
                    start_date = new_start_date
                except:
                    print("Error, invalid start date format")
                i += 1
                continue

            if(arg == "-s" or arg == "--start"):
                try:
                    new_start_date = sys.argv[i+1]
                    assert re.match(DATE_FORMAT_PATTERN, new_start_date)
                    print("Using {} as start date".format(new_start_date))
                    start_date = new_start_date
                except:
                    print("Error, invalid start date format")
                i += 1
                continue

            if(arg == "-f" or arg == "--file"):
                new_file = sys.argv[i+1]
                out_file = new_file
                print("Using {} as output file".format(out_file))
                i += 1
                continue

    assert start_date != "", "Start date missing!"
    assert end_date != "", "End date missing!"
    assert out_file != "", "Output file missing!"

    generateEphemeris(start_date, end_date, out_file, deltaT)
