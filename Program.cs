using System;

//Задание 1//
enum HttpStatus : short
{
    Ok = 200,
    BadRequest = 400,
    Unauthorized = 401,
    Forbidden = 403,
    NotFound = 404
}

//Задание 2//
[Flags]
enum Roles
{
    None = 0,
    User = 1 << 0,     
    Moderator = 1 << 1, 
    Admin = 1 << 2      
}

class Program
{
    static void Main()
    {
        
        Console.WriteLine("\n=== Задание 1 ===");
        Console.WriteLine(HttpStatus.NotFound.ToString());

        HttpStatus status = (HttpStatus)401;
        Console.WriteLine(status);

        
        Console.WriteLine("\n=== Задание 2 ===");
        Roles userRoles = Roles.User | Roles.Moderator;
        Console.WriteLine(userRoles.ToString());

        bool hasAdmin = userRoles.HasFlag(Roles.Admin);
        bool hasModerator = userRoles.HasFlag(Roles.Moderator);
        Console.WriteLine($"Admin: {hasAdmin}");
        Console.WriteLine($"Moderator: {hasModerator}");

        
        Console.WriteLine("\n=== Задание 3 ===");

        
        bool parsedAdmin = Enum.TryParse<Roles>("Admin", out Roles role1);
        Console.WriteLine($"TryParse \"Admin\": {parsedAdmin}, значение: {role1}");

        bool parsedSuperAdmin = Enum.TryParse<Roles>("SuperAdmin", out Roles role2);
        Console.WriteLine($"TryParse \"SuperAdmin\": {parsedSuperAdmin}, значение: {role2}");
        
        
        Console.WriteLine("Значения HttpStatus:");
        foreach (HttpStatus s in Enum.GetValues<HttpStatus>())
        {
            Console.WriteLine($"{s} = {(short)s}");
        }

        
        bool is999Defined = Enum.IsDefined<HttpStatus>((HttpStatus)999);
        Console.WriteLine($"IsDefined (HttpStatus)999: {is999Defined}");
        
        
        Console.WriteLine("\n=== Задание 4 ===");

        //Задание 4//
        Roles myRole = Roles.Admin;
        if (myRole == Roles.Admin)
            Console.WriteLine("Admin message");
        else
            Console.WriteLine("User message");

        
        myRole = Roles.User | Roles.Moderator;

        Console.WriteLine($"myRole == Roles.Admin: {myRole == Roles.Admin}");
        Console.WriteLine($"myRole.HasFlag(Roles.Admin): {myRole.HasFlag(Roles.Admin)}");
        PrintRoleMessage(Roles.Admin);
        PrintRoleMessage(Roles.User | Roles.Admin);
        PrintRoleMessage(Roles.User | Roles.Moderator);
    }

    static void PrintRoleMessage(Roles roles)
    {
        if (roles.HasFlag(Roles.Admin))
            Console.WriteLine($"[{roles}] -> Admin message");
        else if (roles.HasFlag(Roles.User) || roles.HasFlag(Roles.Moderator))
            Console.WriteLine($"[{roles}] -> User message");
        else
            Console.WriteLine($"[{roles}] -> No role message");
    }
}