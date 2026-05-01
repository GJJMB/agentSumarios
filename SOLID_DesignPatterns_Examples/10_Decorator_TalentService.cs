/**
 * PADRÃO: Decorator (Structural Pattern)
 * 
 * CONCEITO: Adiciona responsabilidades a um objeto dinamicamente.
 *          Oferece alternativa flexível ao subclassing para estender funcionalidade.
 * 
 * CASO DE USO: Adicionar funcionalidades (logging, caching, validação) a componentes
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;
using gestaotalentos.Backend.Models;
using gestaotalentos.Backend.Repositories.Interfaces;

namespace gestaotalentos.Backend.Patterns;

// ✓ INTERFACE COMPONENTE
public interface ITalentProfileService
{
    List<Talentprofile> GetAllTalents();
    Talentprofile? GetTalentById(int id);
    void CreateTalent(Talentprofile talent);
    void UpdateTalent(Talentprofile talent);
    void DeleteTalent(int id);
}

// ✓ COMPONENTE CONCRETO: Serviço base
public class TalentProfileService : ITalentProfileService
{
    private readonly IRepository<Talentprofile> _repository;

    public TalentProfileService(IRepository<Talentprofile> repository)
    {
        _repository = repository;
    }

    public List<Talentprofile> GetAllTalents()
    {
        return _repository.GetAll().ToList();
    }

    public Talentprofile? GetTalentById(int id)
    {
        return _repository.GetById(id);
    }

    public void CreateTalent(Talentprofile talent)
    {
        _repository.Add(talent);
        _repository.Save();
    }

    public void UpdateTalent(Talentprofile talent)
    {
        _repository.Update(talent);
        _repository.Save();
    }

    public void DeleteTalent(int id)
    {
        _repository.Delete(id);
        _repository.Save();
    }
}

// ✓ DECORATOR 1: Logging
public class LoggingDecorator : ITalentProfileService
{
    private readonly ITalentProfileService _innerService;

    public LoggingDecorator(ITalentProfileService innerService)
    {
        _innerService = innerService;
    }

    public List<Talentprofile> GetAllTalents()
    {
        Console.WriteLine($"[LOG] GetAllTalents() chamado em {DateTime.Now:HH:mm:ss}");
        var result = _innerService.GetAllTalents();
        Console.WriteLine($"[LOG] GetAllTalents() retornou {result.Count} talentos");
        return result;
    }

    public Talentprofile? GetTalentById(int id)
    {
        Console.WriteLine($"[LOG] GetTalentById({id}) chamado");
        var result = _innerService.GetTalentById(id);
        Console.WriteLine($"[LOG] GetTalentById({id}) resultado: {(result != null ? "encontrado" : "não encontrado")}");
        return result;
    }

    public void CreateTalent(Talentprofile talent)
    {
        Console.WriteLine($"[LOG] CreateTalent() chamado para {talent.Name}");
        _innerService.CreateTalent(talent);
        Console.WriteLine($"[LOG] CreateTalent() concluído com sucesso");
    }

    public void UpdateTalent(Talentprofile talent)
    {
        Console.WriteLine($"[LOG] UpdateTalent({talent.Id}) chamado");
        _innerService.UpdateTalent(talent);
        Console.WriteLine($"[LOG] UpdateTalent({talent.Id}) concluído");
    }

    public void DeleteTalent(int id)
    {
        Console.WriteLine($"[LOG] DeleteTalent({id}) chamado");
        _innerService.DeleteTalent(id);
        Console.WriteLine($"[LOG] DeleteTalent({id}) concluído");
    }
}

// ✓ DECORATOR 2: Performance Monitoring
public class PerformanceDecorator : ITalentProfileService
{
    private readonly ITalentProfileService _innerService;

    public PerformanceDecorator(ITalentProfileService innerService)
    {
        _innerService = innerService;
    }

    public List<Talentprofile> GetAllTalents()
    {
        var stopwatch = Stopwatch.StartNew();
        var result = _innerService.GetAllTalents();
        stopwatch.Stop();
        Console.WriteLine($"⏱️  [PERF] GetAllTalents() levou {stopwatch.ElapsedMilliseconds}ms");
        return result;
    }

    public Talentprofile? GetTalentById(int id)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = _innerService.GetTalentById(id);
        stopwatch.Stop();
        Console.WriteLine($"⏱️  [PERF] GetTalentById({id}) levou {stopwatch.ElapsedMilliseconds}ms");
        return result;
    }

    public void CreateTalent(Talentprofile talent)
    {
        var stopwatch = Stopwatch.StartNew();
        _innerService.CreateTalent(talent);
        stopwatch.Stop();
        Console.WriteLine($"⏱️  [PERF] CreateTalent() levou {stopwatch.ElapsedMilliseconds}ms");
    }

    public void UpdateTalent(Talentprofile talent)
    {
        var stopwatch = Stopwatch.StartNew();
        _innerService.UpdateTalent(talent);
        stopwatch.Stop();
        Console.WriteLine($"⏱️  [PERF] UpdateTalent() levou {stopwatch.ElapsedMilliseconds}ms");
    }

    public void DeleteTalent(int id)
    {
        var stopwatch = Stopwatch.StartNew();
        _innerService.DeleteTalent(id);
        stopwatch.Stop();
        Console.WriteLine($"⏱️  [PERF] DeleteTalent() levou {stopwatch.ElapsedMilliseconds}ms");
    }
}

// ✓ DECORATOR 3: Caching
public class CachingDecorator : ITalentProfileService
{
    private readonly ITalentProfileService _innerService;
    private readonly Dictionary<int, Talentprofile> _cache = new();
    private List<Talentprofile>? _allTalentsCache;

    public CachingDecorator(ITalentProfileService innerService)
    {
        _innerService = innerService;
    }

    public List<Talentprofile> GetAllTalents()
    {
        if (_allTalentsCache != null)
        {
            Console.WriteLine("💾 [CACHE] Hit - GetAllTalents()");
            return _allTalentsCache;
        }

        Console.WriteLine("💾 [CACHE] Miss - GetAllTalents()");
        var result = _innerService.GetAllTalents();
        _allTalentsCache = result;
        return result;
    }

    public Talentprofile? GetTalentById(int id)
    {
        if (_cache.TryGetValue(id, out var cached))
        {
            Console.WriteLine($"💾 [CACHE] Hit - GetTalentById({id})");
            return cached;
        }

        Console.WriteLine($"💾 [CACHE] Miss - GetTalentById({id})");
        var result = _innerService.GetTalentById(id);
        if (result != null)
            _cache[id] = result;
        return result;
    }

    public void CreateTalent(Talentprofile talent)
    {
        _innerService.CreateTalent(talent);
        _allTalentsCache = null; // Invalidar cache
    }

    public void UpdateTalent(Talentprofile talent)
    {
        _innerService.UpdateTalent(talent);
        _cache[talent.Id] = talent;
        _allTalentsCache = null; // Invalidar cache
    }

    public void DeleteTalent(int id)
    {
        _innerService.DeleteTalent(id);
        _cache.Remove(id);
        _allTalentsCache = null; // Invalidar cache
    }
}

/**
 * EXEMPLO DE UTILIZAÇÃO:
 * 
 * NO Program.cs:
 * 
 * // Criar serviço base
 * builder.Services.AddScoped<ITalentProfileService>(provider =>
 * {
 *     var repository = provider.GetRequiredService<IRepository<Talentprofile>>();
 *     var baseService = new TalentProfileService(repository);
 *
 *     // Decorar com logging
 *     ITalentProfileService decorated = new LoggingDecorator(baseService);
 *
 *     // Decorar com performance
 *     decorated = new PerformanceDecorator(decorated);
 *
 *     // Decorar com caching
 *     decorated = new CachingDecorator(decorated);
 *
 *     return decorated;
 * });
 * 
 * NO CONTROLLER:
 * 
 * public class TalentprofilesController : Controller
 * {
 *     private readonly ITalentProfileService _talentService;
 *
 *     public TalentprofilesController(ITalentProfileService talentService)
 *     {
 *         _talentService = talentService;
 *     }
 *
 *     public IActionResult Index()
 *     {
 *         // Chamada simples - todos os decorators aplicados automaticamente
 *         var talents = _talentService.GetAllTalents();
 *
 *         // Output esperado:
 *         // 💾 [CACHE] Miss - GetAllTalents()
 *         // [LOG] GetAllTalents() chamado em 14:32:15
 *         // ⏱️  [PERF] GetAllTalents() levou 150ms
 *         // [LOG] GetAllTalents() retornou 5 talentos
 *
 *         return View(talents);
 *     }
 * }
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Adiciona funcionalidades sem modificar classe original
 * ✓ Combina múltiplos decorators em qualquer ordem
 * ✓ Cada decorator tem responsabilidade única
 * ✓ Fácil adicionar/remover funcionalidades
 * ✓ Alternativa ao subclassing (evita explosão de classes)
 * ✓ Dinâmico - pode configurar em tempo de execução
 * 
 * NOVO DECORATOR (sem modificar existentes):
 * 
 * public class AuthorizationDecorator : ITalentProfileService
 * {
 *     private readonly ITalentProfileService _innerService;
 *     private readonly IAuthorizationService _authService;
 *
 *     public void UpdateTalent(Talentprofile talent)
 *     {
 *         if (!_authService.CanEdit(talent.Id))
 *             throw new UnauthorizedAccessException();
 *
 *         _innerService.UpdateTalent(talent);
 *     }
 * }
 */
