using SampleModularMonolitics.Shared.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SampleModularMonolitics.UnitTest
{
    public class EntityEqualityTests
    {
        private sealed class A : Entity { }
        private sealed class B : Entity { }

        [Fact] public void New_entities_are_not_equal() => Assert.NotEqual(new A(), new A());

        [Fact] public void Different_types_are_not_equal() => Assert.False(new A().Equals(new B()));

        [Fact] public void Same_instance_is_equal() { var a = new A(); Assert.Equal(a, a); }

        [Fact] public void Hash_is_stable() { var a = new A(); Assert.Equal(a.GetHashCode(), a.GetHashCode()); }
    }
}
