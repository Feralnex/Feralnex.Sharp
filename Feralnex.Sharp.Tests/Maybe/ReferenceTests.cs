using System;
using Xunit;

namespace Feralnex.Sharp.Tests
{
    public class ReferenceTests
    {
        private Random _random;

        public ReferenceTests()
            => _random = new Random();

        [Fact]
        public void NewReference_WhenUsedDefaultConstructor_ShouldSetHasSomeToFalse()
        {
            // Arrange & Act
            Reference<string> reference = new Reference<string>();

            // Assert
            Assert.False(reference.HasSome);
        }
        [Fact]
        public void NewReference_WhenProvidedObjectReference_ShouldSetHasSomeToTrue()
        {
            // Arrange
            string target = "target";

            // Act
            Reference<string> reference = new Reference<string>(target);

            // Assert
            Assert.True(reference.HasSome);
        }
        [Fact]
        public void NewReference_WhenProvidedNullReference_ShouldSetHasSomeToFalse()
        {
            // Arrange
            string? target = null;

            // Act
            Reference<string> reference = new Reference<string>(target!);

            // Assert
            Assert.False(reference.HasSome);
        }
        [Fact]
        public void Create_ShouldReturnOptionWithHasSomeSetToFalse()
        {
            // Arrange and Act
            Option<string> option = Option<string>.Create();

            // Assert
            Assert.IsType<Reference<string>>(option);
            Assert.False(option.HasSome);
        }
        [Fact]
        public void Target_WhenReferenceHasSome_ShouldReturnTargetValue()
        {
            // Arrange
            string target = "target";
            Reference<string> reference = new Reference<string>(target);

            // Act
            string? actual = reference.Target;

            // Assert
            Assert.Equal(target, actual);
        }
        [Fact]
        public void IfSomeInvokedWithActionAcceptingTarget_WhenReferenceHasSome_ShouldInvokeProvidedActionPassingTargetAndReturnTrue()
        {
            // Arrange
            bool onSomeInvoked = default;
            string target = "target";
            Reference<string> reference = new Reference<string>(target);
            void onSome(string someTarget)
            {
                // Assert
                Assert.Equal(target, someTarget);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = reference.IfSome(onSome);

            // Assert
            Assert.True(matched);
            Assert.True(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithActionAcceptingTarget_WhenReferenceDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            bool onSomeInvoked = default;
            Reference<string> reference = new Reference<string>();
            void onSome(string someTarget) => onSomeInvoked = true;

            // Act
            bool matched = reference.IfSome(onSome);

            // Assert
            Assert.False(matched);
            Assert.False(onSomeInvoked);
        }
        [Fact]
        public void Target_WhenReferenceDoesNotHaveSome_ShouldReturnDefault()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();

            // Act
            string? actual = reference.Target;

            // Assert
            Assert.Equal(default, actual);
        }
        [Fact]
        public void Count_WhenReferenceHasSome_ShouldReturnOne()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");

            // Act
            int count = reference.Count;

            // Assert
            Assert.Equal(1, count);
        }
        [Fact]
        public void Count_WhenReferenceDoesNotHaveSome_ShouldReturnZero()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();

            // Act
            int count = reference.Count;

            // Assert
            Assert.Equal(0, count);
        }
        [Fact]
        public void TryGet_WhenReferenceHasSome_ShouldReturnTrueAndAssignOutput()
        {
            // Arrange
            string target = "target";
            Reference<string> reference = new Reference<string>(target);

            // Act
            bool success = reference.TryGet(out string? output);

            // Assert
            Assert.True(success);
            Assert.Equal(target, output);
        }
        [Fact]
        public void TryGet_WhenReferenceDoesNotHaveSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();

            // Act
            bool success = reference.TryGet(out string? output);

            // Assert
            Assert.False(success);
            Assert.Equal(default, output);
        }
        [Fact]
        public void Clear_WhenReferenceHasSome_ShouldResetReference()
        {
            // Arrange
            string target = "target";
            Reference<string> reference = new Reference<string>(target);
            bool hasSomeBeforeClear = reference.HasSome;
            int countBeforeClear = reference.Count;

            // Act
            reference.Clear();

            // Assert
            Assert.NotEqual(hasSomeBeforeClear, reference.HasSome);
            Assert.NotEqual(countBeforeClear, reference.Count);
        }
        [Fact]
        public void Clear_WhenReferenceDoesNotHaveSome_ShouldDoNothing()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();
            bool hasSomeBeforeClear = reference.HasSome;
            int countBeforeClear = reference.Count;

            // Act
            reference.Clear();

            // Assert
            Assert.Equal(hasSomeBeforeClear, reference.HasSome);
            Assert.Equal(countBeforeClear, reference.Count);
        }
        [Fact]
        public void Set_WhenReferenceHasSome_ShouldOverwriteTargetValue()
        {
            // Arrange
            string target = "target";
            string newTarget = nameof(newTarget);
            Reference<string> reference = new Reference<string>(target);

            // Act
            reference.Set(newTarget);

            // Assert
            Assert.True(reference.HasSome);
            Assert.Equal(newTarget, reference.Target);
        }
        [Fact]
        public void TrySet_WhenProvidedValidValue_ShouldReturnTrueAndSetHasSomeToTrue()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();

            // Act
            bool result = reference.TrySet("target");

            // Assert
            Assert.True(result);
            Assert.True(reference.HasSome);
        }
        [Fact]
        public void Set_WhenReferenceDoesNotHaveSome_ShouldSetTargetToProvidedValueAndSetHasSomeToTrue()
        {
            // Arrange
            string target = "target";
            Reference<string> reference = new Reference<string>();

            // Act
            reference.Set(target);

            // Assert
            Assert.True(reference.HasSome);
            Assert.Equal(target, reference.Target);
        }
        [Fact]
        public void Set_WhenProvidedNull_ShouldSetHasSomeToFalse()
        {
            // Arrange
            string target = "target";
            Reference<string> reference = new Reference<string>(target);

            // Act
            reference.Set(null!);

            // Assert
            Assert.False(reference.HasSome);
            Assert.Equal(default, reference.Target);
        }
        [Fact]
        public void TrySet_WhenProvidedNull_ShouldReturnFalse()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");

            // Act
            bool result = reference.TrySet(null!);

            // Assert
            Assert.False(result);
            Assert.False(reference.HasSome);
        }
        [Fact]
        public void IfNoneInvokedWithAction_WhenReferenceDoesNotHaveSome_ShouldInvokeProvidedActionAndReturnTrue()
        {
            // Arrange
            bool onNoneInvoked = default;
            Reference<string> reference = new Reference<string>();
            void onNone() => onNoneInvoked = true;

            // Act
            bool matched = reference.IfNone(onNone);

            // Assert
            Assert.True(matched);
            Assert.True(onNoneInvoked);
        }
        [Fact]
        public void IfNoneInvokedWithAction_WhenReferenceHasSome_ShouldReturnFalse()
        {
            // Arrange
            bool onNoneInvoked = default;
            string target = "target";
            Reference<string> reference = new Reference<string>(target);
            void onNone() => onNoneInvoked = true;

            // Act
            bool matched = reference.IfNone(onNone);

            // Assert
            Assert.False(matched);
            Assert.False(onNoneInvoked);
        }
        [Fact]
        public void IfNoneInvokedWithInputAndActionAcceptingInput_WhenReferenceDoesNotHaveSome_ShouldInvokeProvidedActionPassingInputAndReturnTrue()
        {
            // Arrange
            bool onNoneInvoked = default;
            string input = nameof(input);
            Reference<string> reference = new Reference<string>();
            void onNone(string noneInput)
            {
                // Assert
                Assert.Equal(input, noneInput);

                onNoneInvoked = true;
            }
            ;

            // Act
            bool matched = reference.IfNone(onNone, input);

            // Assert
            Assert.True(matched);
            Assert.True(onNoneInvoked);
        }
        [Fact]
        public void IfNoneInvokedWithInputAndActionAcceptingInput_WhenReferenceHasSome_ShouldReturnFalse()
        {
            // Arrange
            bool onNoneInvoked = default;
            string target = "target";
            string input = nameof(input);
            Reference<string> reference = new Reference<string>(target);
            void onNone(string noneInput)
            {
                // Assert
                Assert.Equal(input, noneInput);

                onNoneInvoked = true;
            }
            ;

            // Act
            bool matched = reference.IfNone(onNone, input);

            // Assert
            Assert.False(matched);
            Assert.False(onNoneInvoked);
        }
        [Fact]
        public void IfNoneInvokedWithFuncAndOutput_WhenReferenceDoesNotHaveSome_ShouldInvokeFuncAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();
            string expectedOutput = "expectedOutput";
            string onNone() => expectedOutput;

            // Act
            bool result = reference.IfNone(onNone, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(expectedOutput, output);
        }
        [Fact]
        public void IfNoneInvokedWithFuncAndOutput_WhenReferenceHasSome_ShouldReturnFalse()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");
            string onNone() => "expectedOutput";

            // Act
            bool result = reference.IfNone(onNone, out string output);

            // Assert
            Assert.False(result);
            Assert.Equal(default, output);
        }
        [Fact]
        public void IfNoneInvokedWithInputAndFuncAndOutput_WhenReferenceDoesNotHaveSome_ShouldInvokeFuncWithInputAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();
            int input = _random.Next();
            string expectedOutput = $"{"expectedOutput"}: " + "{0}";
            string onNone(int value) => string.Format(expectedOutput, value);

            // Act
            bool result = reference.IfNone(onNone, input, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(string.Format(expectedOutput, input), output);
        }
        [Fact]
        public void IfNoneInvokedWithInputAndFuncAndOutput_WhenReferenceHasSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");
            int input = _random.Next();
            string onNone(int value) => $"{"expectedOutput"}: " + "{0}";

            // Act
            bool result = reference.IfNone(onNone, input, out string output);

            // Assert
            Assert.False(result);
            Assert.Equal(default, output);
        }
        [Fact]
        public void IfSomeInvokedWithAction_WhenReferenceHasSome_ShouldInvokeProvidedActionAndReturnTrue()
        {
            // Arrange
            bool onSomeInvoked = default;
            string target = "target";
            Reference<string> reference = new Reference<string>(target);
            void onSome() => onSomeInvoked = true;

            // Act
            bool matched = reference.IfSome(onSome);

            // Assert
            Assert.True(matched);
            Assert.True(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithAction_WhenReferenceDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            bool onSomeInvoked = default;
            Reference<string> reference = new Reference<string>();
            void onSome() => onSomeInvoked = true;

            // Act
            bool matched = reference.IfSome(onSome);

            // Assert
            Assert.False(matched);
            Assert.False(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingInput_WhenReferenceHasSome_ShouldInvokeProvidedActionPassingInputAndReturnTrue()
        {
            // Arrange
            bool onSomeInvoked = default;
            string target = "target";
            string input = nameof(input);
            Reference<string> reference = new Reference<string>(target);
            void onSome(string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = reference.IfSome(onSome, input);

            // Assert
            Assert.True(matched);
            Assert.True(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingInput_WhenReferenceDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            bool onSomeInvoked = default;
            string input = nameof(input);
            Reference<string> reference = new Reference<string>();
            void onSome(string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = reference.IfSome(onSome, input);

            // Assert
            Assert.False(matched);
            Assert.False(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingTargetAndInput_WhenReferenceHasSome_ShouldInvokeProvidedActionPassingTargetAndInputAndReturnTrue()
        {
            // Arrange
            bool onSomeInvoked = default;
            string target = "target";
            string input = nameof(input);
            Reference<string> reference = new Reference<string>(target);
            void onSome(string someTarget, string someInput)
            {
                // Assert
                Assert.Equal(target, someTarget);
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = reference.IfSome(onSome, input);

            // Assert
            Assert.True(matched);
            Assert.True(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingTargetAndInput_WhenReferenceDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            bool onSomeInvoked = default;
            string input = nameof(input);
            Reference<string> reference = new Reference<string>();
            void onSome(string someTarget, string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;

            // Act
            bool matched = reference.IfSome(onSome, input);

            // Assert
            Assert.False(matched);
            Assert.False(onSomeInvoked);
        }
        [Fact]
        public void IfSomeInvokedWithFuncAndOutput_WhenReferenceHasSome_ShouldInvokeFuncAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");
            string expectedOutput = "expectedOutput";
            string onSome() => expectedOutput;

            // Act
            bool result = reference.IfSome(onSome, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(expectedOutput, output);
        }
        [Fact]
        public void IfSomeInvokedWithFuncAndOutput_WhenReferenceDoesNotHaveSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();
            string onSome() => "expectedOutput";

            // Act
            bool result = reference.IfSome(onSome, out string output);

            // Assert
            Assert.False(result);
            Assert.Equal(default, output);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndFuncAndOutput_WhenReferenceHasSome_ShouldInvokeFuncWithInputAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");
            int input = _random.Next();
            string expectedOutput = $"{"expectedOutput"}: " + "{0}";
            string onSome(int value) => string.Format(expectedOutput, value);

            // Act
            bool result = reference.IfSome(onSome, input, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(string.Format(expectedOutput, input), output);
        }
        [Fact]
        public void IfSomeInvokedWithInputAndFuncAndOutput_WhenReferenceDoesNotHaveSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();
            int input = _random.Next();
            string onSome(int value) => $"{"expectedOutput"}: " + "{0}";

            // Act
            bool result = reference.IfSome(onSome, input, out string output);

            // Assert
            Assert.False(result);
            Assert.Equal(default, output);
        }
        [Fact]
        public void MatchInvokedWithActions_WhenReferenceHasSome_ShouldInvokeSomeAction()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");
            bool someInvoked = false;
            bool noneInvoked = false;
            void onSome() => someInvoked = true;
            void onNone() => noneInvoked = true;

            // Act
            reference.Match(onSome, onNone);

            // Assert
            Assert.True(someInvoked);
            Assert.False(noneInvoked);
        }
        [Fact]
        public void MatchInvokedWithActions_WhenReferenceDoesNotHaveSome_ShouldInvokeNoneAction()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();
            bool someInvoked = false;
            bool noneInvoked = false;
            void onSome() => someInvoked = true;
            void onNone() => noneInvoked = true;

            // Act
            reference.Match(onSome, onNone);

            // Assert
            Assert.False(someInvoked);
            Assert.True(noneInvoked);
        }
        [Fact]
        public void MatchInvokedWithInputAndActions_WhenReferenceHasSome_ShouldInvokeSomeActionWithInput()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");
            int input = _random.Next();
            bool someInvoked = false;
            bool noneInvoked = false;
            void onSome(int value)
            {
                Assert.Equal(input, value);
                someInvoked = true;
            }
            void onNone(int value)
            {
                Assert.Equal(input, value);
                noneInvoked = true;
            }

            // Act
            reference.Match(onSome, onNone, input);

            // Assert
            Assert.True(someInvoked);
            Assert.False(noneInvoked);
        }
        [Fact]
        public void MatchInvokedWithInputAndActions_WhenReferenceDoesNotHaveSome_ShouldInvokeNoneActionWithInput()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();
            int input = _random.Next();
            bool someInvoked = false;
            bool noneInvoked = false;
            void onSome(int value)
            {
                Assert.Equal(input, value);
                someInvoked = true;
            }
            void onNone(int value)
            {
                Assert.Equal(input, value);
                noneInvoked = true;
            }

            // Act
            reference.Match(onSome, onNone, input);

            // Assert
            Assert.False(someInvoked);
            Assert.True(noneInvoked);
        }
        [Fact]
        public void MatchInvokedWithActionAcceptingTargetAndAction_WhenReferenceHasSome_ShouldInvokeProvidedActionPassingTarget()
        {
            // Arrange
            bool onSomeInvoked = default;
            bool onNoneInvoked = default;
            string target = "target";
            Reference<string> reference = new Reference<string>(target);
            void onSome(string someTarget)
            {
                // Assert
                Assert.Equal(target, someTarget);

                onSomeInvoked = true;
            }
            ;
            void onNone() => onNoneInvoked = true;

            // Act
            reference.Match(onSome, onNone);

            // Assert
            Assert.True(onSomeInvoked);
            Assert.False(onNoneInvoked);
        }
        [Fact]
        public void MatchInvokedWithActionAcceptingTargetAndAction_WhenReferenceDoesNotHaveSome_ShouldInvokeProvidedAction()
        {
            // Arrange
            bool onSomeInvoked = default;
            bool onNoneInvoked = default;
            Reference<string> reference = new Reference<string>();
            void onSome(string someTarget) => onSomeInvoked = true;
            void onNone() => onNoneInvoked = true;

            // Act
            reference.Match(onSome, onNone);

            // Assert
            Assert.False(onSomeInvoked);
            Assert.True(onNoneInvoked);
        }
        [Fact]
        public void MatchInvokedWithInputAndWithActionAcceptingTargetAndInputAndActionAcceptingInput_WhenReferenceHasSome_ShouldInvokeProvidedActionPassingTargetAndInput()
        {
            // Arrange
            bool onSomeInvoked = default;
            bool onNoneInvoked = default;
            string target = "target";
            string input = nameof(input);
            Reference<string> reference = new Reference<string>(target);
            void onSome(string someTarget, string someInput)
            {
                // Assert
                Assert.Equal(target, someTarget);
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;
            void onNone(string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onNoneInvoked = true;
            }
            ;

            // Act
            reference.Match(onSome, onNone, input);

            // Assert
            Assert.True(onSomeInvoked);
            Assert.False(onNoneInvoked);
        }
        [Fact]
        public void MatchInvokedWithInputAndActionAcceptingTargetAndInputAndActionAcceptingInput_WhenReferenceDoesNotHaveSome_ShouldInvokeProvidedActionPassingInput()
        {
            // Arrange
            bool onSomeInvoked = default;
            bool onNoneInvoked = default;
            string input = nameof(input);
            Reference<string> reference = new Reference<string>();
            void onSome(string someTarget, string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvoked = true;
            }
            ;
            void onNone(string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onNoneInvoked = true;
            }
            ;

            // Act
            reference.Match(onSome, onNone, input);

            // Assert
            Assert.False(onSomeInvoked);
            Assert.True(onNoneInvoked);
        }
        [Fact]
        public void MatchInvokedWithFuncs_WhenReferenceHasSome_ShouldInvokeSomeFuncAndReturnValue()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");
            string expectedSomeOutput = nameof(expectedSomeOutput);
            string expectedNoneOutput = nameof(expectedNoneOutput);
            string onSome() => expectedSomeOutput;
            string onNone() => expectedNoneOutput;

            // Act
            string result = reference.Match(onSome, onNone);

            // Assert
            Assert.Equal(expectedSomeOutput, result);
        }
        [Fact]
        public void MatchInvokedWithFuncs_WhenReferenceDoesNotHaveSome_ShouldInvokeNoneFuncAndReturnValue()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();
            string expectedSomeOutput = nameof(expectedSomeOutput);
            string expectedNoneOutput = nameof(expectedNoneOutput);
            string onSome() => expectedSomeOutput;
            string onNone() => expectedNoneOutput;

            // Act
            string result = reference.Match(onSome, onNone);

            // Assert
            Assert.Equal(expectedNoneOutput, result);
        }
        [Fact]
        public void MatchInvokedWithInputAndFuncs_WhenReferenceHasSome_ShouldInvokeSomeFuncWithInputAndReturnValue()
        {
            // Arrange
            Reference<string> reference = new Reference<string>("target");
            int input = _random.Next();
            string expectedSomeOutput = $"{nameof(expectedSomeOutput)}: " + "{0}";
            string expectedNoneOutput = $"{nameof(expectedNoneOutput)}: " + "{0}";
            string onSome(int value) => string.Format(expectedSomeOutput, value);
            string onNone(int value) => string.Format(expectedNoneOutput, value);

            // Act
            string result = reference.Match(onSome, onNone, input);

            // Assert
            Assert.Equal(string.Format(expectedSomeOutput, input), result);
        }
        [Fact]
        public void MatchInvokedWithInputAndFuncs_WhenReferenceDoesNotHaveSome_ShouldInvokeNoneFuncWithInputAndReturnValue()
        {
            // Arrange
            Reference<string> reference = new Reference<string>();
            int input = _random.Next();
            string expectedSomeOutput = $"{nameof(expectedSomeOutput)}: " + "{0}";
            string expectedNoneOutput = $"{nameof(expectedNoneOutput)}: " + "{0}";
            string onSome(int value) => string.Format(expectedSomeOutput, value);
            string onNone(int value) => string.Format(expectedNoneOutput, value);

            // Act
            string result = reference.Match(onSome, onNone, input);

            // Assert
            Assert.Equal(string.Format(expectedNoneOutput, input), result);
        }
    }
}
