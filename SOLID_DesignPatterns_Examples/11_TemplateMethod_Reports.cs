/**
 * PADRÃO: Template Method (Behavioral Pattern)
 * 
 * CONCEITO: Define a estrutura de um algoritmo numa classe base,
 *          deixando os passos específicos para subclasses implementarem.
 * 
 * CASO DE USO: Processos comuns com variações específicas
 */

using System;
using System.Collections.Generic;

namespace gestaotalentos.Backend.Patterns;

// ✓ CLASSE BASE: Define o template (algoritmo)
public abstract class ReportGenerator
{
    // Template Method: Define o algoritmo
    public void GenerateReport()
    {
        Console.WriteLine("\n=== Iniciando Geração de Relatório ===");
        
        PrepareData();
        ValidateData();
        TransformData();
        FormatOutput();
        SaveReport();
        NotifyUsers();
        
        Console.WriteLine("=== Relatório Concluído ===\n");
    }

    // Passos comuns (implementação base)
    protected virtual void PrepareData()
    {
        Console.WriteLine("[Template] Preparando dados...");
    }

    protected virtual void ValidateData()
    {
        Console.WriteLine("[Template] Validando dados...");
    }

    protected virtual void SaveReport()
    {
        Console.WriteLine("[Template] Salvando relatório no disco...");
    }

    protected virtual void NotifyUsers()
    {
        Console.WriteLine("[Template] Notificando utilizadores...");
    }

    // Passos específicos (abstratos - subclasses implementam)
    protected abstract void TransformData();
    protected abstract void FormatOutput();
}

// ✓ IMPLEMENTAÇÃO 1: Relatório de Talentos
public class TalentReportGenerator : ReportGenerator
{
    private List<string> _talents = new() 
    { 
        "João Silva", "Maria Santos", "Pedro Costa" 
    };

    protected override void TransformData()
    {
        Console.WriteLine("[Talent Report] Agregando dados de talentos...");
        Console.WriteLine($"  - Total de talentos: {_talents.Count}");
    }

    protected override void FormatOutput()
    {
        Console.WriteLine("[Talent Report] Formatando em HTML...");
        foreach (var talent in _talents)
        {
            Console.WriteLine($"  📋 {talent}");
        }
    }
}

// ✓ IMPLEMENTAÇÃO 2: Relatório de Propostas de Trabalho
public class JobProposalReportGenerator : ReportGenerator
{
    private Dictionary<string, int> _proposals = new()
    {
        { "Developer C#", 5 },
        { "Designer UI/UX", 3 },
        { "DevOps Engineer", 2 }
    };

    protected override void TransformData()
    {
        Console.WriteLine("[Job Proposal Report] Agregando propostas de trabalho...");
        Console.WriteLine($"  - Total de propostas: {_proposals.Count}");
    }

    protected override void FormatOutput()
    {
        Console.WriteLine("[Job Proposal Report] Formatando em PDF...");
        foreach (var proposal in _proposals)
        {
            Console.WriteLine($"  📌 {proposal.Key}: {proposal.Value} abertas");
        }
    }
}

// ✓ IMPLEMENTAÇÃO 3: Relatório de Análise
public class AnalyticsReportGenerator : ReportGenerator
{
    protected override void PrepareData()
    {
        base.PrepareData();
        Console.WriteLine("[Analytics] Conectando a serviços de analytics...");
    }

    protected override void ValidateData()
    {
        Console.WriteLine("[Analytics] Validando integridade dos dados...");
    }

    protected override void TransformData()
    {
        Console.WriteLine("[Analytics] Calculando estatísticas...");
        Console.WriteLine("  - Utilizadores ativos: 156");
        Console.WriteLine("  - Taxa de conversão: 23.4%");
        Console.WriteLine("  - Tempo médio de sessão: 5m 32s");
    }

    protected override void FormatOutput()
    {
        Console.WriteLine("[Analytics] Formatando com gráficos...");
        Console.WriteLine("  📊 Gráfico 1: Crescimento mensal");
        Console.WriteLine("  📊 Gráfico 2: Distribuição de talentos por skill");
    }

    protected override void NotifyUsers()
    {
        base.NotifyUsers();
        Console.WriteLine("[Analytics] Enviando via email para gerência...");
    }
}

/**
 * EXEMPLO DE UTILIZAÇÃO:
 * 
 * public class ReportsController : Controller
 * {
 *     [HttpGet]
 *     public IActionResult GenerateTalentReport()
 *     {
 *         var generator = new TalentReportGenerator();
 *         generator.GenerateReport();
 *         return Ok("Relatório de talentos gerado");
 *     }
 *
 *     [HttpGet]
 *     public IActionResult GenerateJobProposalReport()
 *     {
 *         var generator = new JobProposalReportGenerator();
 *         generator.GenerateReport();
 *         return Ok("Relatório de propostas gerado");
 *     }
 *
 *     [HttpGet]
 *     public IActionResult GenerateAnalyticsReport()
 *     {
 *         var generator = new AnalyticsReportGenerator();
 *         generator.GenerateReport();
 *         return Ok("Relatório de analytics gerado");
 *     }
 * }
 * 
 * Saída esperada:
 * 
 * === Iniciando Geração de Relatório ===
 * [Template] Preparando dados...
 * [Template] Validando dados...
 * [Talent Report] Agregando dados de talentos...
 *   - Total de talentos: 3
 * [Talent Report] Formatando em HTML...
 *   📋 João Silva
 *   📋 Maria Santos
 *   📋 Pedro Costa
 * [Template] Salvando relatório no disco...
 * [Template] Notificando utilizadores...
 * === Relatório Concluído ===
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Define estrutura comum em classe base
 * ✓ Subclasses implementam passos específicos
 * ✓ Reutiliza código comum
 * ✓ Fácil adicionar novos tipos de relatórios
 * ✓ Garante sequência correta de operações
 * ✓ Reduz duplicação de código
 * 
 * NOVO RELATÓRIO (sem modificar base):
 * 
 * public class SkillsReportGenerator : ReportGenerator
 * {
 *     protected override void TransformData() 
 *     { 
 *         Console.WriteLine("[Skills] Agregando skills..."); 
 *     }
 *     
 *     protected override void FormatOutput() 
 *     { 
 *         Console.WriteLine("[Skills] Formatando matriz de skills..."); 
 *     }
 * }
 */
