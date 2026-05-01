/**
 * PRINCÍPIO: Single Responsibility Principle (SRP)
 * 
 * CONCEITO: Uma classe deve ter uma única razão para mudar (uma única responsabilidade).
 * 
 * PROBLEMA NO CÓDIGO ORIGINAL:
 * - O AuthController faz: validação, autenticação, gestão de sessão, hash de passwords
 * - Violação de SRP: múltiplas razões para mudar a classe
 * 
 * SOLUÇÃO: Separar em classes especializadas
 */

using System.Text.RegularExpressions;

namespace gestaotalentos.Backend.Services;

// ✓ RESPONSABILIDADE ÚNICA: Apenas validar dados de utilizador
public class UserValidator
{
    private const int MinPasswordLength = 8;
    private const int MaxUsernameLength = 50;

    public ValidationResult ValidateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return new ValidationResult(false, "Username não pode estar vazio.");

        if (username.Length > MaxUsernameLength)
            return new ValidationResult(false, $"Username não pode exceder {MaxUsernameLength} caracteres.");

        if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_-]+$"))
            return new ValidationResult(false, "Username contém caracteres inválidos.");

        return new ValidationResult(true, "Válido");
    }

    public ValidationResult ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return new ValidationResult(false, "Password não pode estar vazia.");

        if (password.Length < MinPasswordLength)
            return new ValidationResult(false, $"Password deve ter mínimo {MinPasswordLength} caracteres.");

        if (!Regex.IsMatch(password, @"[a-z]"))
            return new ValidationResult(false, "Password deve conter letras minúsculas.");

        if (!Regex.IsMatch(password, @"[A-Z]"))
            return new ValidationResult(false, "Password deve conter letras maiúsculas.");

        if (!Regex.IsMatch(password, @"[0-9]"))
            return new ValidationResult(false, "Password deve conter números.");

        return new ValidationResult(true, "Válido");
    }

    public ValidationResult ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return new ValidationResult(false, "Email não pode estar vazio.");

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return new ValidationResult(false, "Email inválido.");

        return new ValidationResult(true, "Válido");
    }
}

// ✓ RESPONSABILIDADE ÚNICA: Apenas fazer hash e verificação de passwords
public class PasswordHasher
{
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}

// ✓ RESPONSABILIDADE ÚNICA: Apenas gerir autenticação
public class AuthenticationService
{
    private readonly PasswordHasher _passwordHasher;

    public AuthenticationService(PasswordHasher passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }

    public bool AuthenticateUser(string password, string passwordHash)
    {
        return _passwordHasher.VerifyPassword(password, passwordHash);
    }
}

// Classe auxiliar para retornar resultado de validação
public class ValidationResult
{
    public bool IsValid { get; }
    public string Message { get; }

    public ValidationResult(bool isValid, string message)
    {
        IsValid = isValid;
        Message = message;
    }
}

/**
 * EXEMPLO DE UTILIZAÇÃO NO CONTROLLER:
 * 
 * public class AuthController : Controller
 * {
 *     private readonly UserValidator _userValidator;
 *     private readonly PasswordHasher _passwordHasher;
 *     private readonly AuthenticationService _authService;
 *     private readonly IUserRepository _userRepository;
 *
 *     public AuthController(
 *         UserValidator validator, 
 *         PasswordHasher hasher,
 *         AuthenticationService authService,
 *         IUserRepository userRepository)
 *     {
 *         _userValidator = validator;
 *         _passwordHasher = hasher;
 *         _authService = authService;
 *         _userRepository = userRepository;
 *     }
 *
 *     [HttpPost]
 *     public IActionResult Register(User newUser)
 *     {
 *         // Validar username
 *         var usernameValidation = _userValidator.ValidateUsername(newUser.Username);
 *         if (!usernameValidation.IsValid)
 *         {
 *             ViewBag.Erro = usernameValidation.Message;
 *             return View(newUser);
 *         }
 *
 *         // Validar password
 *         var passwordValidation = _userValidator.ValidatePassword(newUser.Passwordhash);
 *         if (!passwordValidation.IsValid)
 *         {
 *             ViewBag.Erro = passwordValidation.Message;
 *             return View(newUser);
 *         }
 *
 *         // Verificar duplicado
 *         var existingUser = _userRepository.GetByUsername(newUser.Username);
 *         if (existingUser != null)
 *         {
 *             ViewBag.Erro = "Este Username já está registado.";
 *             return View(newUser);
 *         }
 *
 *         // Hash da password
 *         newUser.Passwordhash = _passwordHasher.HashPassword(newUser.Passwordhash);
 *         
 *         newUser.Role = "User";
 *         _userRepository.Add(newUser);
 *         _userRepository.Save();
 *
 *         return RedirectToAction("Login");
 *     }
 * }
 * 
 * REGISTO NO Program.cs:
 * builder.Services.AddScoped<UserValidator>();
 * builder.Services.AddScoped<PasswordHasher>();
 * builder.Services.AddScoped<AuthenticationService>();
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Cada classe tem uma única responsabilidade:
 *   - UserValidator: validar dados de utilizador
 *   - PasswordHasher: hash e verificação de passwords
 *   - AuthenticationService: lógica de autenticação
 * 
 * ✓ Fácil testar (testes unitários isolados)
 * ✓ Reutilizável em diferentes contextos
 * ✓ Fácil manter e modificar
 * ✓ Mudanças em validação não afetam autenticação
 */
