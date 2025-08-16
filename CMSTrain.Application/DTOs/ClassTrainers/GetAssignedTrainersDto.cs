namespace CMSTrain.Application.DTOs.ClassTrainers;

public class GetAssignedTrainersDto : GetTrainersDto
{
    public string AssignedDate { get; set; }

    public string AssignedBy { get; set; }
}
