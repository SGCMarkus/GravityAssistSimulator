import sys, re
from os import path
import numpy as np
import pylab as pl

import locale
VERSION = 0.1
DATE_FORMAT_PATTERN = "[1-2][0-9][0-9][0-9]-[0-1][0-9]-[0-3][0-9]"

def generatePlots(fileName):
    if(not path.exists(fileName)):
        print("File doesnt exist!")
        return
        
    conv = {
        2: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        3: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        4: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        5: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        6: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        7: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        8: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        9: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        10: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        11: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        12: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        13: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        14: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        15: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        16: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        17: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        18: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        19: lambda x: float(x.decode("UTF-8").replace(",", ".")),
        }
    data = np.genfromtxt(fileName,
                            dtype=[("planet", "U8"), ("SoG", "U8"), ("eulerX", "float64"), ("eulerY", "float64"), ("eulerZ", "float64"), ("eulerVX", "float64"), ("eulerVY", "float64"), ("eulerVZ", "float64"),
                                                                    ("RK2X", "float64"), ("RK2Y", "float64"), ("RK2Z", "float64"), ("RK2VX", "float64"), ("RK2VY", "float64"), ("RK2VZ", "float64"),
                                                                    ("RK4X", "float64"), ("RK4Y", "float64"), ("RK4Z", "float64"), ("RK4VX", "float64"), ("RK4VY", "float64"), ("RK4VZ", "float64")], comments="$", delimiter="#",
                            converters=conv, max_rows=1400000)

    closestPlanet = []
    gravInfluence = []
    eulerPos = {"X": np.array([]), "Y": np.array([]), "Z": np.array([])}
    eulerVel = {"X": np.array([]), "Y": np.array([]), "Z": np.array([])}
    rk2Pos = {"X": np.array([]), "Y": np.array([]), "Z": np.array([])}
    rk2Vel = {"X": np.array([]), "Y": np.array([]), "Z": np.array([])}
    rk4Pos = {"X": np.array([]), "Y": np.array([]), "Z": np.array([])}
    rk4Vel = {"X": np.array([]), "Y": np.array([]), "Z": np.array([])}


    for d in data:
        closestPlanet.append(d[0])
        gravInfluence.append(d[1])
        eulerPos["X"] = np.append(eulerPos["X"], d[2]); eulerPos["Y"] = np.append(eulerPos["Y"], d[3]); eulerPos["Z"] = np.append(eulerPos["Z"], d[4]);
        eulerVel["X"] = np.append(eulerVel["X"], d[5]); eulerVel["Y"] = np.append(eulerVel["Y"], d[6]); eulerVel["Z"] = np.append(eulerVel["Z"], d[6]);
        
        rk2Pos["X"] = np.append(rk2Pos["X"], d[8]); rk2Pos["Y"] = np.append(rk2Pos["Y"], d[9]); rk2Pos["Z"] = np.append(rk2Pos["Z"], d[10]);
        rk2Vel["X"] = np.append(rk2Vel["X"], d[11]); rk2Vel["Y"] = np.append(rk2Vel["Y"], d[12]); rk2Vel["Z"] = np.append(rk2Vel["Z"], d[13]);
        
        rk4Pos["X"] = np.append(rk4Pos["X"], d[14]); rk4Pos["Y"] = np.append(rk4Pos["Y"], d[15]); rk4Pos["Z"] = np.append(rk4Pos["Z"], d[16]);
        rk4Vel["X"] = np.append(rk4Vel["X"], d[17]); rk4Vel["Y"] = np.append(rk4Vel["Y"], d[18]); rk4Vel["Z"] = np.append(rk4Vel["Z"], d[19]);

    del data
    x_array = np.linspace(0, len(closestPlanet), num=len(closestPlanet))
    gravInfluence = np.array(gravInfluence)
    jupiter_gravfield_mask = np.where(gravInfluence == "jupiter")#[0]
    #print(gravInfluence)
    print(jupiter_gravfield_mask)

    pl.figure(figsize=(16,9))
    pl.plot(x_array[jupiter_gravfield_mask], eulerPos["X"][jupiter_gravfield_mask], label="Euler")
    pl.plot(x_array[jupiter_gravfield_mask], rk2Pos["X"][jupiter_gravfield_mask], label="RK2")
    pl.plot(x_array[jupiter_gravfield_mask], rk4Pos["X"][jupiter_gravfield_mask], label="RK4")
    pl.legend()
    ax = pl.gca()
    ax.get_xaxis().get_major_formatter().set_useOffset(False)
    ax.get_xaxis().get_major_formatter().set_scientific(False)
    ax.get_yaxis().get_major_formatter().set_useOffset(False)
    ax.get_yaxis().get_major_formatter().set_scientific(False)
    pl.draw()
    pl.show()

    pl.figure(figsize=(16,9))
    pl.plot(x_array[jupiter_gravfield_mask], eulerPos["Y"][jupiter_gravfield_mask], label="Euler")
    pl.plot(x_array[jupiter_gravfield_mask], rk2Pos["Y"][jupiter_gravfield_mask], label="RK2")
    pl.plot(x_array[jupiter_gravfield_mask], rk4Pos["Y"][jupiter_gravfield_mask], label="RK4")
    pl.legend()
    ax = pl.gca()
    ax.get_xaxis().get_major_formatter().set_useOffset(False)
    ax.get_xaxis().get_major_formatter().set_scientific(False)
    ax.get_yaxis().get_major_formatter().set_useOffset(False)
    ax.get_yaxis().get_major_formatter().set_scientific(False)
    pl.draw()
    pl.show()

    pl.figure(figsize=(16,9))
    pl.plot(x_array[jupiter_gravfield_mask], eulerPos["Z"][jupiter_gravfield_mask], label="Euler")
    pl.plot(x_array[jupiter_gravfield_mask], rk2Pos["Z"][jupiter_gravfield_mask], label="RK2")
    pl.plot(x_array[jupiter_gravfield_mask], rk4Pos["Z"][jupiter_gravfield_mask], label="RK4")
    pl.legend()
    ax = pl.gca()
    ax.get_xaxis().get_major_formatter().set_useOffset(False)
    ax.get_xaxis().get_major_formatter().set_scientific(False)
    ax.get_yaxis().get_major_formatter().set_useOffset(False)
    ax.get_yaxis().get_major_formatter().set_scientific(False)
    pl.draw()
    pl.show()


if __name__ == "__main__":
    assert len(sys.argv) > 1, "Arguments missing"

    #print(sys.argv)
    if(len(sys.argv) > 1):
        fileName = sys.argv[1]

    locale.setlocale(locale.LC_NUMERIC, "de_DE.UTF-8")
    generatePlots(fileName)
