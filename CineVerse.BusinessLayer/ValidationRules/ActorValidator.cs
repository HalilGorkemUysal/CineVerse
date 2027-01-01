using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.ValidationRules
{
    public class ActorValidator : AbstractValidator<Actor>
    {
        public ActorValidator()
        {
            RuleFor(x => x.ActorName)
                .NotEmpty().WithMessage("Ad boş bırakılamaz.")
                .Length(2, 50).WithMessage("Ad 2-50 karakter arasında olmalıdır.");

            RuleFor(x => x.ActorSurname)
                .NotEmpty().WithMessage("Soyad boş bırakılamaz.")
                .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir.");

            RuleFor(x => x.ActorImageUrl)
                .NotEmpty().WithMessage("Fotoğraf URL boş bırakılamaz.")
                .MaximumLength(500).WithMessage("Fotoğraf URL en fazla 500 karakter olabilir.")
                .Must(x => Uri.TryCreate(x, UriKind.Absolute, out var uri)
                    && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                .WithMessage("Geçerli bir fotoğraf adresi girin.");

            RuleFor(x => x.ActorBiography)
                .NotEmpty().WithMessage("Biyografi boş bırakılamaz.")
                .MaximumLength(1000).WithMessage("Biyografi en fazla 1000 karakter olabilir.");

            RuleFor(x => x.ActorBirthPlace)
                .NotEmpty().WithMessage("Doğum yeri boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Doğum yeri en fazla 100 karakter olabilir.");

            RuleFor(x => x.ActorNationality)
                .NotEmpty().WithMessage("Uyruk boş bırakılamaz.")
                .MaximumLength(50).WithMessage("Uyruk en fazla 50 karakter olabilir.");

            RuleFor(x => x.ActorDeathDate)
                .GreaterThan(x => x.ActorBirthDate)
                .When(x => x.ActorBirthDate != null && x.ActorDeathDate != null)
                .WithMessage("Ölüm tarihi doğum tarihinden sonra olmalıdır.");

            RuleFor(x => x.ActorBirthDate)
                .LessThanOrEqualTo(x => DateTime.Today)
                .When(x => x.ActorBirthDate != null)
                .WithMessage("Doğum tarihi gelecekte olamaz.");
        }
    }
}
