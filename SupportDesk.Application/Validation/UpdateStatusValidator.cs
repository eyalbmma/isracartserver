using FluentValidation;
using SupportDesk.Contracts.Requests;

namespace SupportDesk.Application.Validation;

public class UpdateStatusValidator : AbstractValidator<UpdateStatusRequest>
{
    public UpdateStatusValidator()
    {
        RuleFor(x => x.Status)
            .InclusiveBetween(0, 2).WithMessage("Status must be between 0 (Open), 1 (InProgress), or 2 (Resolved)");
    }
}