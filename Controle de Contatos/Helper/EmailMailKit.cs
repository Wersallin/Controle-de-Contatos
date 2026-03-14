using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace Controle_de_Contatos.Helper
{
    public class EmailMailKit : IEmail
    {
        private readonly IConfiguration _configuration;

        public EmailMailKit(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool Enviar(string email, string assunto, string mensagem)
        {
            try
            {
                // Carregar configurações
                string host = _configuration.GetValue<string>("SMTP:Host");
                string nome = _configuration.GetValue<string>("SMTP:Nome");
                string username = _configuration.GetValue<string>("SMTP:UserName");
                string senha = _configuration.GetValue<string>("SMTP:Senha");
                int porta = _configuration.GetValue<int>("SMTP:Porta");

                // LOG DETALHADO
                Console.WriteLine("=== ENVIANDO EMAIL COM MAILKIT ===");
                Console.WriteLine($"Host: {host}:{porta}");
                Console.WriteLine($"Username: {username}");
                Console.WriteLine($"Destino: {email}");
                Console.WriteLine($"Assunto: {assunto}");

                // Criar a mensagem
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(nome, username));
                message.To.Add(new MailboxAddress("", email));
                message.Subject = assunto;

                // Corpo do email (HTML)
                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = mensagem;
                message.Body = bodyBuilder.ToMessageBody();

                // Configurar e enviar
                using (var client = new SmtpClient())
                {
                    // CONFIGURAÇÃO CRÍTICA PARA GMAIL
                    client.Connect(host, porta, MailKit.Security.SecureSocketOptions.StartTlsWhenAvailable);

                    // Autenticar
                    client.Authenticate(username, senha);

                    // Enviar
                    client.Send(message);

                    // Desconectar
                    client.Disconnect(true);

                    Console.WriteLine("✅ EMAIL ENVIADO COM SUCESSO VIA MAILKIT!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERRO MAILKIT: {ex.Message}");
                Console.WriteLine($"Detalhe: {ex.InnerException?.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                // Lançar para o controller capturar
                throw new Exception($"Erro ao enviar email com MailKit: {ex.Message}");
            }
        }
    }
}