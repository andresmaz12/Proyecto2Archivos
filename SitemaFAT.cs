namespace Proyecto2GUIArchivos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class FatSystem
{
    private string fatPath = "fat.json";
    private List<FatEntry> fatTable;
    private UserSystem userSystem;

    public FatSystem(UserSystem userSys)
{
    userSystem = userSys;
    if (File.Exists(fatPath))
    {
        string json = File.ReadAllText(fatPath);
        fatTable = JsonSerializer.Deserialize<List<FatEntry>>(json);
    }
    else
    {
        fatTable = new List<FatEntry>();
    }
}

    private void SaveFAT()
    {
        string json = JsonSerializer.Serialize(fatTable, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(fatPath, json);
    }

    public void CreateFile(string name, string content)
    {
        if (fatTable.Exists(f => f.FileName == name && !f.InRecycleBin))
        {
            Console.WriteLine("Ya existe un archivo con ese nombre.");
            return;
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            Console.WriteLine("El contenido no puede estar vacío.");
            return;
        }

        // Dividir en bloques de 20 caracteres
        List<string> bloques = new List<string>();
        for (int i = 0; i < content.Length; i += 20)
        {
            int length = Math.Min(20, content.Length - i);
            bloques.Add(content.Substring(i, length));
        }

        string firstBlock = null;
        string prevPath = null;

        foreach (var bloque in bloques)
        {
            string blockPath = $"block_{Guid.NewGuid()}.json";
            DataBlock db = new DataBlock { Informacion = bloque, EOF = false };

            if (prevPath != null)
            {
                var prevBlock = JsonSerializer.Deserialize<DataBlock>(File.ReadAllText(prevPath));
                prevBlock.RutaSiguiente = blockPath;
                File.WriteAllText(prevPath, JsonSerializer.Serialize(prevBlock, new JsonSerializerOptions { WriteIndented = true }));
            }
            else
            {
                firstBlock = blockPath;
            }

            prevPath = blockPath;
            File.WriteAllText(blockPath, JsonSerializer.Serialize(db, new JsonSerializerOptions { WriteIndented = true }));
        }

        var lastBlock = JsonSerializer.Deserialize<DataBlock>(File.ReadAllText(prevPath));
        lastBlock.EOF = true;
        File.WriteAllText(prevPath, JsonSerializer.Serialize(lastBlock, new JsonSerializerOptions { WriteIndented = true }));

        var entry = new FatEntry
        {
            FileName = name,
            FirstBlockPath = firstBlock,
            TotalChars = content.Length,
            Owner = userSystem.CurrentUser,
            Permissions = new List<string> { "read", "write" }
        };

        fatTable.Add(entry);
        SaveFAT();
        Console.WriteLine($"Archivo '{name}' creado exitosamente.");
    }

    public void ListFiles()
    {
        Console.WriteLine("\n=== Archivos disponibles ===");
        bool hayArchivos = false;
        foreach (var file in fatTable)
        {
            if (!file.InRecycleBin)
            {
                hayArchivos = true;
                Console.WriteLine($"Archivo: {file.FileName}");
                Console.WriteLine($"  Owner: {file.Owner}");
                Console.WriteLine($"  Tamaño: {file.TotalChars} caracteres");
                Console.WriteLine($"  Creación: {file.CreationDate}");
                if (file.ModificationDate.HasValue)
                    Console.WriteLine($"  Modificación: {file.ModificationDate}");
                Console.WriteLine();
            }
        }
        if (!hayArchivos)
            Console.WriteLine("No hay archivos disponibles.");
    }

    public void OpenFile(string name)
    {
        var entry = fatTable.Find(f => f.FileName == name && !f.InRecycleBin);
        if (entry == null)
        {
            Console.WriteLine("Archivo no encontrado o en papelera.");
            return;
        }

        // Verificar permisos
        if (!HasPermission(entry, "read"))
        {
            Console.WriteLine("No tienes permiso de lectura para este archivo.");
            return;
        }

        Console.WriteLine($"\n=== Archivo: {entry.FileName} ===");
        Console.WriteLine($"Owner: {entry.Owner}");
        Console.WriteLine($"Creación: {entry.CreationDate}");
        if (entry.ModificationDate.HasValue)
            Console.WriteLine($"Modificación: {entry.ModificationDate}");
        Console.WriteLine($"Tamaño: {entry.TotalChars} caracteres");
        Console.WriteLine($"Permisos del owner: {string.Join(", ", entry.Permissions)}");

        string path = entry.FirstBlockPath;
        string contenido = "";

        while (path != null)
        {
            var block = JsonSerializer.Deserialize<DataBlock>(File.ReadAllText(path));
            contenido += block.Informacion;
            path = block.RutaSiguiente;
        }

        Console.WriteLine("\n--- Contenido ---");
        Console.WriteLine(contenido);
        Console.WriteLine();
    }

    public void ModifyFile(string name, string newContent)
    {
        var entry = fatTable.Find(f => f.FileName == name && !f.InRecycleBin);
        if (entry == null)
        {
            Console.WriteLine("Archivo no encontrado o en papelera.");
            return;
        }

        // Verificar permisos
        if (!HasPermission(entry, "write"))
        {
            Console.WriteLine("No tienes permiso de escritura para este archivo.");
            return;
        }

        if (string.IsNullOrWhiteSpace(newContent))
        {
            Console.WriteLine("El contenido no puede estar vacío.");
            return;
        }

        // Eliminar bloques antiguos
        DeleteBlocks(entry.FirstBlockPath);

        // Crear nuevos bloques
        List<string> bloques = new List<string>();
        for (int i = 0; i < newContent.Length; i += 20)
        {
            int length = Math.Min(20, newContent.Length - i);
            bloques.Add(newContent.Substring(i, length));
        }

        string firstBlock = null;
        string prevPath = null;

        foreach (var bloque in bloques)
        {
            string blockPath = $"block_{Guid.NewGuid()}.json";
            DataBlock db = new DataBlock { Informacion = bloque, EOF = false };

            if (prevPath != null)
            {
                var prevBlock = JsonSerializer.Deserialize<DataBlock>(File.ReadAllText(prevPath));
                prevBlock.RutaSiguiente = blockPath;
                File.WriteAllText(prevPath, JsonSerializer.Serialize(prevBlock, new JsonSerializerOptions { WriteIndented = true }));
            }
            else
            {
                firstBlock = blockPath;
            }

            prevPath = blockPath;
            File.WriteAllText(blockPath, JsonSerializer.Serialize(db, new JsonSerializerOptions { WriteIndented = true }));
        }

        var lastBlock = JsonSerializer.Deserialize<DataBlock>(File.ReadAllText(prevPath));
        lastBlock.EOF = true;
        File.WriteAllText(prevPath, JsonSerializer.Serialize(lastBlock, new JsonSerializerOptions { WriteIndented = true }));

        // Actualizar entrada FAT
        entry.FirstBlockPath = firstBlock;
        entry.TotalChars = newContent.Length;
        entry.ModificationDate = DateTime.Now;
        SaveFAT();
        Console.WriteLine($"Archivo '{name}' modificado exitosamente.");
    }

    private void DeleteBlocks(string firstBlockPath)
    {
        string path = firstBlockPath;
        while (path != null)
        {
            if (File.Exists(path))
            {
                var block = JsonSerializer.Deserialize<DataBlock>(File.ReadAllText(path));
                string nextPath = block.RutaSiguiente;
                File.Delete(path);
                path = nextPath;
            }
            else
            {
                break;
            }
        }
    }

    public void DeleteFile(string name)
    {
        var entry = fatTable.Find(f => f.FileName == name && !f.InRecycleBin);
        if (entry == null)
        {
            Console.WriteLine("Archivo no encontrado.");
            return;
        }

        entry.InRecycleBin = true;
        entry.DeletionDate = DateTime.Now;
        SaveFAT();
        Console.WriteLine($"Archivo '{name}' movido a la papelera.");
    }

    public void RecoverFile(string name)
    {
        var entry = fatTable.Find(f => f.FileName == name && f.InRecycleBin);
        if (entry == null)
        {
            Console.WriteLine("Archivo no encontrado en la papelera.");
            return;
        }

        entry.InRecycleBin = false;
        entry.DeletionDate = null;
        SaveFAT();
        Console.WriteLine($"Archivo '{name}' recuperado exitosamente.");
    }

    public void ListRecycleBin()
    {
        Console.WriteLine("\n=== Papelera de reciclaje ===");
        bool hayArchivos = false;
        foreach (var file in fatTable)
        {
            if (file.InRecycleBin)
            {
                hayArchivos = true;
                Console.WriteLine($"Archivo: {file.FileName}");
                Console.WriteLine($"  Owner: {file.Owner}");
                Console.WriteLine($"  Eliminado: {file.DeletionDate}");
                Console.WriteLine();
            }
        }
        if (!hayArchivos)
            Console.WriteLine("La papelera está vacía.");
    }

    public void AssignPermission(string fileName, string targetUser, string permission)
    {
        var entry = fatTable.Find(f => f.FileName == fileName && !f.InRecycleBin);
        if (entry == null)
        {
            Console.WriteLine("Archivo no encontrado.");
            return;
        }

        // Solo el owner puede asignar permisos
        if (entry.Owner != userSystem.CurrentUser)
        {
            Console.WriteLine("Solo el propietario puede asignar permisos.");
            return;
        }

        if (!userSystem.UserExists(targetUser))
        {
            Console.WriteLine("El usuario no existe.");
            return;
        }

        if (permission != "read" && permission != "write")
        {
            Console.WriteLine("Permiso inválido. Use 'read' o 'write'.");
            return;
        }

        if (!entry.UserPermissions.ContainsKey(targetUser))
        {
            entry.UserPermissions[targetUser] = new List<string>();
        }

        if (!entry.UserPermissions[targetUser].Contains(permission))
        {
            entry.UserPermissions[targetUser].Add(permission);
            SaveFAT();
            Console.WriteLine($"Permiso '{permission}' asignado a '{targetUser}' para el archivo '{fileName}'.");
        }
        else
        {
            Console.WriteLine("El usuario ya tiene ese permiso.");
        }
    }

    public void RevokePermission(string fileName, string targetUser, string permission)
    {
        var entry = fatTable.Find(f => f.FileName == fileName && !f.InRecycleBin);
        if (entry == null)
        {
            Console.WriteLine("Archivo no encontrado.");
            return;
        }

        // Solo el owner puede revocar permisos
        if (entry.Owner != userSystem.CurrentUser)
        {
            Console.WriteLine("Solo el propietario puede revocar permisos.");
            return;
        }

        if (entry.UserPermissions.ContainsKey(targetUser) && 
            entry.UserPermissions[targetUser].Contains(permission))
        {
            entry.UserPermissions[targetUser].Remove(permission);
            if (entry.UserPermissions[targetUser].Count == 0)
            {
                entry.UserPermissions.Remove(targetUser);
            }
            SaveFAT();
            Console.WriteLine($"Permiso '{permission}' revocado a '{targetUser}' para el archivo '{fileName}'.");
        }
        else
        {
            Console.WriteLine("El usuario no tiene ese permiso.");
        }
    }

    private bool HasPermission(FatEntry entry, string permission)
    {
        // El owner siempre tiene todos los permisos
        if (entry.Owner == userSystem.CurrentUser)
            return true;

        // Verificar permisos de otros usuarios
        if (entry.UserPermissions.ContainsKey(userSystem.CurrentUser))
        {
            return entry.UserPermissions[userSystem.CurrentUser].Contains(permission);
        }

        return false;
    }

    public void ShowFilePermissions(string fileName)
    {
        var entry = fatTable.Find(f => f.FileName == fileName && !f.InRecycleBin);
        if (entry == null)
        {
            Console.WriteLine("Archivo no encontrado.");
            return;
        }

        Console.WriteLine($"\n=== Permisos de '{fileName}' ===");
        Console.WriteLine($"Propietario: {entry.Owner}");
        Console.WriteLine("\nPermisos de usuarios:");
        if (entry.UserPermissions.Count == 0)
        {
            Console.WriteLine("  No hay permisos asignados a otros usuarios.");
        }
        else
        {
            foreach (var kvp in entry.UserPermissions)
            {
                Console.WriteLine($"  {kvp.Key}: {string.Join(", ", kvp.Value)}");
            }
        }
        Console.WriteLine();
    }
}