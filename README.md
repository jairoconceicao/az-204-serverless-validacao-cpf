# DIO Microsoft Certification Challenge #4 - AZ 204

## Desafio de projeto - Criando um Microserviço Serverless para Validação de CPF

Demonstração de um microserviço em Azure Functions para a validação de CPF.

O serviço é acessado via solicitação POST, recebe um objeto com o atributo de CPF e devolve um objeto de retorno, conforme exemplo abaixo:

```http
POST http://localhost:7071/api/FnValidaCpf
{
    "cpf": "24149085056"
}

Returns:
{
    "cpf": "24149085056",
    "valido": true,
    "mensagem": "CPF válido"
}
```
