using System.Windows;

namespace Fitness
{
    public partial class MainWindow : Window
    {
        private WorkoutManager manager = new WorkoutManager();

        public MainWindow()
        {
            InitializeComponent();
        }

        // Додати тренування
        private void AddWorkout_Click(object sender, RoutedEventArgs e)
        {
            string name = WorkoutNameBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введіть назву тренування!");
                return;
            }

            Workout workout = new Workout(name);
            manager.AddWorkout(workout);
            WorkoutList.Items.Add(workout);
            WorkoutNameBox.Clear();
        }

        // Видалити тренування
        private void RemoveWorkout_Click(object sender, RoutedEventArgs e)
        {
            if (WorkoutList.SelectedItem is Workout selectedWorkout)
            {
                manager.RemoveWorkout(selectedWorkout);
                WorkoutList.Items.Remove(selectedWorkout);
                ExerciseList.Items.Clear();
            }
            else
            {
                MessageBox.Show("Спочатку оберіть тренування!");
            }
        }

        // Додати вправу 
        private void AddExercise_Click(object sender, RoutedEventArgs e)
        {
            if (WorkoutList.SelectedItem is Workout selectedWorkout)
            {
                string name = ExerciseNameBox.Text.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Введіть назву вправи!");
                    return;
                }

                if (!int.TryParse(SetsBox.Text, out int sets) || !int.TryParse(RepsBox.Text, out int reps))
                {
                    MessageBox.Show("Підходи та повторення повинні бути числами!");
                    return;
                }

                Exercise ex = new Exercise(name, sets, reps);
                selectedWorkout.AddExercise(ex);
                ExerciseList.Items.Add(ex);

                ExerciseNameBox.Clear();
                SetsBox.Clear();
                RepsBox.Clear();
            }
            else
            {
                MessageBox.Show("Спочатку оберіть тренування!");
            }
        }

        // Видалити вправу
        private void RemoveExercise_Click(object sender, RoutedEventArgs e)
        {
            if (WorkoutList.SelectedItem is Workout selectedWorkout && ExerciseList.SelectedItem is Exercise selectedExercise)
            {
                selectedWorkout.Exercises.Remove(selectedExercise);
                ExerciseList.Items.Remove(selectedExercise);
            }
            else
            {
                MessageBox.Show("Спочатку оберіть вправу!");
            }
        }

        // Зміна вибору тренування
        private void WorkoutList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            ExerciseList.Items.Clear();

            if (WorkoutList.SelectedItem is Workout selectedWorkout)
            {
                foreach (var ex in selectedWorkout.Exercises)
                {
                    ExerciseList.Items.Add(ex);
                }
            }
        }
    }
}