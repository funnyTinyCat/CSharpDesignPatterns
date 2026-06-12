namespace CSharpDesignPatterns.src.SOLID.S
{
    public class UserService {
        public void Register(User user)
        {
            // Registration logic here

            // Notify user of successful registration - send email
            EmailSender emailSender = new EmailSender();
            emailSender.SendEmail(user.Email, "Welcome to our service!");   
        }
    }
}