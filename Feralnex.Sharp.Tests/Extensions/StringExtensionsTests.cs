using Feralnex.Sharp.Extensions;
using System;
using System.Runtime.InteropServices;
using Xunit;

public class StringExtensionsTests
{
    [Fact]
    public void AsBytes_WhenCalledOnEmptyString_ShouldReturnEmptyReadOnlySpan()
    {
        // Arrange
        string value = string.Empty;

        // Act
        ReadOnlySpan<byte> result = value.AsBytes();

        // Assert
        Assert.Equal(0, result.Length);
    }

    [Fact]
    public void AsBytes_WhenCalledOnSingleChar_ShouldReturnBytesInSystemEndianness()
    {
        // Arrange
        string value = "A";
        bool isLittleEndian = BitConverter.IsLittleEndian;

        // Act
        ReadOnlySpan<byte> result = value.AsBytes();

        // Assert
        Assert.Equal(2, result.Length);

        if (isLittleEndian)
        {
            Assert.Equal(0x41, result[0]); // 'A' low byte
            Assert.Equal(0x00, result[1]); // 'A' high byte
        }
        else
        {
            Assert.Equal(0x00, result[0]); // 'A' high byte
            Assert.Equal(0x41, result[1]); // 'A' low byte
        }
    }

    [Fact]
    public void AsBytes_WhenCalledOnMultipleChars_ShouldReturnAllBytesInSystemEndianness()
    {
        // Arrange
        string value = "AB";
        bool isLittleEndian = BitConverter.IsLittleEndian;

        // Act
        ReadOnlySpan<byte> result = value.AsBytes();

        // Assert
        Assert.Equal(4, result.Length);

        if (isLittleEndian)
        {
            // 'A' (0x0041), 'B' (0x0042) in little-endian
            Assert.Equal(0x41, result[0]); // 'A' low byte
            Assert.Equal(0x00, result[1]); // 'A' high byte
            Assert.Equal(0x42, result[2]); // 'B' low byte
            Assert.Equal(0x00, result[3]); // 'B' high byte
        }
        else
        {
            // 'A' (0x0041), 'B' (0x0042) in big-endian
            Assert.Equal(0x00, result[0]); // 'A' high byte
            Assert.Equal(0x41, result[1]); // 'A' low byte
            Assert.Equal(0x00, result[2]); // 'B' high byte
            Assert.Equal(0x42, result[3]); // 'B' low byte
        }
    }

    [Fact]
    public void AsBytes_WhenCalledOnCharWithHighByte_ShouldReturnCorrectByteOrder()
    {
        // Arrange
        string value = "\u0100"; // Character Ā (U+0100)
        bool isLittleEndian = BitConverter.IsLittleEndian;

        // Act
        ReadOnlySpan<byte> result = value.AsBytes();

        // Assert
        Assert.Equal(2, result.Length);

        if (isLittleEndian)
        {
            // 0x0100 in little-endian: 0x00, 0x01
            Assert.Equal(0x00, result[0]); // Low byte
            Assert.Equal(0x01, result[1]); // High byte
        }
        else
        {
            // 0x0100 in big-endian: 0x01, 0x00
            Assert.Equal(0x01, result[0]); // High byte
            Assert.Equal(0x00, result[1]); // Low byte
        }
    }

    [Fact]
    public void AsBytes_WhenCalledOnSurrogatePair_ShouldReturnCorrectBytesForBothChars()
    {
        // Arrange
        string value = "\uD83D\uDE00"; // Grinning face emoji (U+1F600)
        bool isLittleEndian = BitConverter.IsLittleEndian;

        // Act
        ReadOnlySpan<byte> result = value.AsBytes();

        // Assert
        Assert.Equal(4, result.Length);

        if (isLittleEndian)
        {
            // High surrogate 0xD83D: 0x3D, 0xD8
            // Low surrogate 0xDE00: 0x00, 0xDE
            Assert.Equal(0x3D, result[0]); // High surrogate low byte
            Assert.Equal(0xD8, result[1]); // High surrogate high byte
            Assert.Equal(0x00, result[2]); // Low surrogate low byte
            Assert.Equal(0xDE, result[3]); // Low surrogate high byte
        }
        else
        {
            // High surrogate 0xD83D: 0xD8, 0x3D
            // Low surrogate 0xDE00: 0xDE, 0x00
            Assert.Equal(0xD8, result[0]); // High surrogate high byte
            Assert.Equal(0x3D, result[1]); // High surrogate low byte
            Assert.Equal(0xDE, result[2]); // Low surrogate high byte
            Assert.Equal(0x00, result[3]); // Low surrogate low byte
        }
    }

    [Fact]
    public void AsBytes_WhenCalledOnNullString_ShouldReturnEmptyReadOnlySpan()
    {
        // Arrange
        string value = default!;

        // Act
        ReadOnlySpan<byte> result = value.AsBytes();

        // Assert
        Assert.Equal(0, result.Length);
        Assert.True(result.IsEmpty);
    }
}