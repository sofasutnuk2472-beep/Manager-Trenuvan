using System.Collections.Generic;

namespace Fitness
{
    public class Workout
    {
        public string Name { get; set; }

        public List<Exercise> Exercises { get; set; }

        public Workout(string name)
        {
            Name = name;
            Exercises = new List<Exercise>();
        }

        public void AddExercise(Exercise exercise)
        {
            Exercises.Add(exercise);
        }

        public override string ToString()
        {
            return Name;
        }
    }
}