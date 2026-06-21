using System;
using Xunit;

namespace Feralnex.Sharp.Tests
{
    public class ValueTests
    {
        private Random _random;

        public ValueTests()
            => _random = new Random();

        [Fact]
        public void Initialization_WhenUsedDefaultConstructor_ShouldSetHasSomeToFalse()
        {
            // Arrange and Act
            Value<int> value = new Value<int>();

            // Assert
            Assert.False(value.HasSome);
        }
        [Fact]
        public void Initialization_WhenProvidedValue_ShouldSetHasSomeToTrue()
        {
            // Arrange
            int target = sizeof(ushort);

            // Act
            Value<int> value = new Value<int>(target);

            // Assert
            Assert.True(value.HasSome);
        }
        [Fact]
        public void Create_ShouldReturnOptionWithHasSomeSetToFalse()
        {
            // Arrange and Act
            Option<int> option = Option<int>.Create();

            // Assert
            Assert.IsType<Value<int>>(option);
            Assert.False(option.HasSome);
        }
        [Fact]
        public void Target_WhenValueHasSome_ShouldReturnTargetValue()
        {
            // Arrange
            int target = sizeof(ushort);
            Value<int> value = new Value<int>(target);

            // Act
            int? actual = value.Target;

            // Assert
            Assert.Equal(target, actual);
        }
        [Fact]
        public void IfSomeInvokedWithActionAcceptingTarget_WhenValueHasSome_ShouldInvokeProvidedActionPassingTargetAndReturnTrue()
        {
            // Arrange
            bool onSomeInvoked = default;
            int target = sizeof(ushort);
            Value<int> value = new Value<int>(target);
            void onSome(int someTarget)
            {
                // Assert
                Assert.Equal(target, someTarget);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = value.IfSome(onSome);

            // Assert
            Assert.True(matched);
            Assert.True(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithActionAcceptingTarget_WhenValueDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            bool onSomeInvoked = default;
            Value<int> value = new Value<int>();
            void onSome(int someTarget) => onSomeInvoked = true;

            // Act
            bool matched = value.IfSome(onSome);

            // Assert
            Assert.False(matched);
            Assert.False(onSomeInvoked);
        }
        [Fact]
        public void Target_WhenValueDoesNotHaveSome_ShouldReturnDefault()
        {
            // Arrange
            Value<int> value = new Value<int>();

            // Act
            int? actual = value.Target;

            // Assert
            Assert.False(value.HasSome);
            Assert.Equal(default(int), actual);
        }
        [Fact]
        public void Count_WhenValueHasSome_ShouldReturnOne()
        {
            // Arrange
            Value<int> value = new Value<int>(sizeof(ushort));

            // Act
            int count = value.Count;

            // Assert
            Assert.Equal(1, count);
        }
        [Fact]
        public void Count_WhenValueDoesNotHaveSome_ShouldReturnZero()
        {
            // Arrange
            Value<int> value = new Value<int>();

            // Act
            int count = value.Count;

            // Assert
            Assert.Equal(0, count);
        }
        [Fact]
        public void TryGet_WhenValueHasSome_ShouldReturnTrueAndAssignOutput()
        {
            // Arrange
            int target = sizeof(uint);
            Value<int> value = new Value<int>(target);

            // Act
            bool success = value.TryGet(out int output);

            // Assert
            Assert.True(success);
            Assert.Equal(target, output);
        }
        [Fact]
        public void TryGet_WhenValueDoesNotHaveSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            Value<int> value = new Value<int>();

            // Act
            bool success = value.TryGet(out int output);

            // Assert
            Assert.False(success);
            Assert.Equal(default, output);
        }
        [Fact]
        public void Clear_WhenValueHasSome_ShouldResetReference()
        {
            // Arrange
            int target = sizeof(uint);
            Value<int> value = new Value<int>(target);
            bool hasSomeBeforeClear = value.HasSome;
            int countBeforeClear = value.Count;

            // Act
            value.Clear();

            // Assert
            Assert.NotEqual(hasSomeBeforeClear, value.HasSome);
            Assert.NotEqual(countBeforeClear, value.Count);
        }
        [Fact]
        public void Clear_WhenValueDoesNotHaveSome_ShouldDoNothing()
        {
            // Arrange
            Value<int> value = new Value<int>();
            bool hasSomeBeforeClear = value.HasSome;
            int countBeforeClear = value.Count;

            // Act
            value.Clear();

            // Assert
            Assert.Equal(hasSomeBeforeClear, value.HasSome);
            Assert.Equal(countBeforeClear, value.Count);
        }
        [Fact]
        public void Set_WhenValueHasSome_ShouldOverwriteTargetValue()
        {
            // Arrange
            int target = sizeof(ushort);
            int newTarget = sizeof(uint);
            Value<int> value = new Value<int>(target);

            // Act
            value.Set(newTarget);

            // Assert
            Assert.True(value.HasSome);
            Assert.Equal(newTarget, value.Target);
        }
        [Fact]
        public void TrySet_WhenProvidedValidValue_ShouldReturnTrueAndSetHasSomeToTrue()
        {
            // Arrange
            Value<int> value = new Value<int>();

            // Act
            bool result = value.TrySet(sizeof(ushort));

            // Assert
            Assert.True(result);
            Assert.True(value.HasSome);
        }
        [Fact]
        public void Set_WhenValueDoesNotHaveSome_ShouldSetTargetToProvidedValueAndSetHasSomeToTrue()
        {
            // Arrange
            int target = sizeof(ushort);
            Value<int> value = new Value<int>();

            // Act
            value.Set(target);

            // Assert
            Assert.True(value.HasSome);
            Assert.Equal(target, value.Target);
        }
        [Fact]
        public void IfNoneInvokedWithAction_WhenValueDoesNotHaveSome_ShouldInvokeProvidedActionAndReturnTrue()
        {
            // Arrange
            bool onNoneInvoked = default;
            Value<int> value = new Value<int>();
            void onNone() => onNoneInvoked = true;

            // Act
            bool matched = value.IfNone(onNone);

            // Assert
            Assert.True(matched);
            Assert.True(onNoneInvoked);
        }
        [Fact]
        public void IfNoneInvokedWithAction_WhenValueHasSome_ShouldReturnFalse()
        {
            // Arrange
            bool onNoneInvoked = default;
            int target = sizeof(ushort);
            Value<int> value = new Value<int>(target);
            void onNone() => onNoneInvoked = true;

            // Act
            bool matched = value.IfNone(onNone);

            // Assert
            Assert.False(matched);
            Assert.False(onNoneInvoked);
        }
        [Fact]
        public void IfNoneInvokedWithInputAndActionAcceptingInput_WhenValueDoesNotHaveSome_ShouldInvokeProvidedActionPassingInputAndReturnTrue()
        {
            // Arrange
            bool onNoneInvoked = default;
            int input = sizeof(uint);
            Value<int> value = new Value<int>();
            void onNone(int noneInput)
            {
                // Assert
                Assert.Equal(input, noneInput);

                onNoneInvoked = true;
            }
            ;

            // Act
            bool matched = value.IfNone(onNone, input);

            // Assert
            Assert.True(matched);
            Assert.True(onNoneInvoked);
        }
        [Fact]
        public void IfNoneInvokedWithInputAndActionAcceptingInput_WhenValueHasSome_ShouldReturnFalse()
        {
            // Arrange
            bool onNoneInvoked = default;
            int target = sizeof(ushort);
            int input = sizeof(uint);
            Value<int> value = new Value<int>(target);
            void onNone(int noneInput)
            {
                // Assert
                Assert.Equal(input, noneInput);

                onNoneInvoked = true;
            }
            ;

            // Act
            bool matched = value.IfNone(onNone, input);

            // Assert
            Assert.False(matched);
            Assert.False(onNoneInvoked);
        }
        [Fact]
        public void IfNoneInvokedWithFuncAndOutput_WhenValueDoesNotHaveSome_ShouldInvokeFuncAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Value<int> value = new Value<int>();
            string expectedOutput = "expectedOutput";
            string onNone() => expectedOutput;

            // Act
            bool result = value.IfNone(onNone, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(expectedOutput, output);
        }
        [Fact]
        public void IfNoneInvokedWithFuncAndOutput_WhenValueHasSome_ShouldReturnFalse()
        {
            // Arrange
            Value<int> value = new Value<int>(sizeof(ushort));
            string onNone() => "expectedOutput";

            // Act
            bool result = value.IfNone(onNone, out string output);

            // Assert
            Assert.False(result);
            Assert.Equal(default, output);
        }
        [Fact]
        public void IfNoneInvokedWithInputAndFuncAndOutput_WhenValueDoesNotHaveSome_ShouldInvokeFuncWithInputAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Value<int> value = new Value<int>();
            int input = _random.Next();
            string expectedOutput = $"{"expectedOutput"}: " + "{0}";
            string onNone(int val) => string.Format(expectedOutput, val);

            // Act
            bool result = value.IfNone(onNone, input, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(string.Format(expectedOutput, input), output);
        }
        [Fact]
        public void IfNoneInvokedWithInputAndFuncAndOutput_WhenValueHasSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            Value<int> value = new Value<int>(sizeof(ushort));
            int input = _random.Next();
            string onNone(int val) => $"{"expectedOutput"}: " + "{0}";

            // Act
            bool result = value.IfNone(onNone, input, out string output);

            // Assert
            Assert.False(result);
            Assert.Equal(default, output);
        }
        [Fact]
        public void IfSomeInvokedWithAction_WhenValueHasSome_ShouldInvokeProvidedActionAndReturnTrue()
        {
            // Arrange
            bool onSomeInvoked = default;
            int target = sizeof(ushort);
            Value<int> value = new Value<int>(target);
            void onSome() => onSomeInvoked = true;

            // Act
            bool matched = value.IfSome(onSome);

            // Assert
            Assert.True(matched);
            Assert.True(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithAction_WhenValueDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            bool onSomeInvoked = default;
            Value<int> value = new Value<int>();
            void onSome() => onSomeInvoked = true;

            // Act
            bool matched = value.IfSome(onSome);

            // Assert
            Assert.False(matched);
            Assert.False(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingInput_WhenValueHasSome_ShouldInvokeProvidedActionPassingInputAndReturnTrue()
        {
            // Arrange
            bool onSomeInvoked = default;
            int target = sizeof(ushort);
            int input = sizeof(uint);
            Value<int> value = new Value<int>(target);
            void onSome(int someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = value.IfSome(onSome, input);

            // Assert
            Assert.True(matched);
            Assert.True(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingInput_WhenValueDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            bool onSomeInvoked = default;
            int input = sizeof(uint);
            Value<int> value = new Value<int>();
            void onSome(int someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = value.IfSome(onSome, input);

            // Assert
            Assert.False(matched);
            Assert.False(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingTargetAndInput_WhenValueHasSome_ShouldInvokeProvidedActionPassingTargetAndInputAndReturnTrue()
        {
            // Arrange
            bool onSomeInvoked = default;
            int target = sizeof(ushort);
            int input = sizeof(uint);
            Value<int> value = new Value<int>(target);
            void onSome(int someTarget, int someInput)
            {
                // Assert
                Assert.Equal(target, someTarget);
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = value.IfSome(onSome, input);

            // Assert
            Assert.True(matched);
            Assert.True(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingTargetAndInput_WhenValueDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            bool onSomeInvoked = default;
            int input = sizeof(uint);
            Value<int> value = new Value<int>();
            void onSome(int someTarget, int someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = value.IfSome(onSome, input);

            // Assert
            Assert.False(matched);
            Assert.False(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithFuncAndOutput_WhenValueHasSome_ShouldInvokeFuncAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Value<int> value = new Value<int>(sizeof(ushort));
            string expectedOutput = "expectedOutput";
            string onSome() => expectedOutput;

            // Act
            bool result = value.IfSome(onSome, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(expectedOutput, output);
        }
        [Fact]
        public void IfSomeInvokedWithFuncAndOutput_WhenValueDoesNotHaveSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            Value<int> value = new Value<int>();
            string onSome() => "expectedOutput";

            // Act
            bool result = value.IfSome(onSome, out string output);

            // Assert
            Assert.False(result);
            Assert.Equal(default, output);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndFuncAndOutput_WhenValueHasSome_ShouldInvokeFuncWithInputAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Value<int> value = new Value<int>(sizeof(ushort));
            int input = _random.Next();
            string expectedOutput = $"{"expectedOutput"}: " + "{0}";
            string onSome(int val) => string.Format(expectedOutput, val);

            // Act
            bool result = value.IfSome(onSome, input, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(string.Format(expectedOutput, input), output);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndFuncAndOutput_WhenValueDoesNotHaveSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            Value<int> value = new Value<int>();
            int input = _random.Next();
            string onSome(int val) => $"{"expectedOutput"}: " + "{0}";

            // Act
            bool result = value.IfSome(onSome, input, out string output);

            // Assert
            Assert.False(result);
            Assert.Equal(default, output);
        }
        [Fact]
        public void MatchInvokedWithActions_WhenValueHasSome_ShouldInvokeSomeAction()
        {
            // Arrange
            Value<int> value = new Value<int>(sizeof(ushort));
            bool someInvoked = false;
            bool noneInvoked = false;
            void onSome() => someInvoked = true;
            void onNone() => noneInvoked = true;

            // Act
            value.Match(onSome, onNone);

            // Assert
            Assert.True(someInvoked);
            Assert.False(noneInvoked);
        }
        [Fact]
        public void MatchInvokedWithActions_WhenValueDoesNotHaveSome_ShouldInvokeNoneAction()
        {
            // Arrange
            Value<int> value = new Value<int>();
            bool someInvoked = false;
            bool noneInvoked = false;
            void onSome() => someInvoked = true;
            void onNone() => noneInvoked = true;

            // Act
            value.Match(onSome, onNone);

            // Assert
            Assert.False(someInvoked);
            Assert.True(noneInvoked);
        }
        [Fact]
        public void MatchInvokedWithInputAndActions_WhenValueHasSome_ShouldInvokeSomeActionWithInput()
        {
            // Arrange
            Value<int> value = new Value<int>(sizeof(ushort));
            int input = _random.Next();
            bool someInvoked = false;
            bool noneInvoked = false;
            void onSome(int val)
            {
                Assert.Equal(input, val);
                someInvoked = true;
            }
            void onNone(int val)
            {
                Assert.Equal(input, val);
                noneInvoked = true;
            }

            // Act
            value.Match(onSome, onNone, input);

            // Assert
            Assert.True(someInvoked);
            Assert.False(noneInvoked);
        }
        [Fact]
        public void MatchInvokedWithInputAndActions_WhenValueDoesNotHaveSome_ShouldInvokeNoneActionWithInput()
        {
            // Arrange
            Value<int> value = new Value<int>();
            int input = _random.Next();
            bool someInvoked = false;
            bool noneInvoked = false;
            void onSome(int val)
            {
                Assert.Equal(input, val);
                someInvoked = true;
            }
            void onNone(int val)
            {
                Assert.Equal(input, val);
                noneInvoked = true;
            }

            // Act
            value.Match(onSome, onNone, input);

            // Assert
            Assert.False(someInvoked);
            Assert.True(noneInvoked);
        }
        [Fact]
        public void MatchInvokedWithActionAcceptingTargetAndAction_WhenValueHasSome_ShouldInvokeProvidedActionPassingTarget()
        {
            // Arrange
            bool onSomeInvoked = default;
            bool onNoneInvoked = default;
            int target = sizeof(ushort);
            Value<int> value = new Value<int>(target);
            void onSome(int someTarget)
            {
                // Assert
                Assert.Equal(target, someTarget);

                onSomeInvoked = true;
            }
            ;
            void onNone() => onNoneInvoked = true;

            // Act
            value.Match(onSome, onNone);

            // Assert
            Assert.True(onSomeInvoked);
            Assert.False(onNoneInvoked);
        }
        [Fact]
        public void MatchInvokedWithActionAcceptingTargetAndAction_WhenValueDoesNotHaveSome_ShouldInvokeProvidedAction()
        {
            // Arrange
            bool onSomeInvoked = default;
            bool onNoneInvoked = default;
            Value<int> value = new Value<int>();
            void onSome(int someTarget) => onSomeInvoked = true;
            void onNone() => onNoneInvoked = true;

            // Act
            value.Match(onSome, onNone);

            // Assert
            Assert.False(onSomeInvoked);
            Assert.True(onNoneInvoked);
        }
        [Fact]
        public void MatchInvokedWithInputAndWithActionAcceptingTargetAndInputAndActionAcceptingInput_WhenValueHasSome_ShouldInvokeProvidedActionPassingTargetAndInput()
        {
            // Arrange
            bool onSomeInvoked = default;
            bool onNoneInvoked = default;
            int target = sizeof(ushort);
            int input = sizeof(uint);
            Value<int> value = new Value<int>(target);
            void onSome(int someTarget, int someInput)
            {
                // Assert
                Assert.Equal(target, someTarget);
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;
            void onNone(int someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onNoneInvoked = true;
            }
            ;

            // Act
            value.Match(onSome, onNone, input);

            // Assert
            Assert.True(onSomeInvoked);
            Assert.False(onNoneInvoked);
        }
        [Fact]
        public void MatchInvokedWithInputAndActionAcceptingTargetAndInputAndActionAcceptingInput_WhenValueDoesNotHaveSome_ShouldInvokeProvidedActionPassingInput()
        {
            // Arrange
            bool onSomeInvoked = default;
            bool onNoneInvoked = default;
            int input = sizeof(uint);
            Value<int> value = new Value<int>();
            void onSome(int someTarget, int someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;
            void onNone(int someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onNoneInvoked = true;
            }
            ;

            // Act
            value.Match(onSome, onNone, input);

            // Assert
            Assert.False(onSomeInvoked);
            Assert.True(onNoneInvoked);
        }
        [Fact]
        public void MatchInvokedWithFuncs_WhenValueHasSome_ShouldInvokeSomeFuncAndReturnValue()
        {
            // Arrange
            Value<int> value = new Value<int>(sizeof(ushort));
            string expectedSomeOutput = nameof(expectedSomeOutput);
            string expectedNoneOutput = nameof(expectedNoneOutput);
            string onSome() => expectedSomeOutput;
            string onNone() => expectedNoneOutput;

            // Act
            string result = value.Match(onSome, onNone);

            // Assert
            Assert.Equal(expectedSomeOutput, result);
        }
        [Fact]
        public void MatchInvokedWithFuncs_WhenValueDoesNotHaveSome_ShouldInvokeNoneFuncAndReturnValue()
        {
            // Arrange
            Value<int> value = new Value<int>();
            string expectedSomeOutput = nameof(expectedSomeOutput);
            string expectedNoneOutput = nameof(expectedNoneOutput);
            string onSome() => expectedSomeOutput;
            string onNone() => expectedNoneOutput;

            // Act
            string result = value.Match(onSome, onNone);

            // Assert
            Assert.Equal(expectedNoneOutput, result);
        }
        [Fact]
        public void MatchInvokedWithInputAndFuncs_WhenValueHasSome_ShouldInvokeSomeFuncWithInputAndReturnValue()
        {
            // Arrange
            Value<int> value = new Value<int>(sizeof(ushort));
            int input = _random.Next();
            string expectedSomeOutput = $"{nameof(expectedSomeOutput)}: " + "{0}";
            string expectedNoneOutput = $"{nameof(expectedNoneOutput)}: " + "{0}";
            string onSome(int val) => string.Format(expectedSomeOutput, val);
            string onNone(int val) => string.Format(expectedNoneOutput, val);

            // Act
            string result = value.Match(onSome, onNone, input);

            // Assert
            Assert.Equal(string.Format(expectedSomeOutput, input), result);
        }
        [Fact]
        public void MatchInvokedWithInputAndFuncs_WhenValueDoesNotHaveSome_ShouldInvokeNoneFuncWithInputAndReturnValue()
        {
            // Arrange
            Value<int> value = new Value<int>();
            int input = _random.Next();
            string expectedSomeOutput = $"{nameof(expectedSomeOutput)}: " + "{0}";
            string expectedNoneOutput = $"{nameof(expectedNoneOutput)}: " + "{0}";
            string onSome(int val) => string.Format(expectedSomeOutput, val);
            string onNone(int val) => string.Format(expectedNoneOutput, val);

            // Act
            string result = value.Match(onSome, onNone, input);

            // Assert
            Assert.Equal(string.Format(expectedNoneOutput, input), result);
        }
    }
}
