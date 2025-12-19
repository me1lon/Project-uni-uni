using NUnit.Framework;
using System;

[TestFixture]
public class HotelTests
{
    [Test]
    public void Test_CreateHotel_ShouldThrowException()
    {
        Assert.Throws<NotImplementedException>(() => new Hotel("Grand Hotel"));
    }

    [Test]
    public void Test_AddRoom_ShouldThrowException()
    {
        try
        {
             var hotel = new Hotel("Grand Hotel");
             Assert.Throws<NotImplementedException>(() => hotel.AddRoom(101, RoomType.Standard));
        }
        catch (NotImplementedException)
        {
            Assert.Pass();
        }
    }

    [Test]
    public void Test_AdministratorLogin_ShouldThrowException()
    {
        var admin = new Administrator();
        Assert.Throws<NotImplementedException>(() => admin.Login("12345"));
    }
}