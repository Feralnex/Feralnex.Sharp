using Feralnex.Sharp.Helpers;
using System;
using Xunit;

namespace Feralnex.Sharp.Tests
{
    public unsafe partial class PointerTests
    {
        [Fact]
        public void Insert_WhenUsedWithInt32_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            int value = 0x12345678;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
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
        public void Insert_WhenUsedWithInt32ExceedingBytePointerSpace_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            int value = 0x12345678;
            int index = _random.Next(sizeof(byte), sizeof(int)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(int);
            byte* actual = stackalloc byte[length];

            // Act and Assert
            Assert.Throws<IndexOutOfRangeException>(() => Pointer.Insert(destination: actual, length, index, value));
        }
        [Fact]
        public void InsertInvokedWithBigEndianSetToFalse_WhenUsedWithInt32_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            int value = 0x12345678;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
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
        public void InsertInvokedWithBigEndianSetToTrue_WhenUsedWithInt32_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            int value = 0x12345678;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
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
        public void DangerousInsert_WhenUsedWithInt32_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            int value = 0x12345678;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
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
        public void DangerousInsertInvokedWithBigEndianSetToFalse_WhenUsedWithInt32_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            int value = 0x12345678;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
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
        public void DangerousInsertInvokedWithBigEndianSetToTrue_WhenUsedWithInt32_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            int value = 0x12345678;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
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
        public void TryInsert_WhenUsedWithInt32_ShouldReturnTrueAndInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            int value = 0x12345678;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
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
        public void TryInsert_WhenUsedWithInt32ExceedingBytePointerSpace_ShouldReturnFalse()
        {
            // Arrange
            int value = 0x12345678;
            int index = _random.Next(sizeof(byte), sizeof(int)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(int);
            byte* actual = stackalloc byte[length];

            // Act
            bool success = Pointer.TryInsert(destination: actual, length, index, value);

            // Assert
            Assert.False(success);
        }
        [Fact]
        public void TryInsertInvokedWithBigEndianSetToFalse_WhenUsedWithInt32_ShouldReturnTrueAndInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            int value = 0x12345678;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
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
        public void TryInsertInvokedWithBigEndianSetToTrue_WhenUsedWithInt32_ShouldReturnTrueAndInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            int value = 0x12345678;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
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
        public void ToInt32_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            int expected = 0x12345678;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x78, 0x56, 0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            int actual = Pointer.ToInt32(sourceBytes, length, index);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void ToInt32_WhenUsedOnBytePointerExceedingItsSpace_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            int index = _random.Next(sizeof(byte), sizeof(int)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];

            // Act and Assert
            Assert.Throws<IndexOutOfRangeException>(() => Pointer.ToInt32(sourceBytes, length, index));
        }
        [Fact]
        public void ToInt32InvokedWithBigEndianSetToFalse_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            int expected = 0x12345678;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x78, 0x56, 0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            int actual = Pointer.ToInt32(sourceBytes, length, index, bigEndian: false);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void ToInt32InvokedWithBigEndianSetToTrue_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            int expected = 0x12345678;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            int actual = Pointer.ToInt32(sourceBytes, length, index, bigEndian: true);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void DangerousToInt32_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            int expected = 0x12345678;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x78, 0x56, 0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            int actual = Pointer.DangerousToInt32(sourceBytes, index);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void DangerousToInt32InvokedWithBigEndianSetToFalse_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            int expected = 0x12345678;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x78, 0x56, 0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            int actual = Pointer.DangerousToInt32(sourceBytes, index, bigEndian: false);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void DangerousToInt32InvokedWithBigEndianSetToTrue_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            int expected = 0x12345678;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            int actual = Pointer.ToInt32(sourceBytes, length, index, bigEndian: true);

            // Assert
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void TryToInt32_WhenUsedOnBytePointer_ShouldReturnTrueAndAssignValueStartingFromTheProvidedIndex()
        {
            // Arrange
            int expected = 0x12345678;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x78, 0x56, 0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryToInt32(sourceBytes, length, index, out int actual);

            // Assert
            Assert.True(success);
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void TryToInt32_WhenUsedOnBytePointerExceedingItsSpace_ShouldReturnFalseAndAssignDefaultValue()
        {
            // Arrange
            int expected = default;
            int index = _random.Next(sizeof(byte), sizeof(int)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];

            // Act
            bool success = Pointer.TryToInt32(sourceBytes, length, index, out int actual);

            // Assert
            Assert.False(success);
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void TryToInt32InvokedWithBigEndianSetToFalse_WhenUsedOnBytePointer_ShouldReturnTrueAndAssignValueStartingFromTheProvidedIndex()
        {
            // Arrange
            int expected = 0x12345678;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x78, 0x56, 0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryToInt32(sourceBytes, length, index, bigEndian: false, out int actual);

            // Assert
            Assert.True(success);
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void TryToInt32InvokedWithBigEndianSetToTrue_WhenUsedOnBytePointer_ShouldReturnTrueAndAssignValueStartingFromTheProvidedIndex()
        {
            // Arrange
            int expected = 0x12345678;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x12, 0x34, 0x56, 0x78];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryToInt32(sourceBytes, length, index, bigEndian: true, out int actual);

            // Assert
            Assert.True(success);
            Assert.Equal(expected, actual);
        }
        [Fact]
        public void InsertInvokedWithBigEndianFlag_WhenUsedWithInt32ExceedingBytePointerSpace_ShouldThrowIndexOutOfRangeException()
        {
            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                // Arrange
                int value = 0x12345678;
                int index = _random.Next(sizeof(byte), sizeof(int)) + sizeof(decimal);
                int length = sizeof(decimal) + sizeof(int);
                byte* actual = stackalloc byte[length];

                // Act and Assert
                Pointer.Insert(destination: actual, length, index, value, bigEndian: false);
            });
        }

        [Fact]
        public void TryInsertInvokedWithBigEndianFlag_WhenUsedWithInt32ExceedingBytePointerSpace_ShouldReturnFalse()
        {
            // Arrange
            int value = 0x12345678;
            int index = _random.Next(sizeof(byte), sizeof(int)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(int);
            byte* actual = stackalloc byte[length];

            // Act
            bool success = Pointer.TryInsert(destination: actual, length, index, value, bigEndian: false);

            // Assert
            Assert.False(success);
        }

        [Fact]
        public void ToInt32InvokedWithBigEndianFlag_WhenUsedOnBytePointerExceedingItsSpace_ShouldThrowIndexOutOfRangeException()
        {
            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                // Arrange
                int index = _random.Next(sizeof(byte), sizeof(int)) + sizeof(decimal);
                int length = sizeof(decimal) + sizeof(int);
                byte* sourceBytes = stackalloc byte[length];

                // Act and Assert
                Pointer.ToInt32(sourceBytes, length, index, bigEndian: false);
            });
        }

        [Fact]
        public void TryToInt32InvokedWithBigEndianFlag_WhenUsedOnBytePointerExceedingItsSpace_ShouldReturnFalseAndAssignDefaultValue()
        {
            // Arrange
            int expected = default;
            int index = _random.Next(sizeof(byte), sizeof(int)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(int);
            byte* sourceBytes = stackalloc byte[length];

            // Act
            bool success = Pointer.TryToInt32(sourceBytes, length, index, bigEndian: false, out int actual);

            // Assert
            Assert.False(success);
            Assert.Equal(expected, actual);
        }

    }
}
