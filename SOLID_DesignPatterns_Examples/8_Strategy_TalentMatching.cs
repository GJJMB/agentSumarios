/**
 * PADRÃO: Strategy (Behavioral Pattern)
 * 
 * CONCEITO: Define uma família de algoritmos, encapsula cada um,
 *          e torna-os intercambiáveis.
 * 
 * CASO DE USO: Diferentes algoritmos de cálculo, ordenação, processamento
 */

using System;
using System.Collections.Generic;
using System.Linq;
using gestaotalentos.Backend.Models;

namespace gestaotalentos.Backend.Patterns;

// ✓ INTERFACE ESTRATÉGIA: Define o contrato comum
public interface ITalentMatchingStrategy
{
    double CalculateScore(Talentprofile talent, Jobproposal proposal);
    string GetStrategyName();
}

// ✓ ESTRATÉGIA 1: Baseado em Skills (exato)
public class SkillBasedStrategy : ITalentMatchingStrategy
{
    public double CalculateScore(Talentprofile talent, Jobproposal proposal)
    {
        if (talent.Talentskills == null || proposal.Jobproposalskills == null)
            return 0;

        // Contar skills que o talento tem que são pedidas
        var matchedSkills = talent.Talentskills
            .Where(ts => proposal.Jobproposalskills
                .Any(jps => jps.Skillid == ts.Skillid))
            .Count();

        // Percentagem de skills requeridas que o talento tem
        double percentage = proposal.Jobproposalskills.Count > 0
            ? (double)matchedSkills / proposal.Jobproposalskills.Count * 100
            : 0;

        return percentage;
    }

    public string GetStrategyName() => "Skill-Based Matching";
}

// ✓ ESTRATÉGIA 2: Baseada em Experiência
public class ExperienceBasedStrategy : ITalentMatchingStrategy
{
    public double CalculateScore(Talentprofile talent, Jobproposal proposal)
    {
        if (talent.Experiences == null)
            return 0;

        // Buscar experiência com keyword similar ao job
        var relevantExperiences = talent.Experiences
            .Where(e => e.Position?.Contains(proposal.Title, StringComparison.OrdinalIgnoreCase) ?? false
                     || e.Description?.Contains(proposal.Description, StringComparison.OrdinalIgnoreCase) ?? false)
            .Count();

        // Anos de experiência
        var yearsOfExperience = talent.Experiences
            .Where(e => e.Enddate > DateTime.Now)
            .Select(e => (e.Enddate - e.Startdate).Days / 365)
            .Sum();

        double score = (relevantExperiences * 25) + (yearsOfExperience * 5);
        return Math.Min(score, 100); // Máximo 100
    }

    public string GetStrategyName() => "Experience-Based Matching";
}

// ✓ ESTRATÉGIA 3: Algoritmo Combinado (Híbrido)
public class HybridStrategy : ITalentMatchingStrategy
{
    private readonly ITalentMatchingStrategy _skillStrategy;
    private readonly ITalentMatchingStrategy _experienceStrategy;

    public HybridStrategy()
    {
        _skillStrategy = new SkillBasedStrategy();
        _experienceStrategy = new ExperienceBasedStrategy();
    }

    public double CalculateScore(Talentprofile talent, Jobproposal proposal)
    {
        // Combinar: 60% skills, 40% experiência
        double skillScore = _skillStrategy.CalculateScore(talent, proposal);
        double experienceScore = _experienceStrategy.CalculateScore(talent, proposal);

        return (skillScore * 0.6) + (experienceScore * 0.4);
    }

    public string GetStrategyName() => "Hybrid Matching (60% Skills + 40% Experience)";
}

// ✓ CONTEXTO: Usa a estratégia
public class TalentMatcher
{
    private ITalentMatchingStrategy _strategy;

    public TalentMatcher(ITalentMatchingStrategy strategy)
    {
        SetStrategy(strategy);
    }

    public void SetStrategy(ITalentMatchingStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        Console.WriteLine($"[Strategy] Usando: {_strategy.GetStrategyName()}");
    }

    public double MatchTalentToProposal(Talentprofile talent, Jobproposal proposal)
    {
        return _strategy.CalculateScore(talent, proposal);
    }

    public List<(Talentprofile talent, double score)> RankTalents(
        List<Talentprofile> talents,
        Jobproposal proposal)
    {
        return talents
            .Select(t => (t, MatchTalentToProposal(t, proposal)))
            .OrderByDescending(x => x.score)
            .ToList();
    }
}

/**
 * EXEMPLO DE UTILIZAÇÃO:
 * 
 * public class JobproposalsController : Controller
 * {
 *     private readonly TalentMatcher _talentMatcher;
 *
 *     public JobproposalsController()
 *     {
 *         // Pode criar matcher com diferentes estratégias
 *         // Estratégia 1: Apenas skills
 *         _talentMatcher = new TalentMatcher(new SkillBasedStrategy());
 *     }
 *
 *     public IActionResult RecommendTalents(int proposalId)
 *     {
 *         var proposal = _context.Jobproposals.Find(proposalId);
 *         var talents = _context.Talentprofiles.ToList();
 *
 *         // Usar estratégia
 *         var recommendations = _talentMatcher.RankTalents(talents, proposal);
 *
 *         return View(recommendations);
 *     }
 *
 *     public IActionResult RecommendTalentsAdvanced(int proposalId)
 *     {
 *         var proposal = _context.Jobproposals.Find(proposalId);
 *         var talents = _context.Talentprofiles.ToList();
 *
 *         // Trocar estratégia em runtime
 *         _talentMatcher.SetStrategy(new HybridStrategy());
 *
 *         var recommendations = _talentMatcher.RankTalents(talents, proposal);
 *
 *         return View(recommendations);
 *     }
 * }
 * 
 * REGISTRO NO Program.cs:
 * 
 * builder.Services.AddScoped<ITalentMatchingStrategy, SkillBasedStrategy>();
 * builder.Services.AddScoped<TalentMatcher>();
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Diferentes algoritmos isolados em classes separadas
 * ✓ Trocar algoritmos em runtime (SetStrategy)
 * ✓ Fácil testar cada estratégia
 * ✓ Fácil adicionar novas estratégias
 * ✓ Não modificar código existente (OCP)
 * ✓ Reduz if/else complexos
 * 
 * EXEMPLO DE NOVA ESTRATÉGIA (sem modificar existentes):
 * 
 * public class LocationBasedStrategy : ITalentMatchingStrategy
 * {
 *     public double CalculateScore(Talentprofile talent, Jobproposal proposal)
 *     {
 *         // Calcular similaridade de localização
 *         return talent.Location == proposal.Location ? 100 : 0;
 *     }
 *     public string GetStrategyName() => "Location-Based Matching";
 * }
 */
