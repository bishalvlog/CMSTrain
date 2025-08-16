namespace CMSTrain.Application.DTOs.Certification;

public class GetCertificationDetails
{
    public Guid Id { get; set; }
    
    public Guid TrainingId { get; set; }
    
    public Guid TrainingCandidateId { get; set; }
    
    public CertificationDetails CertificationDetails { get; set; }
}

public class CertificationDetails
{
    public string Training { get; set; }
    
    public string Candidate { get; set; }
    
    public string Date { get; set; }
}