using System;

using TranslationManagement.Domain.Common;

namespace TranslationManagement.Domain.Model.Translator;

public sealed class Translator
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public decimal HourlyRate { get; private set; }
    public TranslatorStatus Status { get; private set; }
    public string CreditCardNumber { get; private set; } // TODO: In a real application, you would not store credit card numbers in plain text.

    private Translator() { }

    private Translator(string name, decimal hourlyRate, string creditCardNumber)
    {
        Name = name;
        HourlyRate = hourlyRate;
        CreditCardNumber = creditCardNumber;
        Status = TranslatorStatus.Applicant;
    }

    public static Result<Translator> CreateApplicant(
        string name,
        decimal hourlyRate,
        string creditCardNumber)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add(new Error("name", "Name is required."));
        }

        if (string.IsNullOrWhiteSpace(creditCardNumber))
        {
            errors.Add(new Error(
                "creditCardNumber",
                "Credit card number is required."));
        }

        if (hourlyRate < 0)
        {
            errors.Add(new Error(
                "hourlyRate",
                "Hourly rate cannot be negative."));
        }

        if (errors.Count > 0)
        {
            return Result<Translator>.ValidationFailure([.. errors]);
        }

        return Result<Translator>.Success(
            new Translator(name.Trim(), hourlyRate, creditCardNumber.Trim()));
    }

    public void Certify() => Status = TranslatorStatus.Certified;
}
