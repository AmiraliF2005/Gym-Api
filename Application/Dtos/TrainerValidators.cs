using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Dtos
{
    public class TrainerValidators : AbstractValidator<TrainerDto>
    {
        public TrainerValidators() {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("نام مربی الزامی است ")
                .MaximumLength(100).WithMessage("نام نباید بیش از 100 کارکتر باشد");
            RuleFor(x => x.Phone).Matches(@"^09\d{9}$").WithMessage("شماره موبایل معتبر نیست");
            RuleFor(x => x.Specialization)
                .NotEmpty().WithMessage("تخصص الزامی است");
        }
    }
}
