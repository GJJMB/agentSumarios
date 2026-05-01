# 📚 Exemplos de Princípios SOLID e Padrões GoF - GestãoTalentos

Este repositório contém exemplos práticos e documentados de **Princípios SOLID** e **Padrões de Design GoF** aplicados ao projeto **GestãoTalentos**.

## 📁 Estrutura do Repositório

```
SOLID_DesignPatterns_Examples/
├── README.md                                    # Este ficheiro
├── RELATORIO_SOLID_DESIGNPATTERNS.md           # Relatório completo
│
├── 1_SRP_UserValidation.cs                     # Single Responsibility
├── 2_OCP_NotificationService.cs                # Open/Closed
├── 3_LSP_RepositorySubstitution.cs             # Liskov Substitution
├── 4_ISP_SkillManagement.cs                    # Interface Segregation
├── 5_DIP_DependencyInversion.cs                # Dependency Inversion
│
├── 6_Singleton_LoggerCache.cs                  # Singleton Pattern
├── 7_Factory_UserProfiles.cs                   # Factory Method Pattern
├── 8_Strategy_TalentMatching.cs                # Strategy Pattern
├── 9_Observer_JobProposal.cs                   # Observer Pattern
├── 10_Decorator_TalentService.cs               # Decorator Pattern
├── 11_TemplateMethod_Reports.cs                # Template Method Pattern
└── 12_Adapter_JobAPIs.cs                       # Adapter Pattern
```

## 🎯 Princípios SOLID

### 1️⃣ Single Responsibility Principle (SRP)
**Arquivo:** `1_SRP_UserValidation.cs`

- **Conceito:** Uma classe, uma responsabilidade
- **Exemplo:** Separar validação, hash de passwords e autenticação
- **Benefício:** Fácil testar, manter e modificar

```csharp
UserValidator.ValidateUsername(username);
PasswordHasher.HashPassword(password);
AuthenticationService.AuthenticateUser(password, hash);
```

---

### 2️⃣ Open/Closed Principle (OCP)
**Arquivo:** `2_OCP_NotificationService.cs`

- **Conceito:** Aberto para extensão, fechado para modificação
- **Exemplo:** Novos canais de notificação sem modificar código existente
- **Benefício:** Escalabilidade

```csharp
// Adicionar novo canal sem modificar existentes
new EmailNotification()
new SmsNotification()
new PushNotification()
new WhatsAppNotification() // Novo - sem modificar nada!
```

---

### 3️⃣ Liskov Substitution Principle (LSP)
**Arquivo:** `3_LSP_RepositorySubstitution.cs`

- **Conceito:** Subclasses podem substituir classes base
- **Exemplo:** Diferentes repositories com mesma interface
- **Benefício:** Polimorfismo efetivo

```csharp
IGenericRepository<Client> repo = new ClientRepository();
// ou
IGenericRepository<Client> repo = new ClientRepositoryMocked();
```

---

### 4️⃣ Interface Segregation Principle (ISP)
**Arquivo:** `4_ISP_SkillManagement.cs`

- **Conceito:** Interfaces específicas > interfaces genéricas
- **Exemplo:** ISkillRepository, ISkillAssignment, ISkillAnalytics
- **Benefício:** Classes implementam apenas o necessário

```csharp
public interface ISkillRepository { }
public interface ISkillAnalytics { }
// Cada serviço implementa apenas o que precisa
```

---

### 5️⃣ Dependency Inversion Principle (DIP)
**Arquivo:** `5_DIP_DependencyInversion.cs`

- **Conceito:** Depender de abstrações, não de implementações
- **Exemplo:** JobProposalService depende de IDataRepository
- **Benefício:** Trocar PostgreSQL por MongoDB sem alterar serviço

```csharp
public JobProposalService(IDataRepository repository)
{
    _repository = repository; // Depende de interface!
}

// Trocar implementação facilmente
builder.Services.AddScoped<IDataRepository, PostgresRepository>();
// ou
builder.Services.AddScoped<IDataRepository, MongoDbRepository>();
```

---

## 🏗️ Padrões de Design GoF

### 6️⃣ Singleton Pattern
**Arquivo:** `6_Singleton_LoggerCache.cs`

- **Tipo:** Creational
- **Uso:** Logger, Cache, Database Connection
- **Exemplo:** `LoggerSingleton.Instance.Log("message")`

```csharp
public sealed class LoggerSingleton
{
    private static readonly LoggerSingleton _instance = new();
    public static LoggerSingleton Instance => _instance;
    
    private LoggerSingleton() { } // Privado
}
```

---

### 7️⃣ Factory Method Pattern
**Arquivo:** `7_Factory_UserProfiles.cs`

- **Tipo:** Creational
- **Uso:** Criação de diferentes tipos de objetos
- **Exemplo:** `UserProfileFactory.CreateUserProfile("talent", name)`

```csharp
public class UserProfileFactory
{
    public static UserProfile CreateUserProfile(string role, string name)
    {
        return role switch
        {
            "talent" => new TalentProfile(name),
            "client" => new ClientProfile(name),
            "admin" => new AdminProfile(name)
        };
    }
}
```

---

### 8️⃣ Strategy Pattern
**Arquivo:** `8_Strategy_TalentMatching.cs`

- **Tipo:** Behavioral
- **Uso:** Diferentes algoritmos intercambiáveis
- **Exemplo:** Skill-based vs Experience-based matching

```csharp
var matcher = new TalentMatcher(new SkillBasedStrategy());
// Trocar em runtime
matcher.SetStrategy(new HybridStrategy());
```

---

### 9️⃣ Observer Pattern
**Arquivo:** `9_Observer_JobProposal.cs`

- **Tipo:** Behavioral
- **Uso:** Eventos e notificações
- **Exemplo:** Quando proposta criada, notificar email, log, analytics

```csharp
var publisher = new JobProposalPublisher();
publisher.Subscribe(new EmailObserver());
publisher.Subscribe(new LoggingObserver());
publisher.PublishProposalCreated(proposal);
```

---

### 🔟 Decorator Pattern
**Arquivo:** `10_Decorator_TalentService.cs`

- **Tipo:** Structural
- **Uso:** Adicionar funcionalidades dinamicamente
- **Exemplo:** Logging + Performance + Caching

```csharp
var service = new TalentProfileService(repository);
service = new LoggingDecorator(service);
service = new CachingDecorator(service);
service = new PerformanceDecorator(service);
```

---

### 1️⃣1️⃣ Template Method Pattern
**Arquivo:** `11_TemplateMethod_Reports.cs`

- **Tipo:** Behavioral
- **Uso:** Processos com estrutura comum, passos variáveis
- **Exemplo:** Diferentes tipos de relatórios

```csharp
public abstract class ReportGenerator
{
    public void GenerateReport() // Algoritmo
    {
        PrepareData();
        ValidateData();
        TransformData(); // Implementado por subclasses
        FormatOutput();  // Implementado por subclasses
    }
}
```

---

### 1️⃣2️⃣ Adapter Pattern
**Arquivo:** `12_Adapter_JobAPIs.cs`

- **Tipo:** Structural
- **Uso:** Integrar APIs com interfaces diferentes
- **Exemplo:** LinkedIn, GitHub, Indeed APIs

```csharp
public class LinkedInAdapter : IExternalJobSource
{
    public List<ExternalJobListing> FetchJobs()
    {
        var linkedInJobs = _api.GetAvailablePositions();
        // Adaptar para formato esperado
    }
}
```

---

## 📖 Como Usar Este Repositório

### Para Aprender SOLID
1. Leia `RELATORIO_SOLID_DESIGNPATTERNS.md` - Visão geral
2. Abra cada ficheiro SOLID (1-5) em sequência
3. Estude os comentários e exemplos
4. Implemente exemplos localmente

### Para Aprender Design Patterns
1. Leia a seção "Padrões de Design GoF" do relatório
2. Estude cada padrão nos ficheiros 6-12
3. Identifique onde cada padrão se aplica
4. Experimente criar suas próprias implementações

### Para Apresentação do Trabalho
1. **Cada aluno escolhe 1 princípio/padrão**
2. Prepara apresentação com:
   - Conceito teórico
   - Problema que resolve
   - Código de exemplo
   - Benefícios práticos
3. Apresenta ao grupo/turma

---

## 💡 Exemplos de Implementação Prática

### Exemplo 1: Usando SRP + DIP
```csharp
// Program.cs
builder.Services.AddScoped<UserValidator>();
builder.Services.AddScoped<PasswordHasher>();
builder.Services.AddScoped<AuthenticationService>();

// AuthController.cs
public class AuthController : Controller
{
    private readonly UserValidator _validator;
    private readonly PasswordHasher _hasher;
    private readonly AuthenticationService _authService;

    public AuthController(
        UserValidator validator,
        PasswordHasher hasher,
        AuthenticationService authService)
    {
        _validator = validator;
        _hasher = hasher;
        _authService = authService;
    }

    [HttpPost]
    public IActionResult Register(User user)
    {
        var validation = _validator.ValidateUsername(user.Username);
        if (!validation.IsValid)
            return BadRequest(validation.Message);

        user.Passwordhash = _hasher.HashPassword(user.Passwordhash);
        // ... resto do código
    }
}
```

### Exemplo 2: Usando Strategy + Factory
```csharp
// Program.cs
builder.Services.AddScoped<ITalentMatchingStrategy, HybridStrategy>();
builder.Services.AddScoped<UserProfileFactory>();
builder.Services.AddScoped<TalentMatcher>();

// JobproposalsController.cs
public class JobproposalsController : Controller
{
    private readonly TalentMatcher _matcher;

    public IActionResult RecommendTalents(int proposalId)
    {
        var proposal = _context.Jobproposals.Find(proposalId);
        var talents = _context.Talentprofiles.ToList();
        
        var recommendations = _matcher.RankTalents(talents, proposal);
        return View(recommendations);
    }
}
```

### Exemplo 3: Usando Decorator + Observer
```csharp
// Program.cs
var publisher = new JobProposalPublisher();
publisher.Subscribe(new EmailObserver());
publisher.Subscribe(new LoggingObserver());
builder.Services.AddSingleton(publisher);

var talentService = new TalentProfileService(repository);
var decoratedService = new CachingDecorator(
    new PerformanceDecorator(
        new LoggingDecorator(talentService)
    )
);
builder.Services.AddScoped<ITalentProfileService>(_ => decoratedService);

// JobproposalsController.cs
public class JobproposalsController : Controller
{
    private readonly JobProposalPublisher _publisher;
    private readonly ITalentProfileService _talentService;

    [HttpPost]
    public IActionResult Create(Jobproposal proposal)
    {
        // Salvar e notificar
        _repository.Add(proposal);
        _publisher.PublishProposalCreated(proposal);
        
        // Usar serviço decorado (com cache, logging, performance)
        var talents = _talentService.GetAllTalents();
        
        return RedirectToAction("Index");
    }
}
```

---

## 📋 Checklist para Apresentação

- [ ] Entendo o conceito do princípio/padrão
- [ ] Sei identificar o problema que resolve
- [ ] Tenho um exemplo prático funcional
- [ ] Conheço os benefícios e limitações
- [ ] Posso explicar em linguagem simples
- [ ] Tenho código para demonstrar
- [ ] Preparei slides/diapositivos
- [ ] Praticarei a apresentação

---

## 📚 Referências Externas

- **SOLID Principles:** https://en.wikipedia.org/wiki/SOLID
- **Gang of Four Patterns:** https://refactoring.guru/design-patterns/gof
- **Clean Code - Robert C. Martin:** https://www.oreilly.com/library/view/clean-code-a/9780136083238/
- **Design Patterns - GoF:** https://www.oreilly.com/library/view/design-patterns-elements/0201633612/
- **Microsoft Design Patterns:** https://learn.microsoft.com/en-us/azure/architecture/patterns/

---

## 🤝 Contribuindo

Para adicionar novos exemplos ou melhorias:

1. Crie um novo ficheiro seguindo a nomenclatura: `N_PatternName_Description.cs`
2. Siga o template de comentários dos ficheiros existentes
3. Inclua exemplo de utilização
4. Adicione justificação clara
5. Atualize este README

---

## ⚠️ Importante

⚠️ **Este repositório contém EXEMPLOS ISOLADOS para aprendizagem.**

- Nem todo código aqui está integrado ao projeto principal
- Use como REFERÊNCIA e ESTUDO
- ADAPTE AO SEU CONTEXTO antes de usar em produção
- Teste bem antes de integrar

---

## 📅 Cronograma Sugerido

| Data | Atividade |
|------|-----------|
| Semana 1 | Leitura do relatório + Estudo individual |
| Semana 2 | Prática: implementar exemplos localmente |
| Semana 3 | Preparação de apresentação |
| Semana 4 | Apresentação ao grupo/turma |
| Semana 5 | Integração ao projeto (opcional) |

---

## 📞 Suporte

Se tiver dúvidas:
1. Releia a seção relevante do relatório
2. Consulte os comentários no código
3. Procure na secção de Referências
4. Discuta com colegas do grupo

---

**Última Atualização:** Maio 2026  
**Versão:** 1.0  
**Status:** Completo e Documentado

---

## 🎓 Objetivos de Aprendizagem

Após estudar este material, você deve ser capaz de:

✅ Explicar cada princípio SOLID  
✅ Identificar quando usar cada padrão GoF  
✅ Escrever código mais limpo e testável  
✅ Estruturar projetos de forma escalável  
✅ Comunicar decisões de design  
✅ Revisar código com critérios de qualidade  
✅ Mentorear outros em boas práticas  

**Bom estudo! 📚**
