/**
 * PADRÃO: Singleton (Creational Pattern)
 * 
 * CONCEITO: Garante que uma classe tem apenas uma instância e fornece
 *          um ponto global de acesso a essa instância.
 * 
 * CASO DE USO: Logger, Database Connection, Configuration Manager, Cache
 */

using System;
using System.Collections.Generic;

namespace gestaotalentos.Backend.Patterns;

// ✓ IMPLEMENTAÇÃO 1: Singleton Thread-Safe (Eager Initialization)
public sealed class LoggerSingleton
{
    // Instância criada no carregamento do tipo (thread-safe)
    private static readonly LoggerSingleton _instance = new LoggerSingleton();

    // Fila para armazenar logs
    private readonly Queue<string> _logQueue = new Queue<string>();
    private readonly DateTime _startTime = DateTime.Now;

    // Construtor privado - impede instância direta
    private LoggerSingleton()
    {
        Console.WriteLine("[Singleton] Logger inicializado");
    }

    // Propriedade pública para acessar a instância
    public static LoggerSingleton Instance => _instance;

    public void Log(string message)
    {
        string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
        _logQueue.Enqueue(logEntry);
        Console.WriteLine(logEntry);
    }

    public IEnumerable<string> GetLogs()
    {
        return _logQueue.ToArray();
    }

    public void ClearLogs()
    {
        _logQueue.Clear();
    }

    public TimeSpan GetUptimeInfo()
    {
        return DateTime.Now - _startTime;
    }
}

// ✓ IMPLEMENTAÇÃO 2: Singleton Lazy (Lazy Initialization)
public sealed class CacheManager
{
    private static readonly Lazy<CacheManager> _instance = 
        new Lazy<CacheManager>(() => new CacheManager());

    private readonly Dictionary<string, object> _cache = new Dictionary<string, object>();

    private CacheManager()
    {
        Console.WriteLine("[Singleton] Cache Manager inicializado");
    }

    public static CacheManager Instance => _instance.Value;

    public void Set(string key, object value)
    {
        _cache[key] = value;
        LoggerSingleton.Instance.Log($"Cache: SET {key}");
    }

    public object? Get(string key)
    {
        if (_cache.TryGetValue(key, out var value))
        {
            LoggerSingleton.Instance.Log($"Cache: GET {key} (HIT)");
            return value;
        }
        LoggerSingleton.Instance.Log($"Cache: GET {key} (MISS)");
        return null;
    }

    public void Remove(string key)
    {
        _cache.Remove(key);
        LoggerSingleton.Instance.Log($"Cache: REMOVE {key}");
    }

    public int GetItemCount() => _cache.Count;
}

// ✓ IMPLEMENTAÇÃO 3: Database Connection Pool (Singleton)
public sealed class DatabaseConnection
{
    private static readonly Lazy<DatabaseConnection> _instance =
        new Lazy<DatabaseConnection>(() => new DatabaseConnection());

    private readonly string _connectionString;
    private bool _isConnected = false;

    private DatabaseConnection()
    {
        _connectionString = "Server=localhost;Database=gestaotalentos;User=admin;";
        Console.WriteLine("[Singleton] Database Connection criada");
    }

    public static DatabaseConnection Instance => _instance.Value;

    public void Connect()
    {
        if (!_isConnected)
        {
            Console.WriteLine($"[DB] Conectando: {_connectionString}");
            _isConnected = true;
            LoggerSingleton.Instance.Log("Database conectado");
        }
    }

    public void Disconnect()
    {
        if (_isConnected)
        {
            Console.WriteLine("[DB] Desconectando...");
            _isConnected = false;
            LoggerSingleton.Instance.Log("Database desconectado");
        }
    }

    public bool IsConnected => _isConnected;
}

/**
 * EXEMPLO DE UTILIZAÇÃO:
 * 
 * // Em qualquer lugar do código
 * public class ClientsController
 * {
 *     public IActionResult Index()
 *     {
 *         // Usa sempre a mesma instância
 *         LoggerSingleton.Instance.Log("Recuperando clientes");
 *         
 *         // Cache compartilhado em toda a aplicação
 *         var cachedClients = CacheManager.Instance.Get("all-clients");
 *         
 *         // Conexão única da aplicação
 *         if (!DatabaseConnection.Instance.IsConnected)
 *         {
 *             DatabaseConnection.Instance.Connect();
 *         }
 *         
 *         return View();
 *     }
 * }
 * 
 * // NO PROGRAMA PRINCIPAL
 * var logger = LoggerSingleton.Instance;
 * var cache = CacheManager.Instance;
 * var db = DatabaseConnection.Instance;
 * 
 * logger.Log("Aplicação iniciada");
 * db.Connect();
 * 
 * // Qualquer instância de Logger é sempre a mesma
 * var logger2 = LoggerSingleton.Instance;
 * Console.WriteLine(ReferenceEquals(logger, logger2)); // true!
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Uma única instância gerida globalmente
 * ✓ Acesso centralizado ao recurso
 * ✓ Economia de memória
 * ✓ Thread-safe com Lazy<T>
 * ✓ Ideal para Logger, Cache, Database Connection
 * 
 * ⚠️ CUIDADOS:
 * - Dificulta testes (hard to mock)
 * - Acoplamento global
 * - Usar com moderação!
 * - Preferir Dependency Injection quando possível
 */
