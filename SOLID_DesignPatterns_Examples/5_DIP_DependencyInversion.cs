/**
 * PRINCÍPIO: Dependency Inversion Principle (DIP)
 * 
 * CONCEITO: 
 * 1. Módulos de alto nível não devem depender de módulos de baixo nível
 *    Ambos devem depender de abstrações
 * 
 * 2. Abstrações não devem depender de detalhes
 *    Detalhes devem depender de abstrações
 * 
 * APLICAÇÃO NO PROJETO: Usar interfaces ao invés de implementações concretas
 */

using System;
using System.Collections.Generic;
using gestaotalentos.Backend.Models;

namespace gestaotalentos.Backend.Services;

// ❌ MÁ PRÁTICA: Dependência direta de implementação concreta
/*
public class JobProposalService
{
    private readonly PostgresContext _context;  // Depende de implementação concreta!

    public JobProposalService()
    {
        _context = new PostgresContext();  // Criação direta - acoplamento!
    }

    public List<Jobproposal> GetProposals()
    {
        return _context.Jobproposals.ToList();
    }
}

// Problema: 
// - Difícil testar (não pode usar mock)
// - Fortemente acoplado ao PostgresContext
// - Não pode trocar de banco de dados sem modificar código
*/

// ✓ BÃ PRÁTICA: Usar abstrações (Interfaces)

// Interface de abstração - Alto nível
public interface IDataRepository
{
    IEnumerable<Jobproposal> GetAllProposals();
    Jobproposal? GetProposalById(int id);
    void AddProposal(Jobproposal proposal);
    void SaveChanges();
}

// Implementação concreta - Baixo nível (detalhe)
public class PostgresJobProposalRepository : IDataRepository
{
    private readonly PostgresContext _context;

    public PostgresJobProposalRepository(PostgresContext context)
    {
        _context = context;
    }

    public IEnumerable<Jobproposal> GetAllProposals()
    {
        return _context.Jobproposals.ToList();
    }

    public Jobproposal? GetProposalById(int id)
    {
        return _context.Jobproposals.Find(id);
    }

    public void AddProposal(Jobproposal proposal)
    {
        _context.Jobproposals.Add(proposal);
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}

// ✓ Módulo de alto nível: Depende de abstração, não de implementação
public class JobProposalService
{
    private readonly IDataRepository _repository;
    private readonly INotificationChannel _notificationChannel;

    // Injeção de dependência: recebe abstrações
    public JobProposalService(
        IDataRepository repository,
        INotificationChannel notificationChannel)
    {
        _repository = repository;
        _notificationChannel = notificationChannel;
    }

    public IEnumerable<Jobproposal> GetAllProposals()
    {
        return _repository.GetAllProposals();
    }

    public void CreateProposal(Jobproposal proposal)
    {
        // Validações
        if (string.IsNullOrWhiteSpace(proposal.Title))
            throw new ArgumentException("Título obrigatório");

        // Salvar usando abstração
        _repository.AddProposal(proposal);
        _repository.SaveChanges();

        // Notificar usando abstração
        _notificationChannel.Send(
            "admin@example.com",
            $"Nova proposta criada: {proposal.Title}"
        );
    }
}

// ✓ Alternativa: Implementação com MongoDB (sem modificar JobProposalService!)
public class MongoDbJobProposalRepository : IDataRepository
{
    // Implementação com MongoDB
    public IEnumerable<Jobproposal> GetAllProposals()
    {
        Console.WriteLine("[MongoDB] Recuperando todas as propostas");
        return new List<Jobproposal>();
    }

    public Jobproposal? GetProposalById(int id)
    {
        return null;
    }

    public void AddProposal(Jobproposal proposal)
    {
        Console.WriteLine("[MongoDB] Adicionando proposta");
    }

    public void SaveChanges()
    {
        Console.WriteLine("[MongoDB] Salvando alterações");
    }
}

/**
 * EXEMPLO DE UTILIZAÇÃO NO Program.cs:
 * 
 * // Pode escolher qual implementação usar SEM modificar código de alto nível
 * 
 * // Opção 1: PostgreSQL
 * builder.Services.AddScoped<IDataRepository, PostgresJobProposalRepository>();
 * 
 * // Opção 2: MongoDB (apenas mudar uma linha!)
 * // builder.Services.AddScoped<IDataRepository, MongoDbJobProposalRepository>();
 * 
 * builder.Services.AddScoped<JobProposalService>();
 * 
 * // Registar canal de notificação
 * builder.Services.AddScoped<INotificationChannel, EmailNotification>();
 * 
 * NO CONTROLLER:
 * 
 * public class JobproposalsController : Controller
 * {
 *     private readonly JobProposalService _jobProposalService;
 *
 *     public JobproposalsController(JobProposalService jobProposalService)
 *     {
 *         _jobProposalService = jobProposalService;
 *     }
 *
 *     public IActionResult Index()
 *     {
 *         var proposals = _jobProposalService.GetAllProposals();
 *         return View(proposals);
 *     }
 *
 *     [HttpPost]
 *     public IActionResult Create(Jobproposal proposal)
 *     {
 *         _jobProposalService.CreateProposal(proposal);
 *         return RedirectToAction("Index");
 *     }
 * }
 * 
 * TESTES UNITÁRIOS (com mock):
 * 
 * [TestClass]
 * public class JobProposalServiceTests
 * {
 *     [TestMethod]
 *     public void CreateProposal_WithValidData_ShouldNotify()
 *     {
 *         // Arrange
 *         var mockRepository = new Mock<IDataRepository>();
 *         var mockNotification = new Mock<INotificationChannel>();
 *         var service = new JobProposalService(mockRepository.Object, mockNotification.Object);
 *
 *         var proposal = new Jobproposal { Title = "Test", Description = "Test Desc" };
 *
 *         // Act
 *         service.CreateProposal(proposal);
 *
 *         // Assert
 *         mockRepository.Verify(r => r.AddProposal(It.IsAny<Jobproposal>()), Times.Once);
 *         mockNotification.Verify(n => n.Send(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
 *     }
 * }
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Alto nível (JobProposalService) não depende de baixo nível (PostgresContext)
 * ✓ Ambos dependem de abstrações (IDataRepository, INotificationChannel)
 * ✓ Fácil trocar implementações (PostgreSQL ↔ MongoDB)
 * ✓ Testável com mocks
 * ✓ Injeção de dependência via construtor
 * ✓ Baixo acoplamento
 * ✓ Alta coesão
 * ✓ Segue os outros princípios SOLID
 */
