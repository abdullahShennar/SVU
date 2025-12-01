using System;
using System.Collections.Generic;
using System.Text;

namespace SVU.Models
{
    public class Course
    {
        public int Id { get; set; }

        public string Program { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string ClassNumber { get; set; } = string.Empty;
        public string Season { get; set; } = string.Empty;
        public double HWDegree { get; set; } = 0;
        public double EXDegree { get; set; } = 0;
        public double FinalDegree { get; set; } = 0;


        public Course()
        {
            
        }
        public Course(string classCode)
        {
            var l = classCode.Split("_");
            Program = l[0];
            Code = l[1];
            ClassNumber = l[2];
            Season = l[3];
        }
        public Course(string className,string classCode,string hw, string ex, string final)
        {
            Name = className;
            var l = classCode.Split("_");
            Program = l[0];
            Code = l[1];
            ClassNumber = l[2];
            Season = l[3];
            if (hw == "-") HWDegree = 0;
            else HWDegree = Convert.ToDouble(hw);
            if (ex == "-") EXDegree = 0;
            else EXDegree = Convert.ToDouble(ex);
            if (final == "-") FinalDegree = 0;
            else FinalDegree = Convert.ToDouble(final);
            FinalDegree = Math.Ceiling(FinalDegree);
        }
        public Course(IEnumerable<string> values)
        {
            var ll = values.ToList();
            Name = ll[0];
            if (!string.IsNullOrEmpty(ll[1]))
            {
                var l = ll[1].Split("_");
                Program = l[0];
                Code = l[1];
                ClassNumber = l[2];
                Season = l[3];
            }
            if (ll[2] == "-") HWDegree = 0;
            else HWDegree = Convert.ToDouble(ll[2]);
            if (ll[3] == "-") EXDegree = 0;
            else EXDegree = Convert.ToDouble(ll[3]);
            if (ll[4] == "-") FinalDegree = 0;
            else FinalDegree = Convert.ToDouble(ll[4]);
            FinalDegree = Math.Ceiling(FinalDegree);
        }
    }
}
