using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System;

namespace CineVerse.BusinessLayer.ValidationRules
{
    public class DirectorValidator : AbstractValidator<Director>
    {
        public DirectorValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad boş bırakılamaz.")
                .Length(2, 50).WithMessage("Ad 2-50 karakter arasında olmalıdır.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad boş bırakılamaz.")
                .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Fotoğraf URL boş bırakılamaz.")
                .MaximumLength(500).WithMessage("Fotoğraf URL en fazla 500 karakter olabilir.")
                .Must(x => Uri.TryCreate(x, UriKind.Absolute, out var uri)
                    && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                .WithMessage("Geçerli bir fotoğraf adresi girin.");

            RuleFor(x => x.Biography)
                .NotEmpty().WithMessage("Biyografi boş bırakılamaz.")
                .MaximumLength(1000).WithMessage("Biyografi en fazla 1000 karakter olabilir.");

            RuleFor(x => x.BirthDate)
                .LessThanOrEqualTo(x => DateTime.Today)
                .When(x => x.BirthDate != null)
                .WithMessage("Doğum tarihi gelecekte olamaz.");

            RuleFor(x => x.DeathDate)
                .GreaterThan(x => x.BirthDate)
                .When(x => x.BirthDate != null && x.DeathDate != null)
                .WithMessage("Ölüm tarihi doğum tarihinden sonra olmalıdır.");
        }
    }
}