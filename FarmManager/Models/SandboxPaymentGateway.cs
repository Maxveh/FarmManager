namespace FarmManager.Models
{
    public class SandboxPaymentGateway
    {
        public async Task<(bool Success, string TransactionId)> InitiatePayment(decimal amount, string paymentMethod, string cardNumber, string expiryDate, string cvv)
        {
            // Simulate payment processing delay
            await Task.Delay(2000);

            // Simulate card validation (you can add more robust validation if needed)
            if (cardNumber.Length != 16 || !int.TryParse(cvv, out _))
            {
                return (false, null);
            }

            // Generate a unique transaction ID
            string transactionId = Guid.NewGuid().ToString();

            // In a real-world scenario, you'd initiate the payment with a payment provider here
            // For this sandbox, we'll just return success and the transaction ID
            return (true, transactionId);
        }

        public async Task<bool> ConfirmPayment(string transactionId)
        {
            // Simulate confirmation delay
            await Task.Delay(1000);

            // In a real-world scenario, you'd check the payment status with the payment provider
            // For this sandbox, we'll just return true
            return true;
        }


        public static bool ProcessPayment(string cardNumber, string expiryDate, string cvv, decimal amount)
            {
                // Simulate payment processing
                // In a real-world scenario, this would integrate with an actual payment gateway
                return cardNumber.Length == 16 && !string.IsNullOrEmpty(expiryDate) && cvv.Length == 3;
            }
        
    }
}
