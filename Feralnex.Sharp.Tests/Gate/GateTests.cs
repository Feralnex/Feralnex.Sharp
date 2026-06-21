using System;
using Xunit;

namespace Feralnex.Sharp.Tests
{
    public class GateTests
    {
        private Random _random;

        public GateTests()
            => _random = new Random();

        [Fact]
        public void IsOpen_WhenGateIsOpen_ShouldReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Open;

            // Act
            bool isOpen = gate.IsOpen;

            // Assert
            Assert.True(isOpen);
        }

        [Fact]
        public void IsOpen_WhenGateIsClosed_ShouldReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Closed;

            // Act
            bool isOpen = gate.IsOpen;

            // Assert
            Assert.False(isOpen);
        }

        [Fact]
        public void IfClosedAcceptingCallback_WhenCalledOnClosedGate_ShouldInvokeCallbackAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Closed;
            bool invoked = false;
            void onClosed() => invoked = true;

            // Act
            bool result = gate.IfClosed(onClosed);

            // Assert
            Assert.True(result);
            Assert.True(invoked);
        }

        [Fact]
        public void IfClosedAcceptingCallback_WhenCalledOnOpenState_ShouldNotInvokeCallbackAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Open;
            bool invoked = false;
            void onClosed() => invoked = true;

            // Act
            bool result = gate.IfClosed(onClosed);

            // Assert
            Assert.False(result);
            Assert.False(invoked);
        }

        [Fact]
        public void IfClosedAcceptingCallbackAndInput_WhenCalledOnClosedGate_ShouldInvokeCallbackAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Closed;
            bool invoked = false;
            int inputValue = _random.Next();
            void onClosed(int input)
            {
                invoked = true;
                Assert.Equal(inputValue, input);
            }

            // Act
            bool result = gate.IfClosed(onClosed, inputValue);

            // Assert
            Assert.True(result);
            Assert.True(invoked);
        }

        [Fact]
        public void IfClosedAcceptingCallbackAndInput_WhenCalledOnOpenState_ShouldNotInvokeCallbackAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Open;
            bool invoked = false;
            int inputValue = _random.Next();
            void onClosed(int input)
            {
                invoked = true;
                Assert.Equal(inputValue, input);
            }

            // Act
            bool result = gate.IfClosed(onClosed, inputValue);

            // Assert
            Assert.False(result);
            Assert.False(invoked);
        }

        [Fact]
        public void IfClosedAcceptingCallbackAndOutput_WhenCalledOnClosedGate_ShouldInvokeCallbackAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Closed;
            string expectedOutput = nameof(expectedOutput);
            string onClosed() => expectedOutput;

            // Act
            bool result = gate.IfClosed(onClosed, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(expectedOutput, output);
        }

        [Fact]
        public void IfClosedAcceptingCallbackAndOutput_WhenCalledOnOpenState_ShouldNotInvokeCallbackAndAssignDefaultOutputAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Open;
            string? expectedOutput = default;
            static string onClosed() => nameof(expectedOutput);

            // Act
            bool result = gate.IfClosed(onClosed, out string? output);

            // Assert
            Assert.False(result);
            Assert.Null(output);
            Assert.Equal(expectedOutput, output);
        }

        [Fact]
        public void IfClosedAcceptingCallbackAndInputAndOutput_WhenCalledOnClosedGate_ShouldInvokeCallbackAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Closed;
            int inputValue = _random.Next();
            string expectedOutput = $"{nameof(expectedOutput)}: " + "{0}";
            string onClosed(int input) => string.Format(expectedOutput, input);

            // Act
            bool result = gate.IfClosed(onClosed, inputValue, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(string.Format(expectedOutput, inputValue), output);
        }

        [Fact]
        public void IfClosedAcceptingCallbackAndInputAndOutput_WhenCalledOnOpenState_ShouldNotInvokeCallbackAndAssignDefaultOutputAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Open;
            int inputValue = _random.Next();
            string? expectedOutput = default;
            static string onClosed(int input) => nameof(expectedOutput);

            // Act
            bool result = gate.IfClosed(onClosed, inputValue, out string output);

            // Assert
            Assert.False(result);
            Assert.Null(output);
            Assert.Equal(expectedOutput, output);
        }

        [Fact]
        public void IfOpenAcceptingCallback_WhenCalledOnClosedGate_ShouldNotInvokeCallbackAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Closed;
            bool invoked = false;
            void onOpen() => invoked = true;

            // Act
            bool result = gate.IfOpen(onOpen);

            // Assert
            Assert.False(result);
            Assert.False(invoked);
        }

        [Fact]
        public void IfOpenAcceptingCallback_WhenCalledOnOpenState_ShouldInvokeCallbackAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Open;
            bool invoked = false;
            void onOpen() => invoked = true;

            // Act
            bool result = gate.IfOpen(onOpen);

            // Assert
            Assert.True(result);
            Assert.True(invoked);
        }

        [Fact]
        public void IfOpenAcceptingCallbackAndInput_WhenCalledOnClosedGate_ShouldNotInvokeCallbackAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Closed;
            bool invoked = false;
            int inputValue = _random.Next();
            void onOpen(int input) => invoked = true;

            // Act
            bool result = gate.IfOpen(onOpen, inputValue);

            // Assert
            Assert.False(result);
            Assert.False(invoked);
        }

        [Fact]
        public void IfOpenAcceptingCallbackAndInput_WhenCalledOnOpenState_ShouldInvokeCallbackAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Open;
            bool invoked = false;
            int inputValue = _random.Next();
            void onOpen(int input) => invoked = true;

            // Act
            bool result = gate.IfOpen(onOpen, inputValue);

            // Assert
            Assert.True(result);
            Assert.True(invoked);
        }

        [Fact]
        public void IfOpenAcceptingCallbackAndOutput_WhenCalledOnClosedGate_ShouldNotInvokeCallbackAndAssignDefaultOutputAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Closed;
            string? expectedOutput = default;
            static string onOpen() => nameof(expectedOutput);

            // Act
            bool result = gate.IfOpen(onOpen, out string output);

            // Assert
            Assert.False(result);
            Assert.Null(output);
            Assert.Equal(expectedOutput, output);
        }

        [Fact]
        public void IfOpenAcceptingCallbackAndOutput_WhenCalledOnOpenState_ShouldInvokeCallbackAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Open;
            string expectedOutput = nameof(expectedOutput);
            string onOpen() => expectedOutput;

            // Act
            bool result = gate.IfOpen(onOpen, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(expectedOutput, output);
        }

        [Fact]
        public void IfOpenAcceptingCallbackAndInputAndOutput_WhenCalledOnClosedGate_ShouldNotInvokeCallbackAndAssignDefaultOutputAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Closed;
            int inputValue = _random.Next();
            string? expectedOutput = default;
            static string onOpen(int input) => nameof(expectedOutput);

            // Act
            bool result = gate.IfOpen(onOpen, inputValue, out string output);

            // Assert
            Assert.False(result);
            Assert.Null(output);
            Assert.Equal(expectedOutput, output);
        }

        [Fact]
        public void IfOpenAcceptingCallbackAndInputAndOutput_WhenCalledOnOpenState_ShouldInvokeCallbackAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Open;
            int inputValue = _random.Next();
            string? expectedOutput = $"{nameof(expectedOutput)}: " + "{0}";
            string onOpen(int input) => string.Format(expectedOutput, input);

            // Act
            bool result = gate.IfOpen(onOpen, inputValue, out string output);

            // Assert
            Assert.True(result);
            Assert.Equal(string.Format(expectedOutput, inputValue), output);
        }

        [Fact]
        public void MatchAcceptingCallbacks_WhenCalledOnClosedGate_ShouldInvokeOnClosedCallback()
        {
            // Arrange
            Gate gate = Gate.Closed;
            bool openInvoked = false;
            bool closedInvoked = false;

            void onOpen() => openInvoked = true;
            void onClosed() => closedInvoked = true;

            // Act
            gate.Match(onOpen, onClosed);

            // Assert
            Assert.False(openInvoked);
            Assert.True(closedInvoked);
        }

        [Fact]
        public void MatchAcceptingCallbacks_WhenCalledOnOpenState_ShouldInvokeOnOpenCallback()
        {
            // Arrange
            Gate gate = Gate.Open;
            bool openInvoked = false;
            bool closedInvoked = false;

            void onOpen() => openInvoked = true;
            void onClosed() => closedInvoked = true;

            // Act
            gate.Match(onOpen, onClosed);

            // Assert
            Assert.True(openInvoked);
            Assert.False(closedInvoked);
        }

        [Fact]
        public void MatchAcceptingCallbacksAndInput_WhenCalledOnClosedGate_ShouldInvokeOnClosedCallback()
        {
            // Arrange
            Gate gate = Gate.Closed;
            bool openInvoked = false;
            bool closedInvoked = false;
            int inputValue = _random.Next();

            void onOpen(int input)
            {
                openInvoked = true;
                Assert.Equal(inputValue, input);
            }
            void onClosed(int input)
            {
                closedInvoked = true;
                Assert.Equal(inputValue, input);
            }

            // Act
            gate.Match(onOpen, onClosed, inputValue);

            // Assert
            Assert.False(openInvoked);
            Assert.True(closedInvoked);
        }

        [Fact]
        public void MatchAcceptingCallbacksAndInput_WhenCalledOnOpenState_ShouldInvokeOnOpenCallback()
        {
            // Arrange
            Gate gate = Gate.Open;
            bool openInvoked = false;
            bool closedInvoked = false;
            int inputValue = _random.Next();

            void onOpen(int input)
            {
                openInvoked = true;
                Assert.Equal(inputValue, input);
            }
            void onClosed(int input)
            {
                closedInvoked = true;
                Assert.Equal(inputValue, input);
            }

            // Act
            gate.Match(onOpen, onClosed, inputValue);

            // Assert
            Assert.True(openInvoked);
            Assert.False(closedInvoked);
        }

        [Fact]
        public void MatchAcceptingCallbacks_WhenCalledOnClosedGate_ShouldInvokeOnClosedCallbackAndReturnValue()
        {
            // Arrange
            Gate gate = Gate.Closed;
            string onOpenResult = nameof(onOpenResult);
            string onClosedResult = nameof(onClosedResult);

            string onOpen() => onOpenResult;
            string onClosed() => onClosedResult;

            // Act
            string result = gate.Match(onOpen, onClosed);

            // Assert
            Assert.Equal(onClosedResult, result);
        }

        [Fact]
        public void MatchAcceptingCallbacks_WhenCalledOnOpenState_ShouldInvokeOnOpenCallbackAndReturnValue()
        {
            // Arrange
            Gate gate = Gate.Open;
            string onOpenResult = nameof(onOpenResult);
            string onClosedResult = nameof(onClosedResult);

            string onOpen() => onOpenResult;
            string onClosed() => onClosedResult;

            // Act
            string result = gate.Match(onOpen, onClosed);

            // Assert
            Assert.Equal(onOpenResult, result);
        }

        [Fact]
        public void MatchAcceptingCallbacksAndInput_WhenCalledOnClosedGate_ShouldInvokeOnClosedCallbackAndRetunValue()
        {
            // Arrange
            Gate gate = Gate.Closed;
            int inputValue = _random.Next();
            string expectedOnOpenOutput = $"{nameof(expectedOnOpenOutput)}: " + "{0}";
            string expectedOnClosedOutput = $"{nameof(expectedOnClosedOutput)}: " + "{0}";
            string onOpen(int input) => string.Format(expectedOnOpenOutput, input);
            string onClosed(int input) => string.Format(expectedOnClosedOutput, input);

            // Act
            string result = gate.Match(onOpen, onClosed, inputValue);

            // Assert
            Assert.Equal(string.Format(expectedOnClosedOutput, inputValue), result);
        }

        [Fact]
        public void MatchAcceptingCallbacksAndInput_WhenCalledOnOpenState_ShouldInvokeOnOpenCallbackAndReturnValue()
        {
            // Arrange
            Gate gate = Gate.Open;
            int inputValue = _random.Next();
            string expectedOnOpenOutput = $"{nameof(expectedOnOpenOutput)}: " + "{0}";
            string expectedOnClosedOutput = $"{nameof(expectedOnClosedOutput)}: " + "{0}";
            string onOpen(int input) => string.Format(expectedOnOpenOutput, input);
            string onClosed(int input) => string.Format(expectedOnClosedOutput, input);

            // Act
            string result = gate.Match(onOpen, onClosed, inputValue);

            // Assert
            Assert.Equal(string.Format(expectedOnOpenOutput, inputValue), result);
        }

        [Fact]
        public void TryMatchAcceptingCallbacksAndOutput_WhenCalledOnClosedGate_ShouldCallOnClosedHandlerAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Closed;
            bool openCalled = false;
            bool closedCalled = false;
            string expectedOnOpenOutput = nameof(expectedOnOpenOutput);
            string expectedOnClosedOutput = nameof(expectedOnClosedOutput);
            bool onOpen(out string? output)
            {
                openCalled = true;
                output = expectedOnOpenOutput;
                return false;
            }
            bool onClosed(out string? output)
            {
                closedCalled = true;
                output = expectedOnClosedOutput;
                return true;
            }

            // Act
            bool result = gate.TryMatch(onOpen, onClosed, out string output);

            // Assert
            Assert.True(result);
            Assert.False(openCalled);
            Assert.True(closedCalled);
            Assert.Equal(expectedOnClosedOutput, output);
        }

        [Fact]
        public void TryMatchAcceptingCallbacksAndOutput_WhenCalledOnOpenState_ShouldCallOnOpenHandlerAndAssignOutputAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Open;
            bool openCalled = false;
            bool closedCalled = false;
            string expectedOnOpenOutput = nameof(expectedOnOpenOutput);
            string expectedOnClosedOutput = nameof(expectedOnClosedOutput);
            bool onOpen(out string? output)
            {
                openCalled = true;
                output = expectedOnOpenOutput;
                return false;
            }
            bool onClosed(out string? output)
            {
                closedCalled = true;
                output = expectedOnClosedOutput;
                return true;
            }

            // Act
            bool result = gate.TryMatch(onOpen, onClosed, out string output);

            // Assert
            Assert.False(result);
            Assert.True(openCalled);
            Assert.False(closedCalled);
            Assert.Equal(expectedOnOpenOutput, output);
        }

        [Fact]
        public void TryMatchAcceptingCallbacksAndInput_WhenCalledOnClosedGate_ShouldCallOnClosedHandlerAndAssignOutputAndReturnTrue()
        {
            // Arrange
            Gate gate = Gate.Closed;
            int inputValue = _random.Next();
            bool openCalled = false;
            bool closedCalled = false;
            string expectedOnOpenOutput = $"{nameof(expectedOnOpenOutput)}: " + "{0}";
            string expectedOnClosedOutput = $"{nameof(expectedOnClosedOutput)}: " + "{0}";
            bool onOpen(int input, out string? output)
            {
                openCalled = true;
                output = string.Format(expectedOnOpenOutput, input);
                return false;
            }
            bool onClosed(int input, out string? output)
            {
                closedCalled = true;
                output = string.Format(expectedOnClosedOutput, input);
                return true;
            }

            // Act
            bool result = gate.TryMatch(onOpen, onClosed, inputValue, out string output);

            // Assert
            Assert.True(result);
            Assert.False(openCalled);
            Assert.True(closedCalled);
            Assert.Equal(string.Format(expectedOnClosedOutput, inputValue), output);
        }

        [Fact]
        public void TryMatchAcceptingCallbacksAndInput_WhenCalledOnOpenState_ShouldCallOnOpenHandlerAndAssignOutputAndReturnFalse()
        {
            // Arrange
            Gate gate = Gate.Open;
            int inputValue = _random.Next();
            bool openCalled = false;
            bool closedCalled = false;
            string expectedOnOpenOutput = $"{nameof(expectedOnOpenOutput)}: " + "{0}";
            string expectedOnClosedOutput = $"{nameof(expectedOnClosedOutput)}: " + "{0}";
            bool onOpen(int input, out string? output)
            {
                openCalled = true;
                output = string.Format(expectedOnOpenOutput, input);
                return false;
            }
            bool onClosed(int input, out string? output)
            {
                closedCalled = true;
                output = string.Format(expectedOnClosedOutput, input);
                return true;
            }

            // Act
            bool result = gate.TryMatch(onOpen, onClosed, inputValue, out string output);

            // Assert
            Assert.False(result);
            Assert.True(openCalled);
            Assert.False(closedCalled);
            Assert.Equal(string.Format(expectedOnOpenOutput, inputValue), output);
        }

        [Fact]
        public void MatchAcceptingRefHandlersAndInput_WhenCalledOnClosedGate_ShouldInvokeOnClosedRefHandlerAndReturnValue()
        {
            // Arrange
            Gate gate = Gate.Closed;
            int inputValue = _random.Next();
            bool openCalled = false;
            bool closedCalled = false;
            string expectedOnOpenOutput = $"{nameof(expectedOnOpenOutput)}: " + "{0}";
            string expectedOnClosedOutput = $"{nameof(expectedOnClosedOutput)}: " + "{0}";
            string onOpen(ref int input)
            {
                openCalled = true;
                return string.Format(expectedOnOpenOutput, input);
            }
            string onClosed(ref int input)
            {
                closedCalled = true;
                return string.Format(expectedOnClosedOutput, input);
            }

            // Act
            string result = gate.Match(onOpen, onClosed, ref inputValue);

            // Assert
            Assert.False(openCalled);
            Assert.True(closedCalled);
            Assert.Equal(string.Format(expectedOnClosedOutput, inputValue), result);
        }

        [Fact]
        public void MatchAcceptingRefHandlersAndInput_WhenCalledOnOpenState_ShouldInvokeOnOpenRefHandlerAndReturnValue()
        {
            // Arrange
            Gate gate = Gate.Open;
            int inputValue = _random.Next();
            bool openCalled = false;
            bool closedCalled = false;
            string expectedOnOpenOutput = $"{nameof(expectedOnOpenOutput)}: " + "{0}";
            string expectedOnClosedOutput = $"{nameof(expectedOnClosedOutput)}: " + "{0}";
            string onOpen(ref int input)
            {
                openCalled = true;
                return string.Format(expectedOnOpenOutput, input);
            }
            string onClosed(ref int input)
            {
                closedCalled = true;
                return string.Format(expectedOnClosedOutput, input);
            }

            // Act
            string result = gate.Match(onOpen, onClosed, ref inputValue);

            // Assert
            Assert.True(openCalled);
            Assert.False(closedCalled);
            Assert.Equal(string.Format(expectedOnOpenOutput, inputValue), result);
        }

        [Fact]
        public void MatchAcceptingRefHandlersAndInput_WhenCalledOnClosedGate_ShouldAllowRefHandlerToModifyInput()
        {
            // Arrange
            Gate gate = Gate.Closed;
            int inputValue = _random.Next();
            int expectedValue = _random.Next();
            string onOpen(ref int input)
            {
                input = expectedValue;
                return string.Empty;
            }
            string onClosed(ref int input)
            {
                input = expectedValue;
                return string.Empty;
            }

            // Act
            gate.Match(onOpen, onClosed, ref inputValue);

            // Assert
            Assert.Equal(expectedValue, inputValue);
        }

        [Fact]
        public void MatchAcceptingRefHandlersAndInput_WhenCalledOnOpenState_ShouldAllowRefHandlerToModifyInput()
        {
            // Arrange
            Gate gate = Gate.Open;
            int inputValue = _random.Next();
            int expectedValue = _random.Next();
            string onOpen(ref int input)
            {
                input = expectedValue;
                return string.Empty;
            }
            string onClosed(ref int input)
            {
                input = expectedValue;
                return string.Empty;
            }

            // Act
            gate.Match(onOpen, onClosed, ref inputValue);

            // Assert
            Assert.Equal(expectedValue, inputValue);
        }
    }
}
