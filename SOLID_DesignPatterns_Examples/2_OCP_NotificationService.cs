/**
 * PRINCÍPIO: Open/Closed Principle (OCP)
 * 
 * CONCEITO: Uma classe deve estar ABERTA para extensão mas FECHADA para modificação.
 *           Adicionar novas funcionalidades sem alterar código existente.
 * 
 * PROBLEMA: Se quisermos adicionar novos tipos de notificações (SMS, WhatsApp, Push),
 *          teríamos de modificar a classe principal.
 * 
 * SOLUÇÃO: Usar interfaces e polimorfismo
 */

using System;
using System.Collections.Generic;

namespace gestaotalentos.Backend.Services;

// ✓ INTERFACE BASE: Aberta para extensão
public interface INotificationChannel
{
    void Send(string recipient, string message);
    bool IsAvailable();
}

// ✓ IMPLEMENTAÇÃO 1: Email
public class EmailNotification : INotificationChannel
{
    private readonly SmtpClient _smtpClient;

    public EmailNotification(SmtpClient smtpClient)
    {
        _smtpClient = smtpClient;
    }

    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[EMAIL] Enviado para {recipient}: {message}");
        // _smtpClient.SendEmailAsync(recipient, message);
    }

    public bool IsAvailable()
    {
        return true; // Verificar se SMTP está configurado
    }
}

// ✓ IMPLEMENTAÇÃO 2: SMS
public class SmsNotification : INotificationChannel
{
    private readonly TwilioClient _twilioClient;

    public SmsNotification(TwilioClient twilioClient)
    {
        _twilioClient = twilioClient;
    }

    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[SMS] Enviado para {recipient}: {message}");
        // _twilioClient.SendSmsAsync(recipient, message);
    }

    public bool IsAvailable()
    {
        return true; // Verificar se Twilio está configurado
    }
}

// ✓ IMPLEMENTAÇÃO 3: Notificação Push
public class PushNotification : INotificationChannel
{
    private readonly FirebaseClient _firebaseClient;

    public PushNotification(FirebaseClient firebaseClient)
    {
        _firebaseClient = firebaseClient;
    }

    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[PUSH] Enviado para dispositivo {recipient}: {message}");
        // _firebaseClient.SendPushAsync(recipient, message);
    }

    public bool IsAvailable()
    {
        return true; // Verificar se Firebase está configurado
    }
}

// ✓ SERVIÇO: Fechado para modificação, aberto para extensão
public class NotificationService
{
    private readonly List<INotificationChannel> _channels;

    public NotificationService(List<INotificationChannel> channels)
    {
        _channels = channels.FindAll(c => c.IsAvailable());
    }

    public void NotifyUser(string recipient, string message)
    {
        foreach (var channel in _channels)
        {
            try
            {
                channel.Send(recipient, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao enviar notificação: {ex.Message}");
            }
        }
    }

    public void NotifyUsers(List<string> recipients, string message)
    {
        foreach (var recipient in recipients)
        {
            NotifyUser(recipient, message);
        }
    }
}

// Classes auxiliares simuladas
public class SmtpClient { }
public class TwilioClient { }
public class FirebaseClient { }

/**
 * EXEMPLO DE UTILIZAÇÃO NO Program.cs:
 * 
 * // Registar canais de notificação
 * var notificationChannels = new List<INotificationChannel>
 * {
 *     new EmailNotification(new SmtpClient()),
 *     new SmsNotification(new TwilioClient()),
 *     new PushNotification(new FirebaseClient())
 * };
 * 
 * builder.Services.AddScoped(sp => new NotificationService(notificationChannels));
 * 
 * EXEMPLO NO CONTROLLER:
 * 
 * public class JobproposalsController : Controller
 * {
 *     private readonly NotificationService _notificationService;
 *
 *     public JobproposalsController(NotificationService notificationService)
 *     {
 *         _notificationService = notificationService;
 *     }
 *
 *     [HttpPost]
 *     public async Task<IActionResult> Create(Jobproposal proposal)
 *     {
 *         // ... guardar proposta ...
 *         
 *         // Notificar utilizadores através de todos os canais disponíveis
 *         _notificationService.NotifyUser(
 *             "user@example.com",
 *             $"Nova proposta de trabalho criada: {proposal.Title}"
 *         );
 *         
 *         return RedirectToAction("Index");
 *     }
 * }
 * 
 * ADICIONAR NOVO CANAL (SEM MODIFICAR CÓDIGO EXISTENTE):
 * 
 * public class WebSocketNotification : INotificationChannel
 * {
 *     public void Send(string recipient, string message)
 *     {
 *         Console.WriteLine($"[WEBSOCKET] {recipient}: {message}");
 *     }
 *
 *     public bool IsAvailable() => true;
 * }
 * 
 * // Adicionar ao Program.cs
 * notificationChannels.Add(new WebSocketNotification());
 */

/**
 * JUSTIFICAÇÃO:
 * 
 * ✓ Fechado para modificação: NotificationService não precisa mudar
 * ✓ Aberto para extensão: Adicionar novos tipos de notificação facilmente
 * ✓ Implementações concretas isoladas
 * ✓ Fácil testar cada canal independentemente
 * ✓ Reutilizável em vários contextos
 * ✓ Segue padrão Strategy (mais abaixo)
 */
