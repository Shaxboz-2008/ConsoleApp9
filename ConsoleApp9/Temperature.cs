using System;

namespace ConsoleApp9
{
    public class Temperature
    {
        private double _celsius;

        public double Celsius
        {
            get { return _celsius; }
            set { _celsius = value; }
        }

        public double Fahrenheit
        {
            get { return _celsius * 9 / 5 + 32; }
            set { _celsius = (value - 32) * 5 / 9; }
        }

        public double Kelvin
        {
            get { return _celsius + 273.15; }
            set { _celsius = value - 273.15; }
        }

        public Temperature() { _celsius = 0; }
        public Temperature(double c) { _celsius = c; }

        public Temperature(string s)
        {
            var parts = s.Split(' ');
            double val = Convert.ToDouble(parts[0]);
            if (parts[1] == "C") Celsius = val;
            if (parts[1] == "F") Fahrenheit = val;
        }

        public override string ToString()
        {
            return $"{Celsius}°C ({Fahrenheit}°F, {Kelvin}K)";
        }
    }

}
