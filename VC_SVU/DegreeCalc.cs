using SVU.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SVU
{
    public static class DegreeCalc
    {
        private struct ProgramDegree
        {
            public string Name { get; set; }
            public double HWDegree { get; set; }
            public double EXDegree { get; set; }
            public int PassDegree { get; set; }
        }
        static List<ProgramDegree> List = new(){
            new(){Name="BAIT",HWDegree=0.25,EXDegree=0.75,PassDegree=60},
            new(){Name="TIC",HWDegree=0.25,EXDegree=0.75,PassDegree=60},
            new(){Name="BACT",HWDegree=0.30,EXDegree=0.70,PassDegree=60},
            new(){Name="ITE",HWDegree=0.30,EXDegree=0.70,PassDegree=60},
            new(){Name="ENG",HWDegree=0.20,EXDegree=0.80,PassDegree=50},
            new(){Name="BSCM",HWDegree=0.25,EXDegree=0.75,PassDegree=60},
            new(){Name="BL",HWDegree=0.20,EXDegree=0.80,PassDegree=50},
            new(){Name="BTHM",HWDegree=0.25,EXDegree=0.75,PassDegree=60},
            new(){Name="EDUC",HWDegree=0.40,EXDegree=0.60,PassDegree=50},
            };
        static int Calc(string programName, double hwdegree, double exdegree)
        {
            var p = List.FirstOrDefault(pr => pr.Name == programName);
            return (int)Math.Ceiling((hwdegree * p.HWDegree) + (exdegree * p.EXDegree));
        }
        static bool IsPass(string programName, double hwdegree, double exdegree)
        {
            var p = List.FirstOrDefault(pr => pr.Name == programName);
            return (int)Math.Ceiling((hwdegree * p.HWDegree) + (exdegree * p.EXDegree)) >= p.PassDegree;
        }
    }
}
