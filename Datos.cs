namespace Proyecto2GUIArchivos;
using System;
using System.Collections.Generic;

public class FatEntry
{
    public string FileName { get; set; }
    public string FirstBlockPath { get; set; }
    public int TotalChars { get; set; }
    public string Owner { get; set; }
    public List<string> Permissions { get; set; }
    public bool InRecycleBin { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime? ModificationDate { get; set; }
    public DateTime? DeletionDate { get; set; }
    public Dictionary<string, List<string>> UserPermissions { get; set; }

    public FatEntry()
    {
        Permissions = new List<string>();
        InRecycleBin = false;
        CreationDate = DateTime.Now;
        UserPermissions = new Dictionary<string, List<string>>();
    }
}

public class DataBlock
{
    public string Informacion { get; set; }
    public string RutaSiguiente { get; set; }
    public bool EOF { get; set; }
}

public class User
{
    public string Username { get; set; }
    public string Password { get; set; }
    public bool IsAdmin { get; set; }

    public User()
    {
        IsAdmin = false;
    }
}