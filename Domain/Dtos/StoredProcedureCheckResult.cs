using Domain.Enums;

namespace Domain.Dtos;

public class StoredProcedureCheckResult
{
    public StoredProcedures Id { get; set; }  // Enum ile eşleşiyor
    public string ProcedureName { get; set; } // SQL’deki ProcedureName sütunu
    public bool IsExist { get; set; }         // SQL’deki IsExist sütunu
}
