using System;

namespace SES_HW_3.Client
{
    [Serializable]
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public DateTime DateAdded { get; set; }

        public override string ToString()
        {
            return $"{Id}|{Name}|{Species}|{Age}|{Weight}|{DateAdded:yyyy-MM-dd HH:mm:ss}";
        }

        public static Animal FromString(string data)
        {
            var parts = data.Split('|');
            if (parts.Length != 6)
                throw new ArgumentException("Неверный формат данных");

            return new Animal
            {
                Id = int.Parse(parts[0]),
                Name = parts[1],
                Species = parts[2],
                Age = int.Parse(parts[3]),
                Weight = double.Parse(parts[4]),
                DateAdded = DateTime.Parse(parts[5])
            };
        }
    }
}