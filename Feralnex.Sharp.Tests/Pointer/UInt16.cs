using Feralnex.Sharp.Helpers;
using System;
using Xunit;

namespace Feralnex.Sharp.Tests
{
    public unsafe partial class PointerTests
    {
        [Fact]
        public void Insert_WhenUsedWithUInt16_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            ushort value = 0x1234;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.Insert(destination: actual, length, index: offset, value);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public unsafe void Insert_WhenUsedWithUInt16ExceedingBytePointerSpace_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            ushort value = 0x1234;
            int index = _random.Next(sizeof(byte), sizeof(ushort)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];

            // Act and Assert
            Assert.Throws<IndexOutOfRangeException>(() => Pointer.Insert(destination: actual, length, index, value));
        }
        [Fact]
        public void InsertInvokedWithBigEndianSetToFalse_WhenUsedWithUInt16_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            ushort value = 0x1234;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.Insert(destination: actual, length, index: offset, value, bigEndian: false);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void InsertInvokedWithBigEndianSetToTrue_WhenUsedWithUInt16_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            ushort value = 0x1234;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.Insert(destination: actual, length, index: offset, value, bigEndian: true);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void DangerousInsert_WhenUsedWithUInt16_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            ushort value = 0x1234;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.DangerousInsert(destination: actual, index: offset, value);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void DangerousInsertInvokedWithBigEndianSetToFalse_WhenUsedWithUInt16_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            ushort value = 0x1234;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.DangerousInsert(destination: actual, index: offset, value, bigEndian: false);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void DangerousInsertInvokedWithBigEndianSetToTrue_WhenUsedWithUInt16_ShouldInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            ushort value = 0x1234;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = offset; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                expected[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            Pointer.DangerousInsert(destination: actual, index: offset, value, bigEndian: true);

            // Assert
            for (int index = 0; index < length; index++)
                Assert.Equal(expected[index], actual[index]);
        }
        [Fact]
        public void TryInsert_WhenUsedWithUInt16_ShouldReturnTrueAndInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            ushort value = 0x1234;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34];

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
        public void TryInsert_WhenUsedWithUInt16ExceedingBytePointerSpace_ShouldReturnFalse()
        {
            // Arrange
            ushort value = 0x1234;
            int index = _random.Next(sizeof(byte), sizeof(ushort)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];

            // Act
            bool success = Pointer.TryInsert(destination: actual, length, index, value);

            // Assert
            Assert.False(success);
        }
        [Fact]
        public void TryInsertInvokedWithBigEndianSetToFalse_WhenUsedWithUInt16_ShouldReturnTrueAndInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            ushort value = 0x1234;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x34, 0x12];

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
        public void TryInsertInvokedWithBigEndianSetToTrue_WhenUsedWithUInt16_ShouldReturnTrueAndInsertValueWhereBytePointerPointsToAtProvidedIndex()
        {
            // Arrange
            ushort value = 0x1234;
            int offset = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* actual = stackalloc byte[length];
            byte[] expected = new byte[length];
            byte[] valueInBytes = [0x12, 0x34];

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
        public void ToUInt16_WhenUsedOnBytePointerExceedingItsSpace_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            int index = _random.Next(sizeof(byte), sizeof(ushort)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];

            // Act and Assert
            Assert.Throws<IndexOutOfRangeException>(() => Pointer.ToUInt16(sourceBytes, length, index));
        }



        [Fact]
        public void ToUInt16_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            ushort expected = 0x1234;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            ushort actual = Pointer.ToUInt16(sourceBytes, length, index);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ToUInt16InvokedWithBigEndianSetToFalse_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            ushort expected = 0x1234;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            ushort actual = Pointer.ToUInt16(sourceBytes, length, index, bigEndian: false);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ToUInt16InvokedWithBigEndianSetToTrue_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            ushort expected = 0x1234;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            ushort actual = Pointer.ToUInt16(sourceBytes, length, index, bigEndian: true);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DangerousToUInt16_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            ushort expected = 0x1234;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            ushort actual = Pointer.DangerousToUInt16(sourceBytes, index);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DangerousToUInt16InvokedWithBigEndianSetToFalse_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            ushort expected = 0x1234;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            ushort actual = Pointer.DangerousToUInt16(sourceBytes, index, bigEndian: false);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DangerousToUInt16InvokedWithBigEndianSetToTrue_WhenUsedOnBytePointer_ShouldReturnValueStartingFromTheProvidedIndex()
        {
            // Arrange
            ushort expected = 0x1234;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            ushort actual = Pointer.ToUInt16(sourceBytes, length, index, bigEndian: true);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TryToUInt16_WhenUsedOnBytePointer_ShouldReturnTrueAndAssignValueStartingFromTheProvidedIndex()
        {
            // Arrange
            ushort expected = 0x1234;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes;

            if (BitConverter.IsLittleEndian)
                valueInBytes = [0x34, 0x12];
            else
                valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryToUInt16(sourceBytes, length, index, out ushort actual);

            // Assert
            Assert.True(success);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TryToUInt16_WhenUsedOnBytePointerExceedingItsSpace_ShouldReturnFalseAndAssignDefaultValue()
        {
            // Arrange
            ushort expected = default;
            int index = _random.Next(sizeof(byte), sizeof(ushort)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];

            // Act
            bool success = Pointer.TryToUInt16(sourceBytes, length, index, out ushort actual);

            // Assert
            Assert.False(success);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TryToUInt16InvokedWithBigEndianSetToFalse_WhenUsedOnBytePointer_ShouldReturnTrueAndAssignValueStartingFromTheProvidedIndex()
        {
            // Arrange
            ushort expected = 0x1234;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x34, 0x12];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryToUInt16(sourceBytes, length, index, bigEndian: false, out ushort actual);

            // Assert
            Assert.True(success);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TryToUInt16InvokedWithBigEndianSetToTrue_WhenUsedOnBytePointer_ShouldReturnTrueAndAssignValueStartingFromTheProvidedIndex()
        {
            // Arrange
            ushort expected = 0x1234;
            int index = _random.Next(sizeof(decimal));
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];
            byte[] valueInBytes = [0x12, 0x34];

            for (int sourceIndex = 0, destinationIndex = index; sourceIndex < valueInBytes.Length; sourceIndex++, destinationIndex++)
                sourceBytes[destinationIndex] = valueInBytes[sourceIndex];

            // Act
            bool success = Pointer.TryToUInt16(sourceBytes, length, index, bigEndian: true, out ushort actual);

            // Assert
            Assert.True(success);
            Assert.Equal(expected, actual);
        }


        [Fact]
        public void ToUInt16InvokedWithBigEndianFlag_WhenUsedOnBytePointerExceedingItsSpace_ShouldThrowIndexOutOfRangeException()
        {
            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                // Arrange
                int index = _random.Next(sizeof(byte), sizeof(ushort)) + sizeof(decimal);
                int length = sizeof(decimal) + sizeof(ushort);
                byte* sourceBytes = stackalloc byte[length];

                // Act and Assert
                Pointer.ToUInt16(sourceBytes, length, index, bigEndian: false);
            });
        }


        [Fact]
        public void TryToUInt16InvokedWithBigEndianFlag_WhenUsedOnBytePointerExceedingItsSpace_ShouldReturnFalseAndAssignDefaultValue()
        {
            // Arrange
            ushort expected = default;
            int index = _random.Next(sizeof(byte), sizeof(ushort)) + sizeof(decimal);
            int length = sizeof(decimal) + sizeof(ushort);
            byte* sourceBytes = stackalloc byte[length];

            // Act
            bool success = Pointer.TryToUInt16(sourceBytes, length, index, bigEndian: false, out ushort actual);

            // Assert
            Assert.False(success);
            Assert.Equal(expected, actual);
        }

    }
}
