using Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Validation
{
    public class OrderItemValidation: AbstractValidator<OrderItem>
    {
        public OrderItemValidation()
        { 
            RuleFor(oi => oi.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than zero.");
            RuleFor(oi => oi.UnitPrice).GreaterThan(0).WithMessage("Unit Price must be greater than zero.");
        }
    }
}
