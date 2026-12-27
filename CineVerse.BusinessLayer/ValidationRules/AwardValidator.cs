using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.ValidationRules
{
    public class AwardValidator : AbstractValidator<Award>
    {
        public AwardValidator()
        {
            RuleFor(x => x.AwardName).NotEmpty().WithMessage("Ödül Adı boş geçilemez!");
            RuleFor(x => x.AwardName).MinimumLength(5).WithMessage("Ödül Adı çok kısa!");
            RuleFor(x => x.AwardName).MaximumLength(50).WithMessage("Ödül Adı çok uzun!");
        }
    }
}
