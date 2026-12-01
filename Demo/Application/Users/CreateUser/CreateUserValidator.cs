namespace Demo.Application.Users.CreateUser;

using FluentValidation;

public sealed class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    private readonly CreateUserRepository repository;
    private readonly TimeProvider time;

    public CreateUserValidator(CreateUserRepository repository, TimeProvider time)
    {
        this.repository = repository;
        this.time = time;

        RuleFor(request => request.Username)
            .NotEmpty().WithMessage("Required")
            .MinimumLength(3).WithMessage("Username must be between 3 and 45 characters.")
            .MaximumLength(45).WithMessage("Username must be between 3 and 45 characters.")
            .MustAsync(UsernameIsAvailable)
            .WithMessage("Username already taken");
        RuleFor(request => request.Email)
            .NotEmpty().WithMessage("Required")
            .EmailAddress().WithMessage("Must be a valid email address.");
        RuleFor(request => request.Password)
            .NotEmpty().WithMessage("Required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.");
        RuleFor(request => request.FirstName).NotEmpty().WithMessage("Required");
        RuleFor(request => request.LastName).NotEmpty().WithMessage("Required");
        RuleFor(request => request.Role).NotEmpty().WithMessage("Required");
        RuleFor(request => request.DateOfBirth)
            .Must(dateOfBirth => dateOfBirth is null || GetAge(dateOfBirth.Value) >= 18)
            .WithMessage("Must be over 18 years old");
    }

    public async Task Validate(CreateUserRequest command, CancellationToken ct = default)
    {
        var validationResult = await ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
    }

    private async Task<bool> UsernameIsAvailable(string username, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return true;
        }

        return !await repository.ExistsUsername(username.Trim(), ct);
    }

    private int GetAge(DateTime birthDate)
    {
        var today = time.GetUtcNow().UtcDateTime;
        var age = today.Year - birthDate.Year;

        if (birthDate.AddYears(age) > today)
        {
            age--;
        }

        return age;
    }
}
