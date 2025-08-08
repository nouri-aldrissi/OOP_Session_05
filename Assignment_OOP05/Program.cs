using Assignment_OOP05.All_Interface;

namespace Assignment_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q 01 => IShape && ICircle && IRectangle

            Circle circle = new Circle { Radius = 5 };
            circle.DisplayShapeInfo();

            Rectangle rectangle = new Rectangle { Width = 4, Height = 6 };
            rectangle.DisplayShapeInfo();

            #endregion
            Console.WriteLine("================================================================");
            #region Q 02 => IAuthenticationService

            IAuthenticationService authService = new BasicAuthenticationService();

            bool isAuthenticated = authService.AuthenticateUser("admin", "1234");
            Console.WriteLine($"Authenticated: {isAuthenticated}");

            bool isAuthorized = authService.AuthorizeUser("admin", "Administrator");
            Console.WriteLine($"Authorized: {isAuthorized}");

            #endregion
            Console.WriteLine("================================================================");
            #region Q 03 => INotificationService
            INotificationService emailService = new EmailNotificationService();
            emailService.SendNotification("nouri.ali.aldrissi@gmail.com", "Welcome!");

            INotificationService smsService = new SmsNotificationService();
            smsService.SendNotification("0917144770", "Your code is 2020");

            INotificationService pushService = new PushNotificationService();
            pushService.SendNotification("UserNew", "You have a new message");
            #endregion


        }
    }
}
