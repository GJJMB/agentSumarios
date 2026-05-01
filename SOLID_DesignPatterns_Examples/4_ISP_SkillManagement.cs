/**
 * PRINCÍPIO: Interface Segregation Principle (ISP)
 * 
 * CONCEITO: Muitas interfaces específicas são melhor do que uma interface genérica.
 *          Clientes não devem ser obrigados a depender de interfaces que não usam.
 * 
 * PROBLEMA: Uma interface grande força implementadores a implementar métodos desnecessários.
 * 
 * SOLUÇÃO: Dividir em interfaces pequenas e focadas
 */

using System;
using System.Collections.Generic;

namespace gestaotalentos.Backend.Services;

// ❌ MÁ PRÁTICA: Interface muito grande
/*
public interface ISkillManager
{
    void CreateSkill(string name);
    void UpdateSkill(int id, string name);
    void DeleteSkill(int id);
    List<Skill> GetAllSkills();
    
    void AssignSkillToTalent(int talentId, int skillId);
    void RemoveSkillFromTalent(int talentId, int skillId);
    List<Skill> GetTalentSkills(int talentId);
    
    void GenerateSkillReport();
    void ExportSkillsToExcel();
    void ImportSkillsFromCsv(string filePath);
    
    void AnalyzeSkillGaps();
    void RecommendSkills(int talentId);
}

// Problema: Uma classe que só quer criar skills é obrigada a implementar export/import
public class BasicSkillService : ISkillManager
{
    public void CreateSkill(string name) { /* ... */ }
    public void UpdateSkill(int id, string name) { /* ... */ }
    public void DeleteSkill(int id) { /* ... */ }
    public List<Skill> GetAllSkills() { /* ... */ }
    
    // Obrigada a implementar, mas não usa!
    public void AssignSkillToTalent(int talentId, int skillId) 
        => throw new NotImplementedException();
    public void RemoveSkillFromTalent(int talentId, int skillId) 
        => throw new NotImplementedException();
    public List<Skill> GetTalentSkills(int talentId) 
        => throw new NotImplementedException();
    public void GenerateSkillReport() 
        => throw new NotImplementedException();
    public void ExportSkillsToExcel() 
        => throw new NotImplementedException();
    public void ImportSkillsFromCsv(string filePath) 
        => throw new NotImplementedException();
    public void AnalyzeSkillGaps() 
        => throw new NotImplementedException();
    public void RecommendSkills(int talentId) 
        => throw new NotImplementedException();
}
*/

// ✓ BÃ PRÁTICA: Interfaces segregadas e focadas

// Interface 1: Apenas CRUD básico de Skills
public interface ISkillRepository
{
    void CreateSkill(string name);
    void UpdateSkill(int id, string name);
    void DeleteSkill(int id);
    List<Skill> GetAllSkills();
    Skill? GetSkillById(int id);
}

// Interface 2: Apenas atribuição de skills a talentos
public interface ISkillAssignment
{
    void AssignSkillToTalent(int talentId, int skillId);
    void RemoveSkillFromTalent(int talentId, int skillId);
    List<Skill> GetTalentSkills(int talentId);
}

// Interface 3: Apenas relatórios e análises
public interface ISkillAnalytics
{
    void GenerateSkillReport();
    void AnalyzeSkillGaps();
    List<Skill> RecommendSkills(int talentId);
}

// Interface 4: Apenas import/export
public interface ISkillImportExport
{
    void ExportSkillsToExcel(string filePath);
    void ImportSkillsFromCsv(string filePath);
}

// ✓ Implementações específicas - cada uma implementa APENAS o que precisa

public class SkillRepository : ISkillRepository
{
    public void CreateSkill(string name) 
    {
        Console.WriteLine($"[Skill Repository] Criando skill: {name}");
    }

    public void UpdateSkill(int id, string name) 
    {
        Console.WriteLine($"[Skill Repository] Atualizando skill {id}: {name}");
    }

    public void DeleteSkill(int id) 
    {
        Console.WriteLine($"[Skill Repository] Deletando skill {id}");
    }

    public List<Skill> GetAllSkills() 
    {
        return new List<Skill>();
    }

    public Skill? GetSkillById(int id) 
    {
        return null;
    }
}

public class SkillAssignmentService : ISkillAssignment
{
    public void AssignSkillToTalent(int talentId, int skillId) 
    {
        Console.WriteLine($"[Skill Assignment] Atribuindo skill {skillId} ao talento {talentId}");
    }

    public void RemoveSkillFromTalent(int talentId, int skillId) 
    {
        Console.WriteLine($"[Skill Assignment] Removendo skill {skillId} do talento {talentId}");
    }

    public List<Skill> GetTalentSkills(int talentId) 
    {
        return new List<Skill>();
    }
}

public class SkillAnalyticsService : ISkillAnalytics
{
    public void GenerateSkillReport() 
    {
        Console.WriteLine("[Skill Analytics] Gerando relatório de skills");
    }

    public void AnalyzeSkillGaps() 
    {
        Console.WriteLine("[Skill Analytics] Analisando gaps de skills");
    }

    public List<Skill> RecommendSkills(int talentId) 
    {
        Console.WriteLine($"[Skill Analytics] Recomendando skills para talento {talentId}");
        return new List<Skill>();
    }
}

public class SkillImportExportService : ISkillImportExport
{
    public void ExportSkillsToExcel(string filePath) 
    {
        Console.WriteLine($"[Skill Import/Export] Exportando skills para {filePath}");
    }

    public void ImportSkillsFromCsv(string filePath) 
    {
        Console.WriteLine($"[Skill Import/Export] Importando skills de {filePath}");
    }
}

// Classe auxiliar
public class Skill { }

/**
 * EXEMPLO DE UTILIZAÇÃO NO Program.cs:
 * 
 * // Cada serviço registado com sua interface específica
 * builder.Services.AddScoped<ISkillRepository, SkillRepository>();
 * builder.Services.AddScoped<ISkillAssignment, SkillAssignmentService>();
 * builder.Services.AddScoped<ISkillAnalytics, SkillAnalyticsService>();
 * builder.Services.AddScoped<ISkillImportExport, SkillImportExportService>();
 * 
 * NO CONTROLLER:
 * 
 * public class SkillsController : Controller
 * {
 *     private readonly ISkillRepository _skillRepository;
 *     private readonly ISkillAssignment _skillAssignment;
 *
 *     public SkillsController(
 *         ISkillRepository skillRepository,
 *         ISkillAssignment skillAssignment)
 *     {
 *         _skillRepository = skillRepository;
 *         _skillAssignment = skillAssignment;
 *     }
 *
 *     public IActionResult Index()
 *     {
 *         // Apenas usa ISkillRepository
 *         var skills = _skillRepository.GetAllSkills();
 *         return View(skills);
 *     }
 *
 *     [HttpPost]
 *     public IActionResult AssignToTalent(int talentId, int skillId)
 *     {
 *         // Apenas usa ISkillAssignment
 *         _skillAssignment.AssignSkillToTalent(talentId, skillId);
 *         return RedirectToAction("Index");
 *     }
 * }
 * 
 * SERVIÇO DE RELATÓRIO (apenas usa analytics):
 * 
 * public class ReportService
 * {
 *     private readonly ISkillAnalytics _analytics;
 *
 *     public ReportService(ISkillAnalytics analytics)
 *     {
 *         _analytics = analytics;
 *     }
 *
 *     public void GenerateMonthlyReport()
 *     {
 *         _analytics.GenerateSkillReport();
 *         _analytics.AnalyzeSkillGaps();
 *     }
 * }
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Cada classe implementa apenas interfaces que usa
 * ✓ Não há métodos "fake" que lançam NotImplementedException
 * ✓ Fácil testar (mock apenas o que precisa)
 * ✓ Baixo acoplamento entre componentes
 * ✓ Componentes reutilizáveis
 * ✓ Novo cliente que só precisa analytics não precisa de repository
 * ✓ Segue Single Responsibility Principle
 */
