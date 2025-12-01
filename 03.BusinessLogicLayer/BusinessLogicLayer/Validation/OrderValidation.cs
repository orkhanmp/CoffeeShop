using Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Validation
{
    public class OrderValidation: AbstractValidator<Order>
    {
        public OrderValidation()
        {
            RuleFor(o => o.OrderDate).NotEmpty().WithMessage("Order date cannot be empty.");
            RuleFor(o => o.TotalAmount).GreaterThan(0).WithMessage("Total amount must be greater than zero.");
        }
    }
}
