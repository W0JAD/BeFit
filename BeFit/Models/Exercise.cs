using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Exercise
    {
        [Display(Name = "IDENTYFIKATOR")]
        public int Id { get; set; }
        [Display(Name="WAGA")]
        public int Weight { get; set; }
        [Display(Name = "LICZBA SERII")]
        public int NumOfSeries { get; set; }
        [Display(Name = "LICZBA POWTÓRZEŃ")]
        public int NumOfReps { get; set; }
        [Display(Name = "ĆWICZENIE")]
        public int ExerciseTypeId { get; set; }
        [Display(Name = "TYP ĆWICZENIA")]
        public virtual ExerciseType? ExerciseType { get; set; }
        [Display(Name = "CZAS SESJI")]
        public int SessionId { get; set; }
        public virtual Session? Session { get; set; }

    }
}
