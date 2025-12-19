using System;

public class Administrator : IUser
{
    public string? Name { get; set; }

    public string GetName()
    {
        throw new NotImplementedException();
    }

    public void Login(string password)
    {
        throw new NotImplementedException();
    }

    public void CheckInGuest(Guest guest, Room room)
    {
        throw new NotImplementedException();
    }
}