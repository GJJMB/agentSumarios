/**
 * PADRÃO: Observer (Behavioral Pattern)
 * 
 * CONCEITO: Define uma dependência one-to-many entre objetos de forma que
 *          quando um objeto muda de estado, todos os seus observadores
 *          são notificados automaticamente.
 * 
 * CASO DE USO: Eventos, Notificações, Sincronização de estado
 */

using System;
using System.Collections.Generic;
using gestaotalentos.Backend.Models;

namespace gestaotalentos.Backend.Patterns;

// ✓ INTERFACE OBSERVADOR
public interface IJobProposalObserver
{
    void OnProposalCreated(Jobproposal proposal);
    void OnProposalUpdated(Jobproposal proposal);
    void OnProposalDeleted(Jobproposal proposal);
}

// ✓ SUJEITO (Subject) - Notifica observadores
public class JobProposalPublisher
{
    private readonly List<IJobProposalObserver> _observers = new();

    public void Subscribe(IJobProposalObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
            Console.WriteLine($"[Observer] {observer.GetType().Name} subscreveu");
        }
    }

    public void Unsubscribe(IJobProposalObserver observer)
    {
        _observers.Remove(observer);
        Console.WriteLine($"[Observer] {observer.GetType().Name} dessubscreveu");
    }

    public void PublishProposalCreated(Jobproposal proposal)
    {
        Console.WriteLine($"\n[Publisher] Proposta criada: {proposal.Title}");
        foreach (var observer in _observers)
        {
            observer.OnProposalCreated(proposal);
        }
    }

    public void PublishProposalUpdated(Jobproposal proposal)
    {
        Console.WriteLine($"\n[Publisher] Proposta atualizada: {proposal.Title}");
        foreach (var observer in _observers)
        {
            observer.OnProposalUpdated(proposal);
        }
    }

    public void PublishProposalDeleted(Jobproposal proposal)
    {
        Console.WriteLine($"\n[Publisher] Proposta deletada: {proposal.Title}");
        foreach (var observer in _observers)
        {
            observer.OnProposalDeleted(proposal);
        }
    }
}

// ✓ OBSERVADOR 1: Notificação por Email
public class EmailNotificationObserver : IJobProposalObserver
{
    public void OnProposalCreated(Jobproposal proposal)
    {
        Console.WriteLine($"  📧 [EMAIL] Enviando: Nova proposta '{proposal.Title}'");
        // Lógica para enviar email
    }

    public void OnProposalUpdated(Jobproposal proposal)
    {
        Console.WriteLine($"  📧 [EMAIL] Enviando: Proposta '{proposal.Title}' foi atualizada");
    }

    public void OnProposalDeleted(Jobproposal proposal)
    {
        Console.WriteLine($"  📧 [EMAIL] Enviando: Proposta '{proposal.Title}' foi deletada");
    }
}

// ✓ OBSERVADOR 2: Sistema de Logging
public class LoggingObserver : IJobProposalObserver
{
    public void OnProposalCreated(Jobproposal proposal)
    {
        Console.WriteLine($"  📝 [LOG] [CREATE] {DateTime.Now:HH:mm:ss} - {proposal.Title} (ID: {proposal.Id})");
        // Salvar em arquivo de log
    }

    public void OnProposalUpdated(Jobproposal proposal)
    {
        Console.WriteLine($"  📝 [LOG] [UPDATE] {DateTime.Now:HH:mm:ss} - {proposal.Title} (ID: {proposal.Id})");
    }

    public void OnProposalDeleted(Jobproposal proposal)
    {
        Console.WriteLine($"  📝 [LOG] [DELETE] {DateTime.Now:HH:mm:ss} - {proposal.Title} (ID: {proposal.Id})");
    }
}

// ✓ OBSERVADOR 3: Analytics
public class AnalyticsObserver : IJobProposalObserver
{
    private int _proposalsCreated = 0;
    private int _proposalsUpdated = 0;
    private int _proposalsDeleted = 0;

    public void OnProposalCreated(Jobproposal proposal)
    {
        _proposalsCreated++;
        Console.WriteLine($"  📊 [ANALYTICS] Total propostas criadas: {_proposalsCreated}");
    }

    public void OnProposalUpdated(Jobproposal proposal)
    {
        _proposalsUpdated++;
        Console.WriteLine($"  📊 [ANALYTICS] Total propostas atualizadas: {_proposalsUpdated}");
    }

    public void OnProposalDeleted(Jobproposal proposal)
    {
        _proposalsDeleted++;
        Console.WriteLine($"  📊 [ANALYTICS] Total propostas deletadas: {_proposalsDeleted}");
    }

    public void PrintStatistics()
    {
        Console.WriteLine($"\n=== ESTATÍSTICAS ===");
        Console.WriteLine($"Criadas: {_proposalsCreated}");
        Console.WriteLine($"Atualizadas: {_proposalsUpdated}");
        Console.WriteLine($"Deletadas: {_proposalsDeleted}");
    }
}

// ✓ OBSERVADOR 4: Cache Invalidation
public class CacheInvalidationObserver : IJobProposalObserver
{
    public void OnProposalCreated(Jobproposal proposal)
    {
        Console.WriteLine($"  🗑️  [CACHE] Limpando cache de propostas");
        // Invalidar cache
    }

    public void OnProposalUpdated(Jobproposal proposal)
    {
        Console.WriteLine($"  🗑️  [CACHE] Atualizando cache da proposta {proposal.Id}");
    }

    public void OnProposalDeleted(Jobproposal proposal)
    {
        Console.WriteLine($"  🗑️  [CACHE] Removendo do cache proposta {proposal.Id}");
    }
}

/**
 * EXEMPLO DE UTILIZAÇÃO:
 * 
 * public class JobproposalsController : Controller
 * {
 *     private readonly JobProposalPublisher _publisher;
 *     private readonly IRepository<Jobproposal> _repository;
 *
 *     public JobproposalsController(JobProposalPublisher publisher, IRepository<Jobproposal> repository)
 *     {
 *         _publisher = publisher;
 *         _repository = repository;
 *     }
 *
 *     [HttpPost]
 *     public IActionResult Create(Jobproposal proposal)
 *     {
 *         _repository.Add(proposal);
 *         _repository.Save();
 *
 *         // Notificar TODOS os observadores
 *         _publisher.PublishProposalCreated(proposal);
 *
 *         return RedirectToAction("Index");
 *     }
 *
 *     [HttpPost]
 *     public IActionResult Edit(int id, Jobproposal proposal)
 *     {
 *         _repository.Update(proposal);
 *         _repository.Save();
 *
 *         // Notificar observadores
 *         _publisher.PublishProposalUpdated(proposal);
 *
 *         return RedirectToAction("Index");
 *     }
 *
 *     [HttpPost]
 *     public IActionResult Delete(int id)
 *     {
 *         var proposal = _repository.GetById(id);
 *         _repository.Delete(id);
 *         _repository.Save();
 *
 *         // Notificar observadores
 *         _publisher.PublishProposalDeleted(proposal);
 *
 *         return RedirectToAction("Index");
 *     }
 * }
 * 
 * REGISTRO NO Program.cs:
 * 
 * var jobProposalPublisher = new JobProposalPublisher();
 * 
 * // Registar todos os observadores
 * jobProposalPublisher.Subscribe(new EmailNotificationObserver());
 * jobProposalPublisher.Subscribe(new LoggingObserver());
 * jobProposalPublisher.Subscribe(new AnalyticsObserver());
 * jobProposalPublisher.Subscribe(new CacheInvalidationObserver());
 * 
 * builder.Services.AddSingleton(jobProposalPublisher);
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Desacoplamento: Publisher não conhece observadores concretos
 * ✓ Notificações automáticas quando estado muda
 * ✓ Adicionar novos observadores sem modificar código existente
 * ✓ Cada observador tem responsabilidade única
 * ✓ Fácil testar cada observador isoladamente
 * ✓ Escalável para muitos observadores
 * 
 * NOVO OBSERVADOR (sem modificar existentes):
 * 
 * public class SlackNotificationObserver : IJobProposalObserver
 * {
 *     public void OnProposalCreated(Jobproposal proposal)
 *     {
 *         Console.WriteLine($"  💬 [SLACK] Nova proposta: {proposal.Title}");
 *     }
 *     
 *     public void OnProposalUpdated(Jobproposal proposal) { }
 *     public void OnProposalDeleted(Jobproposal proposal) { }
 * }
 * 
 * // Registar
 * jobProposalPublisher.Subscribe(new SlackNotificationObserver());
 */
