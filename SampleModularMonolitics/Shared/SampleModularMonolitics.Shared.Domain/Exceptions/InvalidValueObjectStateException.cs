using System;
using System.Collections.Generic;
using System.Text;

namespace SampleModularMonolitics.Shared.Domain.Exceptions
{
    public class InvalidValueObjectStateException(string message, params string[]? parameters)
    : DomainStateException(message, parameters);
}
