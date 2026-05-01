/**
 * PADRÃO: Adapter (Structural Pattern)
 * 
 * CONCEITO: Converte a interface de uma classe em outra interface que o cliente
 *          espera. Permite que classes com interfaces incompatíveis trabalhem juntas.
 * 
 * CASO DE USO: Integração com APIs externas, compatibilidade entre sistemas
 */

using System;
using System.Collections.Generic;

namespace gestaotalentos.Backend.Patterns;

// ✓ INTERFACE ESPERADA pelo sistema
public interface IExternalJobSource
{
    List<ExternalJobListing> FetchJobs();
}

// ✓ MODELO DE DADOS DO SISTEMA
public class ExternalJobListing
{
    public string Title { get; set; }
    public string Company { get; set; }
    public string Description { get; set; }
    public decimal Salary { get; set; }
}

// ❌ API EXTERNA 1: LinkedIn (interface diferente)
public class LinkedInAPI
{
    public List<LinkedInJob> GetAvailablePositions()
    {
        // Simula dados da API do LinkedIn
        return new List<LinkedInJob>
        {
            new LinkedInJob 
            { 
                Position = "C# Developer", 
                Employer = "TechCorp", 
                Details = "Senior developer needed",
                SalaryRange = "4000-6000"
            },
            new LinkedInJob 
            { 
                Position = "Frontend Engineer", 
                Employer = "WebStudio", 
                Details = "React expert required",
                SalaryRange = "3000-5000"
            }
        };
    }
}

public class LinkedInJob
{
    public string Position { get; set; }
    public string Employer { get; set; }
    public string Details { get; set; }
    public string SalaryRange { get; set; }
}

// ❌ API EXTERNA 2: GitHub Jobs (interface diferente)
public class GitHubJobsAPI
{
    public GitHubJobsResponse QueryJobs(string query)
    {
        // Simula dados da API do GitHub Jobs
        return new GitHubJobsResponse
        {
            Results = new List<GitHubJob>
            {
                new GitHubJob
                {
                    JobTitle = "DevOps Engineer",
                    CompanyName = "CloudServices Inc",
                    JobDescription = "Kubernetes expert",
                    CompensationMin = 5000,
                    CompensationMax = 7000
                }
            }
        };
    }
}

public class GitHubJobsResponse
{
    public List<GitHubJob> Results { get; set; }
}

public class GitHubJob
{
    public string JobTitle { get; set; }
    public string CompanyName { get; set; }
    public string JobDescription { get; set; }
    public decimal CompensationMin { get; set; }
    public decimal CompensationMax { get; set; }
}

// ✓ ADAPTER 1: Adapta LinkedIn para interface esperada
public class LinkedInAdapter : IExternalJobSource
{
    private readonly LinkedInAPI _linkedInAPI;

    public LinkedInAdapter(LinkedInAPI linkedInAPI)
    {
        _linkedInAPI = linkedInAPI;
    }

    public List<ExternalJobListing> FetchJobs()
    {
        var linkedInJobs = _linkedInAPI.GetAvailablePositions();
        var adaptedJobs = new List<ExternalJobListing>();

        foreach (var job in linkedInJobs)
        {
            // Adaptar dados do LinkedIn para formato esperado
            adaptedJobs.Add(new ExternalJobListing
            {
                Title = job.Position,
                Company = job.Employer,
                Description = job.Details,
                Salary = ParseSalary(job.SalaryRange)
            });
        }

        Console.WriteLine($"[LinkedInAdapter] {adaptedJobs.Count} ofertas adaptadas");
        return adaptedJobs;
    }

    private decimal ParseSalary(string range)
    {
        // Extrai o valor mínimo do range
        var parts = range.Split('-');
        if (decimal.TryParse(parts[0].Replace("€", "").Trim(), out var salary))
            return salary;
        return 0;
    }
}

// ✓ ADAPTER 2: Adapta GitHub Jobs para interface esperada
public class GitHubJobsAdapter : IExternalJobSource
{
    private readonly GitHubJobsAPI _gitHubAPI;

    public GitHubJobsAdapter(GitHubJobsAPI gitHubAPI)
    {
        _gitHubAPI = gitHubAPI;
    }

    public List<ExternalJobListing> FetchJobs()
    {
        var response = _gitHubAPI.QueryJobs("developer");
        var adaptedJobs = new List<ExternalJobListing>();

        foreach (var job in response.Results)
        {
            // Adaptar dados do GitHub para formato esperado
            adaptedJobs.Add(new ExternalJobListing
            {
                Title = job.JobTitle,
                Company = job.CompanyName,
                Description = job.JobDescription,
                Salary = job.CompensationMin // ou média
            });
        }

        Console.WriteLine($"[GitHubAdapter] {adaptedJobs.Count} ofertas adaptadas");
        return adaptedJobs;
    }
}

// ✓ CLIENTE: Não precisa conhecer APIs específicas
public class JobAggregationService
{
    private readonly List<IExternalJobSource> _jobSources;

    public JobAggregationService(List<IExternalJobSource> jobSources)
    {
        _jobSources = jobSources;
    }

    public List<ExternalJobListing> GetAllJobs()
    {
        var allJobs = new List<ExternalJobListing>();

        foreach (var source in _jobSources)
        {
            try
            {
                var jobs = source.FetchJobs();
                allJobs.AddRange(jobs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Erro ao buscar ofertas: {ex.Message}");
            }
        }

        return allJobs;
    }

    public void DisplayJobs()
    {
        var jobs = GetAllJobs();
        Console.WriteLine($"\n=== Total de Ofertas: {jobs.Count} ===\n");

        foreach (var job in jobs)
        {
            Console.WriteLine($"Posição: {job.Title}");
            Console.WriteLine($"Empresa: {job.Company}");
            Console.WriteLine($"Descrição: {job.Description}");
            Console.WriteLine($"Salário base: €{job.Salary}");
            Console.WriteLine("---");
        }
    }
}

/**
 * EXEMPLO DE UTILIZAÇÃO:
 * 
 * NO Program.cs:
 * 
 * var linkedInAPI = new LinkedInAPI();
 * var gitHubAPI = new GitHubJobsAPI();
 * 
 * var jobSources = new List<IExternalJobSource>
 * {
 *     new LinkedInAdapter(linkedInAPI),
 *     new GitHubJobsAdapter(gitHubAPI)
 * };
 * 
 * var aggregationService = new JobAggregationService(jobSources);
 * builder.Services.AddSingleton(aggregationService);
 * 
 * NO CONTROLLER:
 * 
 * public class JobsController : Controller
 * {
 *     private readonly JobAggregationService _jobAggregation;
 *
 *     public JobsController(JobAggregationService jobAggregation)
 *     {
 *         _jobAggregation = jobAggregation;
 *     }
 *
 *     public IActionResult Index()
 *     {
 *         // Sistema interno não precisa saber de APIs externas
 *         var jobs = _jobAggregation.GetAllJobs();
 *         return View(jobs);
 *     }
 * }
 * 
 * Saída esperada:
 * [LinkedInAdapter] 2 ofertas adaptadas
 * [GitHubAdapter] 1 ofertas adaptadas
 * 
 * === Total de Ofertas: 3 ===
 * 
 * Posição: C# Developer
 * Empresa: TechCorp
 * Descrição: Senior developer needed
 * Salário base: €4000
 * ...
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Integra APIs externas com interfaces diferentes
 * ✓ Cliente não conhece detalhes das APIs externas
 * ✓ Fácil adicionar novas fontes de dados
 * ✓ Isolamento de mudanças nas APIs externas
 * ✓ Reutilizável
 * ✓ Segue Interface Segregation Principle
 * 
 * NOVO ADAPTER (sem modificar existentes):
 * 
 * public class IndeedJobsAdapter : IExternalJobSource
 * {
 *     private readonly IndeedAPI _indeedAPI;
 *
 *     public List<ExternalJobListing> FetchJobs()
 *     {
 *         var indeedJobs = _indeedAPI.Search("developer");
 *         return indeedJobs.Select(j => new ExternalJobListing
 *         {
 *             Title = j.Title,
 *             Company = j.Company,
 *             Description = j.Description,
 *             Salary = j.Salary
 *         }).ToList();
 *     }
 * }
 */
