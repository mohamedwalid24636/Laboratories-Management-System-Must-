using Application.DTOs.Lab;
using FluentValidation;

namespace Application.Validators
{
    public class LabCreateDtoValidator : AbstractValidator<LabCreateDto>
    {
        private static bool IsValidImageUrl(string url)
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out var absoluteUri))
                return absoluteUri.Scheme == Uri.UriSchemeHttp || absoluteUri.Scheme == Uri.UriSchemeHttps;

            return Uri.TryCreate(url, UriKind.Relative, out _) &&
                   url.StartsWith("/images/", StringComparison.OrdinalIgnoreCase);
        }

        public LabCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Lab name is required.")
                .MaximumLength(200).WithMessage("Lab name must not exceed 200 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");

            RuleFor(x => x.Capacity)
                .GreaterThan(0).WithMessage("Capacity must be greater than 0.");

            RuleFor(x => x.BuildingId)
                .GreaterThan(0).WithMessage("BuildingId must be greater than 0.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("CategoryId must be greater than 0.");

            RuleFor(x => x.DevicesCount)
                .GreaterThanOrEqualTo(0).WithMessage("DevicesCount must be greater than or equal to 0.");

            RuleForEach(x => x.FacilityIds)
                .GreaterThan(0).WithMessage("Each FacilityId must be greater than 0.");

            RuleForEach(x => x.SoftwareIds)
                .GreaterThan(0).WithMessage("Each SoftwareId must be greater than 0.");

            RuleForEach(x => x.HardwareIds)
                .GreaterThan(0).WithMessage("Each HardwareId must be greater than 0.");

            RuleForEach(x => x.EquipmentIds)
                .GreaterThan(0).WithMessage("Each EquipmentId must be greater than 0.");

            RuleForEach(x => x.ImageUrls)
                .NotEmpty().WithMessage("Image URL cannot be empty.")
                .Must(IsValidImageUrl)
                .WithMessage("Each image URL must be a valid absolute URL or an app image path starting with /images/.");

            RuleForEach(x => x.Facilities)
                .SetValidator(new LabFacilityInputDtoValidator());

            RuleForEach(x => x.Softwares)
                .SetValidator(new LabSoftwareInputDtoValidator());

            RuleForEach(x => x.Hardwares)
                .SetValidator(new LabHardwareInputDtoValidator());

            RuleForEach(x => x.Equipments)
                .SetValidator(new LabEquipmentInputDtoValidator());
        }
    }

    public class LabUpdateDtoValidator : AbstractValidator<LabUpdateDto>
    {
        public LabUpdateDtoValidator()
        {
            Include(new LabCreateDtoValidator());
        }
    }

    public class LabSoftwareInputDtoValidator : AbstractValidator<LabSoftwareInputDto>
    {
        public LabSoftwareInputDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Software name is required.")
                .MaximumLength(200).WithMessage("Software name must not exceed 200 characters.");
        }
    }

    public class LabHardwareInputDtoValidator : AbstractValidator<LabHardwareInputDto>
    {
        public LabHardwareInputDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Hardware name is required.")
                .MaximumLength(200).WithMessage("Hardware name must not exceed 200 characters.");

            RuleFor(x => x.Count)
                .GreaterThan(0).WithMessage("Hardware count must be greater than 0.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Hardware status is invalid.");
        }
    }

    public class LabFacilityInputDtoValidator : AbstractValidator<LabFacilityInputDto>
    {
        public LabFacilityInputDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Facility name is required.")
                .MaximumLength(200).WithMessage("Facility name must not exceed 200 characters.");
        }
    }

    public class LabEquipmentInputDtoValidator : AbstractValidator<LabEquipmentInputDto>
    {
        public LabEquipmentInputDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Equipment name is required.")
                .MaximumLength(200).WithMessage("Equipment name must not exceed 200 characters.");
        }
    }
}