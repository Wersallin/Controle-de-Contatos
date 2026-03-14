using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace Controle_de_Contatos.Helper
{
    public class Email : IEmail
    {
        private readonly IConfiguration _configuration;

        public Email(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool Enviar(string email, string assunto, string mensagem)
        {
            try
            {
                string host = _configuration.GetValue<string>("SMTP:Host");
                string nome = _configuration.GetValue<string>("SMTP:Nome");
                string username = _configuration.GetValue<string>("SMTP:UserName");
                string senha = _configuration.GetValue<string>("SMTP:Senha");
                int porta = _configuration.GetValue<int>("SMTP:Porta");
                bool enableSsl = _configuration.GetValue<bool>("SMTP:EnableSsl");

                Console.WriteLine("=== TENTATIVA DE ENVIO DE EMAIL (GMAIL) ===");
                Console.WriteLine($"Host: {host}");
                Console.WriteLine($"Porta: {porta}");
                Console.WriteLine($"Username: {username}");
                Console.WriteLine($"Destino: {email}");

                MailMessage mail = new MailMessage()
                {
                    From = new MailAddress(username, nome)
                };

                mail.To.Add(email);
                mail.Subject = assunto;
                mail.Body = mensagem;
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;

                using (SmtpClient smtp = new SmtpClient(host, 465)) // PORTA 465
                {
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(username, senha);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.UseDefaultCredentials = false;

                    // CRÍTICO para porta 465
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    smtp.TargetName = "SMTPSVC/smtp.gmail.com"; // Diferente para porta 465

                    smtp.Send(mail);
                
                Console.WriteLine("✅ EMAIL ENVIADO COM SUCESSO VIA GMAIL!");
                    return true;
                }
            }
            catch (SmtpException smtpEx)
            {
                Console.WriteLine($"❌ ERRO SMTP: {smtpEx.Message}");
                Console.WriteLine($"Código: {smtpEx.StatusCode}");
                if (smtpEx.InnerException != null)
                    Console.WriteLine($"Inner: {smtpEx.InnerException.Message}");

                throw new Exception($"Erro SMTP Gmail: {smtpEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERRO GERAL: {ex.Message}");
                throw new Exception($"Erro ao enviar email via Gmail: {ex.Message}");
            }
        }
    }
}