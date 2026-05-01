/**
 * PADRÃO: Factory Method (Creational Pattern)
 * 
 * CONCEITO: Defini uma interface para criar objetos, mas deixa subclasses
 *          decidirem qual classe instanciar.
 * 
 * CASO DE USO: Criação de diferentes tipos de entidades baseado em condições
 */

using System;
using System.Collections.Generic;
using gestaotalentos.Backend.Models;

namespace gestaotalentos.Backend.Patterns;

// ✓ CLASSE BASE: Perfil de utilizador
public abstract class UserProfile
{
    public string Name { get; set; }
    public string Role { get; set; }

    public abstract void DisplayRole();
    public abstract List<string> GetPermissions();
}

// ✓ IMPLEMENTAÇÕES CONCRETAS
public class TalentProfile : UserProfile
{
    public TalentProfile(string name)
    {
        Name = name;
        Role = "Talent";
    }

    public override void DisplayRole()
    {
        Console.WriteLine($"[TALENT] {Name}");
    }

    public override List<string> GetPermissions()
    {
        return new List<string>
        {
            "view-own-profile",
            "apply-to-proposals",
            "manage-experience",
            "manage-skills"
        };
    }
}

public class ClientProfile : UserProfile
{
    public ClientProfile(string name)
    {
        Name = name;
        Role = "Client";
    }

    public override void DisplayRole()
    {
        Console.WriteLine($"[CLIENT] {Name}");
    }

    public override List<string> GetPermissions()
    {
        return new List<string>
        {
            "create-proposals",
            "view-talents",
            "manage-company-profile",
            "post-jobs"
        };
    }
}

public class AdminProfile : UserProfile
{
    public AdminProfile(string name)
    {
        Name = name;
        Role = "Admin";
    }

    public override void DisplayRole()
    {
        Console.WriteLine($"[ADMIN] {Name}");
    }

    public override List<string> GetPermissions()
    {
        return new List<string>
        {
            "view-all-users",
            "manage-all-content",
            "view-analytics",
            "manage-system",
            "delete-users",
            "generate-reports"
        };
    }
}

// ✓ FACTORY: Cria o tipo correto de perfil
public class UserProfileFactory
{
    public static UserProfile CreateUserProfile(string role, string name)
    {
        return role.ToLower() switch
        {
            "talent" => new TalentProfile(name),
            "client" => new ClientProfile(name),
            "admin" => new AdminProfile(name),
            _ => throw new ArgumentException($"Perfil desconhecido: {role}")
        };
    }
}

/**
 * EXEMPLO DE UTILIZAÇÃO NO AuthService:
 * 
 * public class AuthenticationService
 * {
 *     private readonly IUserRepository _userRepository;
 *
 *     public AuthenticationService(IUserRepository userRepository)
 *     {
 *         _userRepository = userRepository;
 *     }
 *
 *     public UserProfile RegisterUser(User user)
 *     {
 *         // Salvar utilizador
 *         _userRepository.Add(user);
 *         _userRepository.Save();
 *
 *         // Factory cria o perfil correto
 *         var userProfile = UserProfileFactory.CreateUserProfile(user.Role, user.Username);
 *         userProfile.DisplayRole();
 *
 *         Console.WriteLine($"Permissões: {string.Join(", ", userProfile.GetPermissions())}");
 *
 *         return userProfile;
 *     }
 * }
 * 
 * NO CONTROLLER:
 * 
 * public class AuthController : Controller
 * {
 *     private readonly AuthenticationService _authService;
 *
 *     public AuthController(AuthenticationService authService)
 *     {
 *         _authService = authService;
 *     }
 *
 *     [HttpPost]
 *     public IActionResult Register(User newUser)
 *     {
 *         // Factory cuida de criar o tipo correto
 *         var profile = _authService.RegisterUser(newUser);
 *
 *         // Acesso centralizado às permissões
 *         var permissions = profile.GetPermissions();
 *
 *         return RedirectToAction("Login");
 *     }
 * }
 * 
 * MIDDLWARE DE AUTORIZAÇÃO:
 * 
 * public class AuthorizationMiddleware
 * {
 *     private readonly RequestDelegate _next;
 *
 *     public AuthorizationMiddleware(RequestDelegate next)
 *     {
 *         _next = next;
 *     }
 *
 *     public async Task InvokeAsync(HttpContext context, IUserRepository userRepository)
 *     {
 *         var userId = context.Session.GetInt32("UserId");
 *
 *         if (userId.HasValue)
 *         {
 *             var user = userRepository.GetById(userId.Value);
 *             
 *             // Factory cria perfil para verificar permissões
 *             var userProfile = UserProfileFactory.CreateUserProfile(
 *                 user.Role, 
 *                 user.Username
 *             );
 *
 *             context.Items["UserProfile"] = userProfile;
 *             context.Items["Permissions"] = userProfile.GetPermissions();
 *         }
 *
 *         await _next(context);
 *     }
 * }
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Encapsula criação de objetos complexos
 * ✓ Isolado de mudanças nas classes concretas
 * ✓ Fácil adicionar novos tipos (ex: ManagerProfile)
 * ✓ Lógica de decisão centralizada
 * ✓ Segue Open/Closed Principle
 * ✓ Polimorfismo em ação
 * 
 * EXTENSÃO:
 * 
 * // Adicionar novo tipo SEM modificar código existente
 * public class ManagerProfile : UserProfile
 * {
 *     public ManagerProfile(string name)
 *     {
 *         Name = name;
 *         Role = "Manager";
 *     }
 *
 *     public override void DisplayRole() => Console.WriteLine($"[MANAGER] {Name}");
 *     public override List<string> GetPermissions() => new() 
 *     { 
 *         "manage-team", 
 *         "approve-proposals" 
 *     };
 * }
 * 
 * // Apenas adicionar um case no factory:
 * "manager" => new ManagerProfile(name),
 */
