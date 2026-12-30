using JexAssessment.Domain.Common;

namespace JexAssessment.Domain.Companies;

public sealed class Vacancy : Entity
{
    public Guid CompanyId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    private Vacancy() { }

    internal Vacancy(Guid companyId, string title, string? description)
    {
        CompanyId = companyId;
        Update(title, description);
        IsActive = true;
    }

    public void Update(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Vacancy title is required.");
        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
