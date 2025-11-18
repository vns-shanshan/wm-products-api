namespace WM.Products.Services
{
    public interface INotify
    {
        void Notify(string userId, string message);
    }

    public class NotifyService : INotify
    {
        public void Notify(string userId, string message)
        {
            Console.WriteLine($"Sending message...{userId} - {message}");
        }
    }
}
