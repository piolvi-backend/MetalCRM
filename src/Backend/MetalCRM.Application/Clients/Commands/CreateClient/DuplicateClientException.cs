namespace MetalCRM.Application.Clients.Commands.CreateClient;

public sealed class DuplicateClientException(Exception? innerException = null)
    : Exception("Клиент с таким ФИО и телефоном уже существует.", innerException);
