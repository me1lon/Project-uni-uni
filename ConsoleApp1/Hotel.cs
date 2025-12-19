using System;
using System.Collections.Generic;

public class Hotel
{
    public string Name { get; set; }
    private List<Room> _rooms = new List<Room>();
    public List<Administrator> Staff { get; set; }

    public Hotel(string name)
    {
        throw new NotImplementedException();
    }

    public void AddRoom(int number, RoomType type)
    {
        throw new NotImplementedException();
    }

    public void HireStaff(Administrator admin)
    {
        throw new NotImplementedException();
    }
}