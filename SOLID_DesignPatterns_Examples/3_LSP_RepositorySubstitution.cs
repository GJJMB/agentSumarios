/**
 * PRINCÍPIO: Liskov Substitution Principle (LSP)
 * 
 * CONCEITO: Objetos de uma classe derivada devem poder substituir objetos da classe base
 *          sem quebrar o funcionamento do programa.
 * 
 * REGRA: Se classe B é subclasse de classe A, podemos substituir A por B sem quebrar o programa.
 * 
 * NO PROJETO: O Repository genérico já implementa bem isto, mas vamos melhorar com
 * variações especializadas que mantêm o contrato.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using gestaotalentos.Backend.Models;
using gestaotalentos.Backend.Repositories.Interfaces;

namespace gestaotalentos.Backend.Repositories;

// ✓ INTERFACE BASE: Define o contrato
public interface IGenericRepository<T> where T : class
{
    IEnumerable<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);
    void Save();
}

// ✓ IMPLEMENTAÇÃO BASE: Repository genérico (já existe no projeto)
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly PostgresContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(PostgresContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public virtual IEnumerable<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public virtual T? GetById(int id)
    {
        return _dbSet.Find(id);
    }

    public virtual void Add(T entity)
    {
        _dbSet.Add(entity);
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Delete(int id)
    {
        var entity = _dbSet.Find(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
        }
    }

    public virtual void Save()
    {
        _context.SaveChanges();
    }
}

// ✓ IMPLEMENTAÇÃO DERIVADA 1: ClientRepository (respeita contrato)
public class ClientRepository : GenericRepository<Client>
{
    public ClientRepository(PostgresContext context) : base(context) { }

    // Método adicional específico (não quebra contrato)
    public IEnumerable<Client> GetClientsByUser(int userId)
    {
        return _context.Clients.Where(c => c.Userid == userId).ToList();
    }

    // ✓ Sobrepõe método mantendo contrato
    public override IEnumerable<Client> GetAll()
    {
        // Pode adicionar lógica específica (ex: logging, caching)
        Console.WriteLine("ClientRepository: Recuperando todos os clientes");
        return base.GetAll();
    }
}

// ✓ IMPLEMENTAÇÃO DERIVADA 2: TalentProfileRepository (respeita contrato)
public class TalentProfileRepository : GenericRepository<Talentprofile>
{
    public TalentProfileRepository(PostgresContext context) : base(context) { }

    // Método adicional específico
    public IEnumerable<Talentprofile> GetProfilesBySkill(int skillId)
    {
        return _context.Talentprofiles
            .Where(t => t.Talentskills.Any(ts => ts.Skillid == skillId))
            .ToList();
    }

    public override void Delete(int id)
    {
        // Pode adicionar validações específicas
        var profile = GetById(id);
        if (profile != null && profile.Talentskills.Count == 0)
        {
            base.Delete(id);
        }
        else
        {
            throw new InvalidOperationException("Não pode deletar perfil com skills associadas");
        }
    }
}

// ✓ IMPLEMENTAÇÃO DERIVADA 3: JobProposalRepository
public class JobProposalRepository : GenericRepository<Jobproposal>
{
    public JobProposalRepository(PostgresContext context) : base(context) { }

    public IEnumerable<Jobproposal> GetActiveProposals()
    {
        return _context.Jobproposals.Where(jp => jp.Status == "Active").ToList();
    }
}

/**
 * EXEMPLO DE UTILIZAÇÃO:
 * 
 * Todas estas classes podem ser usadas de forma intercambiável onde IGenericRepository<T> é esperado:
 * 
 * public class ProposalService
 * {
 *     private readonly IGenericRepository<Jobproposal> _jobProposalRepo;
 *
 *     public ProposalService(IGenericRepository<Jobproposal> repository)
 *     {
 *         _jobProposalRepo = repository;
 *     }
 *
 *     public void ProcessProposals()
 *     {
 *         // Funciona com JobProposalRepository
 *         var proposals = _jobProposalRepo.GetAll();
 *         foreach (var proposal in proposals)
 *         {
 *             // ... processar ...
 *         }
 *     }
 * }
 * 
 * // No Program.cs, pode usar qualquer uma:
 * builder.Services.AddScoped<IGenericRepository<Jobproposal>, JobProposalRepository>();
 * builder.Services.AddScoped<IGenericRepository<Client>, ClientRepository>();
 * builder.Services.AddScoped<IGenericRepository<Talentprofile>, TalentProfileRepository>();
 * 
 * NO CONTROLLER:
 * 
 * public class ClientsController : Controller
 * {
 *     private readonly IGenericRepository<Client> _repository;
 *
 *     public ClientsController(IGenericRepository<Client> repository)
 *     {
 *         _repository = repository;
 *     }
 *
 *     public IActionResult Index()
 *     {
 *         // Funciona com qualquer implementação de IGenericRepository<Client>
 *         var clients = _repository.GetAll();
 *         return View(clients);
 *     }
 * }
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Qualquer implementação de IGenericRepository<T> pode substituir outra
 * ✓ Código cliente não precisa saber qual implementação concreta está usando
 * ✓ Fácil testar com mocks
 * ✓ Adicionar novas repositories especializadas sem quebrar código existente
 * ✓ Permite herança e especialização mantendo contrato
 * ✓ Polimorfismo em ação
 */
