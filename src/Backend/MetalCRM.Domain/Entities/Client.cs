using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MetalCRM.Domain.Entities;

public class Client
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string BankName { get; private set; } = string.Empty;
    public string DocumentName { get; private set; } = string.Empty;
    public string DocumentNumber { get; private set; } = string.Empty;
    public string? CardNumber { get; private set; }
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Client() { }

    public Client(string fullName, string phoneNumber, string bankName, string documentName,
        string documentNumber, string? cardNumber, string? description)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        FullName = Required(Regex.Replace(fullName ?? "", @"\s+", " "), nameof(FullName), 150);
        PhoneNumber = NormalizePhone(phoneNumber);
        BankName = Required(bankName, nameof(BankName), 100);
        DocumentName = Required(documentName, nameof(DocumentName), 100);
        DocumentNumber = Required(documentNumber, nameof(DocumentNumber), 50);

        if (!string.IsNullOrWhiteSpace(cardNumber))
        {
            CardNumber = Regex.Replace(cardNumber, @"[\s-]", "");
            if (!Regex.IsMatch(CardNumber, @"\A[0-9]{12,19}\z"))
                throw Invalid(nameof(CardNumber), "Номер карты должен содержать от 12 до 19 цифр.");
        }

        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (Description?.Length > 512 || Description?.Contains('\0') == true)
            throw Invalid(nameof(Description), "Недопустимое описание. Максимум 512 символов.");
    }

    private static string NormalizePhone(string value)
    {
        var phone = Regex.Replace(value ?? "", @"[\s()-]", "");
        var match = Regex.Match(phone, @"\A(?:\+7|7|8)?([3489][0-9]{9})\z");
        if (!match.Success)
            throw Invalid(nameof(PhoneNumber), "Введите российский номер телефона в формате +7XXXXXXXXXX.");

        return "+7" + match.Groups[1].Value;
    }

    private static string Required(string value, string field, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw Invalid(field, "Обязательное поле.");

        value = value.Trim();
        if (value.Length > maxLength || value.Contains('\0'))
            throw Invalid(field, $"Недопустимое значение. Максимум {maxLength} символов.");

        return value;
    }

    private static ValidationException Invalid(string field, string message) =>
        new(new ValidationResult(message, [field]), null, null);
}
