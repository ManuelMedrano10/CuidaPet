namespace CuidapetApp.Data.Entities.Dtos
{
    public class TutorFilterDto
    {
        public string? Texto { get; set; }

        public bool HasFilters => !string.IsNullOrWhiteSpace(Texto);
    }
}
