# ⚡ Quick Reference - SOLID & GoF Patterns

## 🎯 Princípios SOLID

### 1. Single Responsibility (SRP)
```
Uma classe = Uma responsabilidade
Classe muda por UMA razão apenas

❌ BAD:
class User {
  ValidateUsername() { }
  HashPassword() { }
  Authenticate() { }
}

✅ GOOD:
class UserValidator { ValidateUsername() }
class PasswordHasher { HashPassword() }
class AuthService { Authenticate() }
```

### 2. Open/Closed (OCP)
```
ABERTA para extensão
FECHADA para modificação

❌ BAD:
if (type == "email") SendEmail()
if (type == "sms") SendSMS()
if (type == "push") SendPush()
// Modificar para adicionar novo tipo

✅ GOOD:
interface INotification { Send() }
class EmailNotification : INotification { }
class SmsNotification : INotification { }
// Adicionar novo tipo sem modificar
```

### 3. Liskov Substitution (LSP)
```
Subclass = pode substituir Base
Contrato mantido

❌ BAD:
class Bird { Fly() }
class Penguin : Bird { 
  throw new NotImplementedException();
}

✅ GOOD:
interface IFlying { Fly() }
interface ISwimming { Swim() }
class Eagle : IFlying { }
class Penguin : ISwimming { }
```

### 4. Interface Segregation (ISP)
```
Muitas interfaces pequenas
> Uma interface grande

❌ BAD:
interface IWorker {
  Work() { }
  Eat() { }
  Sleep() { }
}

✅ GOOD:
interface IWorkable { Work() }
interface IEatable { Eat() }
class Robot : IWorkable { }
class Human : IWorkable, IEatable { }
```

### 5. Dependency Inversion (DIP)
```
Dependa de ABSTRAÇÕES
NÃO de implementações

❌ BAD:
class Service {
  private SqlDatabase db = new SqlDatabase();
}

✅ GOOD:
class Service {
  private IDatabase db;
  public Service(IDatabase database) {
    db = database;
  }
}
// Trocar implementação em Program.cs
```

---

## 🏗️ Padrões GoF (23 Padrões)

### CREATIONAL (Criação de Objetos)

#### 6. Singleton 🔒
```
UMA instância para toda aplicação
Acesso global

Casos: Logger, Cache, DB Connection
⚠️ Dificulta testes

class Logger {
  static Logger _instance = new();
  public static Logger Instance => _instance;
}

Logger.Instance.Log("msg");
```

#### 7. Factory Method 🏭
```
Criar objetos SEM conhecer classe exata
Lógica centralizada

Casos: Diferentes tipos de perfis, entidades

class UserFactory {
  static UserProfile Create(string role) =>
    role switch {
      "talent" => new TalentProfile(),
      "client" => new ClientProfile()
    };
}

var profile = UserFactory.Create("talent");
```

#### 8. Abstract Factory
```
Família de objetos relacionados
Criar sem especificar classes concretas
```

#### 9. Builder
```
Construir objetos complexos step-by-step
Evita muitos construtores
```

#### 10. Prototype
```
Clonar objetos existentes
Ao invés de criar novos
```

---

### STRUCTURAL (Composição de Objetos)

#### 10. Decorator 🎁
```
Adicionar funcionalidades dinamicamente
Alternativa ao subclassing

Casos: Logging, Cache, Performance, Auth

var service = new Service();
service = new LoggingDecorator(service);
service = new CachingDecorator(service);
// Empilhar decorators
```

#### 12. Adapter 🔌
```
Usar interface incompatível
Converter entre interfaces

Casos: APIs externas, Integração

class LinkedInAdapter : IJobSource {
  public List<Job> FetchJobs() {
    var linkedIn = _api.GetPositions();
    // Adaptar formato
  }
}
```

#### 11. Facade
```
Interface simplificada para sistema complexo
Esconder complexidade
```

#### 13. Proxy
```
Representante de outro objeto
Controlar acesso
```

#### 14. Flyweight
```
Compartilhar dados comuns
Economizar memória
```

#### 15. Bridge
```
Separar abstração de implementação
Varia independentemente
```

---

### BEHAVIORAL (Comportamento de Objetos)

#### 8. Strategy 🎯
```
Diferentes algoritmos intercambiáveis
Escolher em runtime

Casos: Múltiplas estratégias (matching, cálculos)

interface IStrategy { Calculate() }
class StrategyA : IStrategy { }
class StrategyB : IStrategy { }

var algo = new StrategyA();
algo = new StrategyB(); // Trocar
```

#### 9. Observer 👁️
```
ONE-TO-MANY: quando muda, notifica todos
Desacoplamento entre componentes

Casos: Eventos, Notificações

publisher.Subscribe(observer1);
publisher.Subscribe(observer2);
publisher.Notify(); // Todos avisados
```

#### 11. Template Method 📋
```
Algoritmo em classe base
Passos específicos em subclasses
Garantir sequência

Casos: Processos comuns com variações

public abstract class Process {
  public void Execute() {
    Prepare();
    Validate();
    Process(); // Abstrato
    Finalize();
  }
}
```

#### 16. Chain of Responsibility
```
Passar requisição através de cadeia
Handlers sucessivos
```

#### 17. Command
```
Encapsular requisição como objeto
Fila, undo, macro
```

#### 18. Interpreter
```
Gramática em classes
Interpretar linguagem customizada
```

#### 19. Iterator
```
Acessar elementos de coleção sequencialmente
Sem expor estrutura

Casos: foreach em C# usa isso!
```

#### 20. Mediator
```
Comunicação centralizada
Objetos não se comunicam diretamente
```

#### 21. Memento
```
Capturar e restaurar estado
Sem violar encapsulamento
```

#### 22. State
```
Alterar comportamento quando estado muda
Polimorfismo de comportamento
```

#### 23. Visitor
```
Operações em estrutura de objetos
Sem alterar classes
```

---

## 🎯 Quando Usar Cada Pattern

| Problema | Padrão | Ficheiro |
|----------|--------|----------|
| Múltiplas responsabilidades | SRP | 1_SRP_UserValidation.cs |
| Difícil estender sem modificar | OCP | 2_OCP_NotificationService.cs |
| Subclasses não substituem base | LSP | 3_LSP_RepositorySubstitution.cs |
| Interface grande desnecessária | ISP | 4_ISP_SkillManagement.cs |
| Acoplamento a implementação | DIP | 5_DIP_DependencyInversion.cs |
| Controlar instância global | Singleton | 6_Singleton_LoggerCache.cs |
| Criar diferentes tipos | Factory | 7_Factory_UserProfiles.cs |
| Vários algoritmos | Strategy | 8_Strategy_TalentMatching.cs |
| Notificar múltiplos | Observer | 9_Observer_JobProposal.cs |
| Adicionar features dinamicamente | Decorator | 10_Decorator_TalentService.cs |
| Passos comuns, variações | Template Method | 11_TemplateMethod_Reports.cs |
| APIs incompatíveis | Adapter | 12_Adapter_JobAPIs.cs |

---

## 💻 Exemplo Combinado: SRP + DIP + Strategy

```csharp
// 1. Interfaces (DIP)
interface IMatchingStrategy { double Calculate(Talent t, Job j); }
interface ITalentRepository { List<Talent> GetAll(); }

// 2. Estratégias (Strategy)
class SkillStrategy : IMatchingStrategy { }
class ExperienceStrategy : IMatchingStrategy { }

// 3. Serviço de negócio (SRP)
class TalentMatcher {
    private IMatchingStrategy _strategy;
    
    public TalentMatcher(IMatchingStrategy strategy) {
        _strategy = strategy;
    }
    
    public List<(Talent, double)> FindBest(List<Talent> talents, Job job) {
        return talents
            .Select(t => (t, _strategy.Calculate(t, job)))
            .OrderByDescending(x => x.Item2)
            .ToList();
    }
}

// 4. Uso
var repository = new TalentRepository();
var talents = repository.GetAll();

var matcher = new TalentMatcher(new SkillStrategy());
var results = matcher.FindBest(talents, job);

// Trocar estratégia
matcher.SetStrategy(new ExperienceStrategy());
results = matcher.FindBest(talents, job);
```

---

## 🚩 Red Flags (Sinais de Código Ruim)

| Flag | Princípio | Solução |
|------|-----------|---------|
| Classe tem many reasons to change | SRP | Separar responsabilidades |
| Adicionar feature = modificar código existente | OCP | Usar interfaces/estratégias |
| Subclass quebra contrato da base | LSP | Respeitar contrato |
| Implementar métodos desnecessários | ISP | Interfaces específicas |
| Acoplado a classe concreta | DIP | Usar interfaces |
| Muitas `new` keywords | Factory | Usar factory |
| Grandes if/else de lógica | Strategy | Estratégias polimórficas |
| Hardcoded hardcoded | Singleton/DI | Injeção de dependência |
| Adicionar logging = modificar classe | Decorator | Decorators |
| Interface gigante | ISP | Segregar interface |
| Classe com 500 linhas | SRP | Dividir classe |

---

## 📊 Matriz de Decisão Rápida

```
Preciso de:

├─ UMA INSTÂNCIA GLOBAL?
│  └─ Singleton
│
├─ CRIAR OBJETOS COMPLEXOS?
│  ├─ Tipos diferentes? → Factory
│  ├─ Step-by-step? → Builder
│  └─ Clonar? → Prototype
│
├─ MÚLTIPLOS ALGORITMOS?
│  ├─ Intercambiáveis? → Strategy
│  ├─ Em cadeia? → Chain of Responsibility
│  └─ Com history? → Command
│
├─ ADICIONAR FUNCIONALIDADES?
│  ├─ Dinamicamente? → Decorator
│  ├─ Controlar acesso? → Proxy
│  └─ Simplificar? → Facade
│
├─ COMUNICAÇÃO ENTRE OBJETOS?
│  ├─ One-to-many? → Observer
│  ├─ Centralizada? → Mediator
│  └─ Sequencial? → Iterator
│
├─ ESTRUTURA DE DADOS?
│  ├─ Diferentes tipos? → Visitor
│  ├─ Salvar estado? → Memento
│  └─ Árvore? → Composite
│
├─ COMPATIBILIDADE?
│  ├─ APIs diferentes? → Adapter
│  ├─ Abstrair implementação? → Bridge
│  └─ Economia de memória? → Flyweight
│
└─ PROCESSA TEXTO CUSTOM?
   └─ Interpreter
```

---

## 🔍 Anti-Patterns (Evitar!)

| Anti-Pattern | Problema | Solução |
|--------------|----------|---------|
| God Class | Uma classe que faz tudo | SRP |
| Copy-Paste | Duplicação de código | Template Method, Strategy |
| Tight Coupling | Acoplamento forte | DIP, Interfaces |
| Feature Envy | Classe depende muito de outra | Mover método |
| Primitive Obsession | Tipos primitivos sem abstração | Value Objects |
| Long Parameter List | Muitos parâmetros | Objeto, Builder |
| Divergent Change | Uma classe, múltiplas razões para mudar | SRP |
| Shotgun Surgery | Uma mudança, múltiplos ficheiros | OCP, Consolidar mudanças |

---

## ✅ Checklist de Código Limpo

- [ ] Cada classe tem UM propósito claro (SRP)
- [ ] Posso estender sem modificar código existente (OCP)
- [ ] Subclasses respeitam contrato da base (LSP)
- [ ] Implemento apenas interfaces que uso (ISP)
- [ ] Dependo de abstrações, não implementações (DIP)
- [ ] Sem lógica de decisão complexa (Strategy)
- [ ] Sem acoplamento a classes concretas
- [ ] Nomes descritivos e significativos
- [ ] Métodos pequenos e focados
- [ ] Sem comentários explicando "o quê" (código explícito)
- [ ] Testes unitários para lógica complexa
- [ ] Trato erros adequadamente

---

## 📱 Conversão Rápida

**De Procedural Para OO:**

```csharp
// ❌ Procedural
public void ProcessJob(Job job) {
  ValidateJob(job);
  
  if (job.Type == "Permanent") {
    CalculatePermanentSalary(job);
  } else {
    CalculateFreelanceSalary(job);
  }
  
  SaveJob(job);
  SendEmail(job);
}

// ✅ OO (Strategy)
public void ProcessJob(Job job) {
  job.SalaryStrategy.Calculate(job);
  repository.Save(job);
  notificationService.Notify(job);
}
```

---

## 🎓 Níveis de Mastery

| Nível | Conhecimento | Prática |
|-------|-------------|---------|
| 🌱 Beginner | Conheço conceitos | Estudo exemplos |
| 🌿 Intermediate | Entendo quando usar | Implemento padrões |
| 🌳 Advanced | Reconheço situações | Dou mentoring |
| 🏔️ Expert | Sou criativo | Crio variações |

---

## 🔗 Relações Entre Padrões

```
Strategy ⟷ State (um escolhe algoritmo, outro muda comportamento)
Observer ⟷ Mediator (um notifica todos, outro centraliza)
Factory ⟷ Builder (um escolhe tipo, outro constrói)
Adapter ⟷ Decorator (um converte, outro adiciona)
Proxy ⟷ Decorator (um controla acesso, outro adiciona features)
```

---

## 📚 Recursos Rápidos

- **Refactoring Guru:** https://refactoring.guru/design-patterns/gof
- **Clean Code:** Robert C. Martin
- **Design Patterns:** Gang of Four
- **SOLID:** https://en.wikipedia.org/wiki/SOLID

---

**Última Atualização:** Maio 2026  
**Print this:** Para referência rápida na mesa  
**Share:** Com colegas para estudo em grupo
