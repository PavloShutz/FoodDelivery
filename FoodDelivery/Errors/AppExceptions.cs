namespace FoodDelivery.Api.Errors;

public class NotFoundException(string entityName, object key) : Exception($"{entityName} з id {key} не знайдено") {}
public class ConflictException(string message) : Exception(message) {}

// У цій роботі не кидається: знадобиться для правил предметної області в ПР №8
public class BusinessRuleException(string message) : Exception(message) {}
