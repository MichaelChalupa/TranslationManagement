using System;

namespace TranslationManagement.Domain.Model.Job;

public class TranslationJob
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public JobStatus Status { get; set; }
    public string OriginalContent { get; set; }
    public string TranslatedContent { get; set; }
    public double Price { get; set; }

    private TranslationJob() { } // TODO: check if needed

    private TranslationJob(string customerName, string originalContent, string translatedContent, double price)
    {
        CustomerName = customerName;
        OriginalContent = originalContent;
        TranslatedContent = translatedContent;
        Status = JobStatus.New;
        Price = price;
    }

    public static TranslationJob CreateNewJob(string customerName, string originalContent, string translatedContent, double price)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException("Customer name is required.", nameof(customerName));
        }
        if (string.IsNullOrWhiteSpace(originalContent))
        {
            throw new ArgumentException("Original content is required.", nameof(originalContent));
        } 
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        }
            
        return new TranslationJob(customerName.Trim(), originalContent.Trim(), translatedContent, price);
    }
}
