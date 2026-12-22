using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CareerPilot.Application.Common.Validation;

public static class ValidationHelper
{
    public static async Task ValidateOrThrowAsync<T>(
        IServiceProvider serviceProvider,
        T instance,
        CancellationToken cancellationToken = default)
    {
        var validator = serviceProvider.GetService<IValidator<T>>();
        if (validator is null)
        {
            return;
        }

        var result = await validator.ValidateAsync(instance, cancellationToken);
        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            throw new AppValidationException(errors);
        }
    }
}