namespace Proyecto2GUIArchivos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class UserSystem
{
    private string usersPath = "users.json";
    private List<User> users;
    public string CurrentUser { get; private set; }

    public UserSystem()
    {
        if (File.Exists(usersPath))
        {
            string json = File.ReadAllText(usersPath);
            users = JsonSerializer.Deserialize<List<User>>(json);
        }
        else
        {
            users = new List<User>();
            // Crear usuario admin por defecto
            users.Add(new User 
            { 
                Username = "admin", 
                Password = "admin123", 
                IsAdmin = true 
            });
            SaveUsers();
        }
    }

    private void SaveUsers()
    {
        string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(usersPath, json);
    }

    public bool Login(string username, string password)
    {
        var user = users.Find(u => u.Username == username && u.Password == password);
        if (user != null)
        {
            CurrentUser = username;
            return true;
        }
        return false;
    }

    public void Logout()
    {
        CurrentUser = null;
    }

    public bool IsLoggedIn()
    {
        return CurrentUser != null;
    }

    public void RegisterUser(string username, string password)
    {
        if (users.Exists(u => u.Username == username))
        {
            Console.WriteLine("El usuario ya existe.");
            return;
        }

        users.Add(new User 
        { 
            Username = username, 
            Password = password, 
            IsAdmin = false 
        });
        SaveUsers();
        Console.WriteLine("Usuario registrado exitosamente.");
    }

    public void ListUsers()
    {
        Console.WriteLine("\n=== Usuarios registrados ===");
        foreach (var user in users)
        {
            string tipo = user.IsAdmin ? "Admin" : "Usuario";
            Console.WriteLine($"- {user.Username} ({tipo})");
        }
    }

    public bool UserExists(string username)
    {
        return users.Exists(u => u.Username == username);
    }
}