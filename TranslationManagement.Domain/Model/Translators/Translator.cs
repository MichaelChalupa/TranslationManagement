using System;
using TranslationManagement.Domain.Common;
using TranslationManagement.Domain.Model.Job;

namespace TranslationManagement.Domain.Model.Translators;

public sealed class Translator
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public decimal HourlyRate { get; private set; }
    public TranslatorStatus Status { get; private set; }
    public string CreditCardNumber { get; private set; } // TODO: Dont store plain string, needs to be encrypted

    private readonly List<TranslationJob> _assignedJobs = [];
    public IReadOnlyCollection<TranslationJob> AssignedJobs => _assignedJobs;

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
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Translator>.Failure(
                new Error("Translator.NameRequired", "Name is required.", ErrorType.Validation, nameof(name)));
        }

        if (string.IsNullOrWhiteSpace(creditCardNumber))
        {
            return Result<Translator>.Failure(new Error(
                "Translator.CreditCardNumberRequired",
                "Credit card number is required.",
                ErrorType.Validation,
                nameof(creditCardNumber)));
        }

        if (hourlyRate < 0)
        {
            return Result<Translator>.Failure(new Error(
                "Translator.HourlyRateNegative",
                "Hourly rate cannot be negative.",
                ErrorType.Validation,
                nameof(hourlyRate)));
        }

        return Result<Translator>.Success(
            new Translator(name.Trim(), hourlyRate, creditCardNumber.Trim()));
    }

    public void UpdateStatus(TranslatorStatus newStatus)
    {
        Status = newStatus; // TODO: Add validation for status transitions
    }

    internal void AddAssignedJob(TranslationJob translationJob)
    {
        if (!_assignedJobs.Contains(translationJob))
        {
            _assignedJobs.Add(translationJob);
        }
    }

    public static TranslatorStatus? TryParseStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        return status.ToLowerInvariant() switch
        {
            "applicant" => TranslatorStatus.Applicant,
            "certified" => TranslatorStatus.Certified,
            "deleted" => TranslatorStatus.Deleted,
            _ => null
        };
    }
}
