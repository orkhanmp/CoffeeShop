using Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Validation
{
    public class CustomerValidation: AbstractValidator<Customer>
    {
        public CustomerValidation() 
        { 
            RuleFor(c => c.Name).NotEmpty().WithMessage("Customer name cannot be empty.");
            RuleFor(c => c.Name).MinimumLength(2).WithMessage("Customer name must be at least 2 characters long.");
        }
    }
}
