using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace az_204_serverless_validacao_cpf;

public static class FnValidaCpf
{
    [FunctionName("FnValidaCpf")]
    public static async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)]
        HttpRequest req,
        ILogger log)
    {
        log.LogInformation("Iniciando validação do Cpf.");

        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var cpfRequest = JsonConvert.DeserializeObject<CpfRequest>(requestBody);

        if (string.IsNullOrEmpty(cpfRequest?.Cpf))
        {
            return new BadRequestObjectResult(new
            {
                mensagem = "Por favor, forneça um CPF no corpo da requisição.",
                valido = false
            });
        }

        bool cpfValido = ValidarCPF(cpfRequest.Cpf);

        log.LogInformation("CPF {Cpf} - Validação: {Status}", cpfRequest.Cpf, cpfValido ? "VÁLIDO" : "INVÁLIDO");

        return new OkObjectResult(new CpfResponse(
            cpfRequest.Cpf,
            cpfValido,
            cpfValido ? "CPF válido" : "CPF inválido"
        ));
    }

    private static bool ValidarCPF(string cpf)
    {
        // Remove caracteres não numéricos
        cpf = System.Text.RegularExpressions.Regex.Replace(cpf ?? "", @"[^\d]", "");

        // Verifica se tem 11 dígitos
        if (cpf.Length != 11)
            return false;

        // Verifica se todos os dígitos são iguais (casos inválidos conhecidos)
        bool todosDigitosIguais = true;
        for (int i = 1; i < 11 && todosDigitosIguais; i++)
        {
            if (cpf[i] != cpf[0])
            {
                todosDigitosIguais = false;
            }
        }

        if (todosDigitosIguais)
            return false;

        // Calcula o primeiro dígito verificador
        int soma = 0;
        for (int i = 0; i < 9; i++)
        {
            soma += int.Parse(cpf[i].ToString()) * (10 - i);
        }

        int resto = soma % 11;
        int digitoVerificador1 = resto < 2 ? 0 : 11 - resto;

        if (int.Parse(cpf[9].ToString()) != digitoVerificador1)
            return false;

        // Calcula o segundo dígito verificador
        soma = 0;
        for (int i = 0; i < 10; i++)
        {
            soma += int.Parse(cpf[i].ToString()) * (11 - i);
        }

        resto = soma % 11;
        int digitoVerificador2 = resto < 2 ? 0 : 11 - resto;

        if (int.Parse(cpf[10].ToString()) != digitoVerificador2)
            return false;

        return true;
    }
}

record CpfRequest(string Cpf);

record CpfResponse(string Cpf, bool Valido, string Mensagem);
