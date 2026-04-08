using System.Collections.Generic;

namespace Fitness
{
    public class WorkoutManager
    {
        private List<Workout> workouts = new List<Workout>();

        public void AddWorkout(Workout workout)
        {
            workouts.Add(workout);
        }

        public List<Workout> GetWorkouts()
        {
            return workouts;
        }

        public void RemoveWorkout(Workout workout)
        {
            workouts.Remove(workout);
        }
    }
}