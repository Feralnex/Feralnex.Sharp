using Feralnex.Sharp.Helpers;
using System;
using System.Runtime.CompilerServices;
using Xunit;

namespace Feralnex.Sharp.Tests
{
    public unsafe partial class PointerTests
    {
        [Fact]
        public void Insert_WhenUsedWithSingle_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x78, 0x56, 0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.Insert(destination: actual, length, index: offset, value);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void Insert_WhenUsedWithSingleExceedingBytePointerSpace_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(byte), sizeof(float)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];

            // Act and Assert
            Assert.Throws<IndexOutOfRangeException>(() => Pointer.Insert(destination: actual, length, index, value));
        }
        [Fact]
        public void InsertInvokedWithBigEndianSetToFalse_WhenUsedWithSingle_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x78, 0x56, 0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.Insert(destination: actual, length, index: offset, value, bigEndian: false);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void InsertInvokedWithBigEndianSetToTrue_WhenUsedWithSingle_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.Insert(destination: actual, length, index: offset, value, bigEndian: true);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void DangerousInsert_WhenUsedWithSingle_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x78, 0x56, 0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.DangerousInsert(destination: actual, index: offset, value);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void DangerousInsertInvokedWithBigEndianSetToFalse_WhenUsedWithSingle_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x78, 0x56, 0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.DangerousInsert(destination: actual, index: offset, value, bigEndian: false);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void DangerousInsertInvokedWithBigEndianSetToTrue_WhenUsedWithSingle_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.DangerousInsert(destination: actual, index: offset, value, bigEndian: true);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void TryInsert_WhenUsedWithSingle_ShouldReturnTrueAndInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x78, 0x56, 0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryInsert(destination: actual, length, offset, value);

            // Assert
            Assert.True(success);

            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void TryInsert_WhenUsedWithSingleExceedingBytePointerSpace_ShouldReturnFalse()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(byte), sizeof(float)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];

            // Act
            bool success = Pointer.TryInsert(destination: actual, length, index, value);

            // Assert
            Assert.False(success);
        }
        [Fact]
        public void TryInsertInvokedWithBigEndianSetToFalse_WhenUsedWithSingle_ShouldReturnTrueAndInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x78, 0x56, 0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryInsert(destination: actual, length, offset, value, bigEndian: false);

            // Assert
            Assert.True(success);

            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void TryInsertInvokedWithBigEndianSetToTrue_WhenUsedWithSingle_ShouldReturnTrueAndInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryInsert(destination: actual, length, offset, value, bigEndian: true);

            // Assert
            Assert.True(success);

            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void ToSingle_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float expected = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x78, 0x56, 0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            float actual = Pointer.ToSingle(sourceBytes, length, index);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void ToSingle_WhenUsedOnBytePointerExceedingItsSpace_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            int index = _random.Next(sizeof(byte), sizeof(float)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];

            // Act and Assert
            Assert.Throws<IndexOutOfRangeException>(() => Pointer.ToSingle(sourceBytes, length, index));
        }
        [Fact]
        public void ToSingleInvokedWithBigEndianSetToFalse_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float expected = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x78, 0x56, 0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            float actual = Pointer.ToSingle(sourceBytes, length, index, bigEndian: false);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void ToSingleInvokedWithBigEndianSetToTrue_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float expected = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            float actual = Pointer.ToSingle(sourceBytes, length, index, bigEndian: true);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void DangerousToSingle_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float expected = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x78, 0x56, 0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            float actual = Pointer.DangerousToSingle(sourceBytes, index);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void DangerousToSingleInvokedWithBigEndianSetToFalse_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float expected = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x78, 0x56, 0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            float actual = Pointer.DangerousToSingle(sourceBytes, index, bigEndian: false);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void DangerousToSingleInvokedWithBigEndianSetToTrue_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float expected = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            float actual = Pointer.ToSingle(sourceBytes, length, index, bigEndian: true);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void TryToSingle_WhenUsedOnBytePointer_ShouldReturnTrueAndAssignValueStartingFromTheProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float expected = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x78, 0x56, 0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryToSingle(sourceBytes, length, index, out float actual);

            // Assert
            Assert.True(success);
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void TryToSingle_WhenUsedOnBytePointerExceedingItsSpace_ShouldReturnFalseAndAssignDefaultValue()
        {
            // Arrange
            float expected = default;
            int index = _random.Next(sizeof(byte), sizeof(float)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];

            // Act
            bool success = Pointer.TryToSingle(sourceBytes, length, index, out float actual);

            // Assert
            Assert.False(success);
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void TryToSingleInvokedWithBigEndianSetToFalse_WhenUsedOnBytePointer_ShouldReturnTrueAndAssignValueStartingFromTheProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float expected = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x78, 0x56, 0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryToSingle(sourceBytes, length, index, bigEndian: false, out float actual);

            // Assert
            Assert.True(success);
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void TryToSingleInvokedWithBigEndianSetToTrue_WhenUsedOnBytePointer_ShouldReturnTrueAndAssignValueStartingFromTheProvidedIndex()
        {
            // Arrange
            uint input = 0x12345678;
            float expected = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryToSingle(sourceBytes, length, index, bigEndian: true, out float actual);

            // Assert
            Assert.True(success);
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void InsertInvokedWithBigEndianFlag_WhenUsedWithSingleExceedingBytePointerSpace_ShouldThrowIndexOutOfRangeException()
        {
            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
                int index = _random.Next(sizeof(byte), sizeof(float)) + sizeof(decimal);
                int length = sizeof(decimal) + sizeof(float);
                byte* actual = stackalloc byte[length];

                // Act and Assert
                Pointer.Insert(destination: actual, length, index, value, bigEndian: false);
            });
        }

        [Fact]
        public void TryInsertInvokedWithBigEndianFlag_WhenUsedWithSingleExceedingBytePointerSpace_ShouldReturnFalse()
        {
            // Arrange
            uint input = 0x12345678;
            float value = Unsafe.As<uint, float>(ref input);
            int index = _random.Next(sizeof(byte), sizeof(float)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(float);
            byte* actual = stackalloc byte[length];

            // Act
            bool success = Pointer.TryInsert(destination: actual, length, index, value, bigEndian: false);

            // Assert
            Assert.False(success);
        }

        [Fact]
        public void ToSingleInvokedWithBigEndianFlag_WhenUsedOnBytePointerExceedingItsSpace_ShouldThrowIndexOutOfRangeException()
        {
            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                // Arrange
                int index = _random.Next(sizeof(byte), sizeof(float)) + sizeof(decimal);
                int length = sizeof(decimal) + sizeof(float);
                byte* sourceBytes = stackalloc byte[length];

                // Act and Assert
                Pointer.ToSingle(sourceBytes, length, index, bigEndian: false);
            });
        }

        [Fact]
        public void TryToSingleInvokedWithBigEndianFlag_WhenUsedOnBytePointerExceedingItsSpace_ShouldReturnFalseAndAssignDefaultValue()
        {
            // Arrange
            float expected = default;
            int index = _random.Next(sizeof(byte), sizeof(float)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(float);
            byte* sourceBytes = stackalloc byte[length];

            // Act
            bool success = Pointer.TryToSingle(sourceBytes, length, index, bigEndian: false, out float actual);

            // Assert
            Assert.False(success);
            Assert.Equal(expected, actual);
        }

    }
}
