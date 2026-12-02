using EduHub.MiniApi.Rules;

namespace EduHub.MiniApi.Tests.Unit;

/// <summary>3.1: Unit test cho các quy tắc nghiệp vụ thuần trong RegistrationRules.</summary>
public class RegistrationRulesTests
{
    [Fact]
    public void HasSeat_KhoaConCho_TraTrue()
    {
        // Arrange
        const int capacity = 30;
        const int active = 10;

        // Act
        var result = RegistrationRules.HasSeat(capacity, active);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData(2, 1, true)]   // Còn đúng 1 chỗ (capacity - 1)
    [InlineData(2, 2, false)]  // Đã đầy (bằng capacity)
    [InlineData(2, 3, false)]  // Vượt quá capacity
    public void HasSeat_TaiCacBienSiSo_TraKetQuaDung(int capacity, int active, bool expected)
    {
        // Act
        var result = RegistrationRules.HasSeat(capacity, active);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("pending", "confirmed", true)]
    [InlineData("pending", "cancelled", true)]
    [InlineData("confirmed", "cancelled", true)]
    [InlineData("confirmed", "pending", false)]
    [InlineData("cancelled", "pending", false)]
    [InlineData("cancelled", "confirmed", false)]
    [InlineData("cancelled", "cancelled", false)]
    [InlineData("pending", "pending", false)]
    public void CanChangeStatus_ChuyenTrangThai_KiemTraHopLe(string from, string to, bool expected)
    {
        // Act
        var result = RegistrationRules.CanChangeStatus(from, to);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("confirmed", true)]
    [InlineData("cancelled", true)]
    [InlineData("Confirmed", false)]
    [InlineData("pending", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidTargetStatus_GiaTriDauVao_TraKetQuaDung(string? status, bool expected)
    {
        // Act
        var result = RegistrationRules.IsValidTargetStatus(status);

        // Assert
        Assert.Equal(expected, result);
    }
}
