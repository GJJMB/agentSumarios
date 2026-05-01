# RELATÓRIO: Princípios SOLID e Padrões GoF no Projeto GestãoTalentos

## 📋 Índice
1. [Introdução](#introdução)
2. [Princípios SOLID](#princípios-solid)
3. [Padrões de Design GoF](#padrões-de-design-gof)
4. [Sumário de Implementações](#sumário-de-implementações)
5. [Conclusões](#conclusões)

---

## Introdução

Este relatório documenta a aplicação de **Princípios SOLID** e **Padrões de Design Gang of Four (GoF)** no projeto **GestãoTalentos**, um sistema de gestão de talentos e propostas de trabalho desenvolvido em C# com ASP.NET Core.

### Objetivos
- Melhorar a qualidade do código através de princípios de engenharia de software
- Facilitar manutenção, testes e extensão do sistema
- Documentar padrões utilizados para facilitar compreensão do código
- Proporcionar exemplos práticos e reutilizáveis

---

## Princípios SOLID

### 1. Single Responsibility Principle (SRP)

**Conceito:** Uma classe deve ter uma única razão para mudar (uma única responsabilidade).

**Arquivo:** `1_SRP_UserValidation.cs`

#### Problema Identificado
No `AuthController` original, havia múltiplas responsabilidades:
- Validação de dados de utilizador
- Hash e verificação de passwords
- Gestão de sessões
- Autenticação

#### Solução Implementada
Separação em classes especializadas:
- `UserValidator`: Apenas validação de username, password e email
- `PasswordHasher`: Apenas hash e verificação de passwords
- `AuthenticationService`: Apenas lógica de autenticação

#### Benefícios
✓ Cada classe tem uma única razão para mudar  
✓ Fácil testar componentes isoladamente  
✓ Reutilizável em diferentes contextos  
✓ Mudanças em validação não afetam autenticação  

#### Código de Exemplo
```csharp
public class UserValidator
{
    public ValidationResult ValidateUsername(string username) { ... }
    public ValidationResult ValidatePassword(string password) { ... }
    public ValidationResult ValidateEmail(string email) { ... }
}

public class PasswordHasher
{
    public string HashPassword(string password) { ... }
    public bool VerifyPassword(string password, string hash) { ... }
}
```

---

### 2. Open/Closed Principle (OCP)

**Conceito:** Uma classe deve estar ABERTA para extensão mas FECHADA para modificação.

**Arquivo:** `2_OCP_NotificationService.cs`

#### Problema Identificado
Se fossem necessários novos canais de notificação (SMS, WhatsApp, Push), o código existente teria de ser modificado.

#### Solução Implementada
Criação de interface `INotificationChannel` com múltiplas implementações:
- `EmailNotification`
- `SmsNotification`
- `PushNotification`
- `WebSocketNotification` (extensível)

#### Benefícios
✓ Adicionar novos canais sem modificar código existente  
✓ Implementações concretas isoladas  
✓ Fácil testar cada canal  
✓ Segue padrão Strategy  

#### Código de Exemplo
```csharp
public interface INotificationChannel
{
    void Send(string recipient, string message);
    bool IsAvailable();
}

public class NotificationService
{
    private readonly List<INotificationChannel> _channels;
    
    public void NotifyUser(string recipient, string message)
    {
        foreach (var channel in _channels)
        {
            channel.Send(recipient, message);
        }
    }
}
```

---

### 3. Liskov Substitution Principle (LSP)

**Conceito:** Objetos de uma classe derivada devem poder substituir objetos da classe base sem quebrar o programa.

**Arquivo:** `3_LSP_RepositorySubstitution.cs`

#### Problema Identificado
Necessidade de diferentes implementações de repositório (ClientRepository, TalentProfileRepository, etc.) mantendo contrato comum.

#### Solução Implementada
- Interface `IGenericRepository<T>` define contrato
- Classes derivadas (`ClientRepository`, `TalentProfileRepository`, `JobProposalRepository`) mantêm contrato
- Podem ser substituídas intercambiavelmente

#### Benefícios
✓ Qualquer implementação pode substituir outra  
✓ Código cliente não sabe qual implementação usa  
✓ Fácil testar com mocks  
✓ Polimorfismo em ação  

#### Código de Exemplo
```csharp
public interface IGenericRepository<T> where T : class
{
    IEnumerable<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);
    void Save();
}

// Qualquer uma pode substituir a outra
public class ClientRepository : GenericRepository<Client> { }
public class TalentProfileRepository : GenericRepository<Talentprofile> { }
```

---

### 4. Interface Segregation Principle (ISP)

**Conceito:** Muitas interfaces específicas são melhor do que uma interface genérica. Clientes não devem depender de interfaces que não usam.

**Arquivo:** `4_ISP_SkillManagement.cs`

#### Problema Identificado
Interface grande `ISkillManager` com métodos desnecessários para cada implementação.

#### Solução Implementada
Dividir em interfaces pequenas e focadas:
- `ISkillRepository`: CRUD de skills
- `ISkillAssignment`: Atribuição de skills a talentos
- `ISkillAnalytics`: Relatórios e análises
- `ISkillImportExport`: Import/export de dados

#### Benefícios
✓ Cada classe implementa apenas interfaces que usa  
✓ Sem métodos "fake" que lançam NotImplementedException  
✓ Fácil testar (mock apenas o necessário)  
✓ Baixo acoplamento  

#### Código de Exemplo
```csharp
public interface ISkillRepository
{
    void CreateSkill(string name);
    void UpdateSkill(int id, string name);
    List<Skill> GetAllSkills();
}

public interface ISkillAnalytics
{
    void GenerateSkillReport();
    void AnalyzeSkillGaps();
}

// Um serviço apenas de relatório não precisa implementar CRUD
public class SkillAnalyticsService : ISkillAnalytics { }
```

---

### 5. Dependency Inversion Principle (DIP)

**Conceito:** Módulos de alto nível não devem depender de módulos de baixo nível. Ambos devem depender de abstrações.

**Arquivo:** `5_DIP_DependencyInversion.cs`

#### Problema Identificado
Acoplamento direto a `PostgresContext` em serviços de alto nível.

#### Solução Implementada
- Interface `IDataRepository` para abstração
- `PostgresJobProposalRepository` implementa a interface
- `JobProposalService` depende de interface, não de implementação
- Possibilidade de trocar `PostgreSQL` por `MongoDB` sem modificar serviço

#### Benefícios
✓ Desacoplamento de alto/baixo nível  
✓ Fácil trocar implementações (PostgreSQL ↔ MongoDB)  
✓ Testável com mocks  
✓ Injeção de dependência via construtor  

#### Código de Exemplo
```csharp
public interface IDataRepository
{
    IEnumerable<Jobproposal> GetAllProposals();
    void AddProposal(Jobproposal proposal);
}

public class JobProposalService
{
    private readonly IDataRepository _repository;
    
    public JobProposalService(IDataRepository repository)
    {
        _repository = repository;  // Depende de interface
    }
}

// Pode trocar implementação sem modificar serviço
builder.Services.AddScoped<IDataRepository, PostgresJobProposalRepository>();
// ou
builder.Services.AddScoped<IDataRepository, MongoDbJobProposalRepository>();
```

---

## Padrões de Design GoF

### 6. Singleton

**Arquivo:** `6_Singleton_LoggerCache.cs`

**Conceito:** Garante uma única instância de uma classe e fornece acesso global.

**Casos de Uso:**
- `LoggerSingleton`: Sistema de logging centralizado
- `CacheManager`: Cache compartilhado em toda aplicação
- `DatabaseConnection`: Conexão única ao banco de dados

#### Implementação
```csharp
public sealed class LoggerSingleton
{
    private static readonly LoggerSingleton _instance = new();
    private static LoggerSingleton Instance => _instance;
    
    private LoggerSingleton() { }
    
    public void Log(string message) { ... }
}

// Uso
LoggerSingleton.Instance.Log("Aplicação iniciada");
```

#### Benefícios
✓ Uma única instância gerida globalmente  
✓ Economia de memória  
✓ Ideal para Logger, Cache, Configuração  

#### Cuidados
⚠️ Dificulta testes (hard to mock)  
⚠️ Acoplamento global  
⚠️ Usar com moderação  

---

### 7. Factory Method

**Arquivo:** `7_Factory_UserProfiles.cs`

**Conceito:** Define uma interface para criar objetos, mas deixa subclasses decidirem qual classe instanciar.

**Casos de Uso:**
- Criação de diferentes perfis de utilizador (Talent, Client, Admin)
- Lógica de decisão centralizada

#### Implementação
```csharp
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

// Uso
var profile = UserProfileFactory.CreateUserProfile("talent", "João");
```

#### Benefícios
✓ Encapsula criação de objetos complexos  
✓ Fácil adicionar novos tipos  
✓ Lógica centralizada  

---

### 8. Strategy

**Arquivo:** `8_Strategy_TalentMatching.cs`

**Conceito:** Define família de algoritmos, encapsula cada um, tornando-os intercambiáveis.

**Casos de Uso:**
- Diferentes algoritmos de matching (Skill-based, Experience-based, Hybrid)
- Processamento com múltiplas abordagens

#### Implementação
```csharp
public interface ITalentMatchingStrategy
{
    double CalculateScore(Talentprofile talent, Jobproposal proposal);
}

public class TalentMatcher
{
    private ITalentMatchingStrategy _strategy;
    
    public void SetStrategy(ITalentMatchingStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public double MatchTalentToProposal(Talentprofile talent, Jobproposal proposal)
    {
        return _strategy.CalculateScore(talent, proposal);
    }
}

// Uso - trocar em runtime
matcher.SetStrategy(new SkillBasedStrategy());
// ou
matcher.SetStrategy(new HybridStrategy());
```

#### Benefícios
✓ Algoritmos isolados  
✓ Trocar em runtime  
✓ Fácil testar cada estratégia  

---

### 9. Observer

**Arquivo:** `9_Observer_JobProposal.cs`

**Conceito:** Define dependência one-to-many: quando um objeto muda, todos observadores são notificados.

**Casos de Uso:**
- Eventos de propostas de trabalho
- Notificações, logging, analytics, cache invalidation

#### Implementação
```csharp
public interface IJobProposalObserver
{
    void OnProposalCreated(Jobproposal proposal);
    void OnProposalUpdated(Jobproposal proposal);
}

public class JobProposalPublisher
{
    private readonly List<IJobProposalObserver> _observers = new();
    
    public void Subscribe(IJobProposalObserver observer)
    {
        _observers.Add(observer);
    }
    
    public void PublishProposalCreated(Jobproposal proposal)
    {
        foreach (var observer in _observers)
        {
            observer.OnProposalCreated(proposal);
        }
    }
}

// Uso
var publisher = new JobProposalPublisher();
publisher.Subscribe(new EmailNotificationObserver());
publisher.Subscribe(new LoggingObserver());
publisher.PublishProposalCreated(newProposal);
```

#### Benefícios
✓ Desacoplamento  
✓ Notificações automáticas  
✓ Fácil adicionar observadores  

---

### 10. Decorator

**Arquivo:** `10_Decorator_TalentService.cs`

**Conceito:** Adiciona responsabilidades dinamicamente. Alternativa flexível ao subclassing.

**Casos de Uso:**
- Logging de chamadas
- Monitoramento de performance
- Caching de resultados
- Autorização

#### Implementação
```csharp
public class LoggingDecorator : ITalentProfileService
{
    private readonly ITalentProfileService _innerService;
    
    public LoggingDecorator(ITalentProfileService innerService)
    {
        _innerService = innerService;
    }
    
    public List<Talentprofile> GetAllTalents()
    {
        Console.WriteLine("[LOG] GetAllTalents() chamado");
        var result = _innerService.GetAllTalents();
        Console.WriteLine($"[LOG] Retornou {result.Count} talentos");
        return result;
    }
}

// Uso - composição de decorators
var baseService = new TalentProfileService(repository);
var decorated = new LoggingDecorator(baseService);
decorated = new CachingDecorator(decorated);
decorated = new PerformanceDecorator(decorated);
```

#### Benefícios
✓ Adiciona funcionalidades sem modificar classe original  
✓ Combina múltiplos decorators  
✓ Cada um com responsabilidade única  

---

### 11. Template Method

**Arquivo:** `11_TemplateMethod_Reports.cs`

**Conceito:** Define estrutura do algoritmo em classe base, deixando passos específicos para subclasses.

**Casos de Uso:**
- Geração de diferentes tipos de relatórios
- Processos comuns com variações

#### Implementação
```csharp
public abstract class ReportGenerator
{
    public void GenerateReport()  // Template Method
    {
        PrepareData();
        ValidateData();
        TransformData();      // Abstrato - subclasses implementam
        FormatOutput();       // Abstrato
        SaveReport();
    }
    
    protected abstract void TransformData();
    protected abstract void FormatOutput();
}

public class TalentReportGenerator : ReportGenerator
{
    protected override void TransformData() { /* ... */ }
    protected override void FormatOutput() { /* ... */ }
}
```

#### Benefícios
✓ Define estrutura comum  
✓ Subclasses implementam variações  
✓ Garante sequência correta  

---

### 12. Adapter

**Arquivo:** `12_Adapter_JobAPIs.cs`

**Conceito:** Converte interface de uma classe em outra esperada. Permite classes incompatíveis trabalhar juntas.

**Casos de Uso:**
- Integração com APIs externas (LinkedIn, GitHub, Indeed)
- Compatibilidade entre sistemas

#### Implementação
```csharp
public interface IExternalJobSource
{
    List<ExternalJobListing> FetchJobs();
}

public class LinkedInAdapter : IExternalJobSource
{
    private readonly LinkedInAPI _api;
    
    public List<ExternalJobListing> FetchJobs()
    {
        var linkedInJobs = _api.GetAvailablePositions();
        // Adapta dados do LinkedIn para formato esperado
        return linkedInJobs.Select(j => new ExternalJobListing
        {
            Title = j.Position,
            Company = j.Employer,
            // ...
        }).ToList();
    }
}

// Uso
var aggregator = new JobAggregationService(new List<IExternalJobSource>
{
    new LinkedInAdapter(linkedInAPI),
    new GitHubJobsAdapter(gitHubAPI)
});
```

#### Benefícios
✓ Integra APIs com interfaces diferentes  
✓ Cliente não conhece detalhes externos  
✓ Fácil adicionar novas fontes  

---

## Sumário de Implementações

| # | Tipo | Nome | Arquivo | Foco Principal |
|---|------|------|---------|---|
| 1 | SOLID | Single Responsibility | 1_SRP_UserValidation.cs | Separar validação, hash, autenticação |
| 2 | SOLID | Open/Closed | 2_OCP_NotificationService.cs | Múltiplos canais de notificação |
| 3 | SOLID | Liskov Substitution | 3_LSP_RepositorySubstitution.cs | Repositories intercambiáveis |
| 4 | SOLID | Interface Segregation | 4_ISP_SkillManagement.cs | Interfaces focadas |
| 5 | SOLID | Dependency Inversion | 5_DIP_DependencyInversion.cs | Abstrações em dependências |
| 6 | GoF | Singleton | 6_Singleton_LoggerCache.cs | Logger, Cache, Database |
| 7 | GoF | Factory Method | 7_Factory_UserProfiles.cs | Criação de perfis |
| 8 | GoF | Strategy | 8_Strategy_TalentMatching.cs | Algoritmos de matching |
| 9 | GoF | Observer | 9_Observer_JobProposal.cs | Eventos e notificações |
| 10 | GoF | Decorator | 10_Decorator_TalentService.cs | Logging, cache, performance |
| 11 | GoF | Template Method | 11_TemplateMethod_Reports.cs | Geração de relatórios |
| 12 | GoF | Adapter | 12_Adapter_JobAPIs.cs | Integração com APIs externas |

---

## Distribuição por Aluno

Recomenda-se a seguinte distribuição entre membros do grupo:

**Aluno 1:** Single Responsibility Principle (SRP)  
**Aluno 2:** Open/Closed Principle (OCP)  
**Aluno 3:** Liskov Substitution Principle (LSP)  
**Aluno 4:** Interface Segregation Principle (ISP)  
**Aluno 5:** Dependency Inversion Principle (DIP)  

**Aluno 6:** Singleton Pattern  
**Aluno 7:** Factory Method Pattern  
**Aluno 8:** Strategy Pattern  
**Aluno 9:** Observer Pattern  
**Aluno 10:** Decorator Pattern  
**Aluno 11:** Template Method Pattern  
**Aluno 12:** Adapter Pattern  

---

## Conclusões

### Benefícios de Aplicar SOLID e Design Patterns

1. **Qualidade de Código**
   - Código mais legível e compreensível
   - Estrutura clara e organizada
   - Fácil navegação e localização de funcionalidades

2. **Manutenção**
   - Mudanças localizadas em uma classe
   - Impacto reduzido em outras partes
   - Correção de bugs simplificada

3. **Testes**
   - Componentes isoláveis
   - Fácil criar mocks e stubs
   - Testes unitários eficazes

4. **Extensibilidade**
   - Adicionar features sem modificar código existente
   - Reutilizar componentes em novos contextos
   - Escalabilidade do projeto

5. **Colaboração**
   - Padrões conhecidos facilitam comunicação
   - Novos desenvolvedores entendem estrutura rápido
   - Documentação mais clara

### Aplicação ao Projeto GestãoTalentos

O projeto GestãoTalentos beneficia-se significativamente:
- Sistema de autenticação robusto e testável (SRP)
- Múltiplos canais de notificação extensíveis (OCP)
- Repositories polimórficas (LSP)
- Serviços focados (ISP)
- Fácil trocar banco de dados (DIP)
- Matching algorithms plugáveis (Strategy)
- Eventos centralizados (Observer)
- Funcionalidades empilháveis (Decorator)

### Recomendações Futuras

1. **Incrementar Cobertura de Testes**: 80%+ de cobertura
2. **Implementar Padrões Adicionais**: Command, State, Builder
3. **Adoptar Clean Architecture**: Separação de camadas
4. **CI/CD Pipeline**: Automação de testes e deployment
5. **Documentação API**: Swagger/OpenAPI

---

## Referências

- **SOLID Principles**: Robert C. Martin - Clean Code
- **Design Patterns**: Gang of Four - Design Patterns: Elements of Reusable OO Software
- **Clean Architecture**: Robert C. Martin
- **Microsoft Learn**: ASP.NET Core Best Practices

---

**Data:** Maio 2026  
**Projeto:** GestãoTalentos  
**Versão:** 1.0  
**Status:** Implementado e Documentado
