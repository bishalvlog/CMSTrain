namespace CMSTrain.Application.DTOs.ClassTrainers;

public class AssignTrainersDto
{
    public Guid ClassId { get; set; }

    public List<Guid> TrainerIds { get; set; }
}
