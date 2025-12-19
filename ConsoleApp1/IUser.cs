using System;

public interface IUser
{
    string GetName();
    void Login(string password);
}