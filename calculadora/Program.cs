var builder = WebApplication.CreateBuilder(args);

//builder.WebHost.UseUrls("http://localhost:8000");
var app = builder.Build();


app.MapGet("/", () => {
   return new{ mensagem= "API em execução . . ."};
}); 
/*
app.MapGet("/calcula/{opcao}/{valor1}/{valor2}",(int opcao, int valor1, int valor2) => {
    switch(opcao){
        case 1:
            return new { mensagem= $"Execução do caso 1: {valor1} + {valor2} = {valor1 + valor2}"};
        case 2:
            return new { mensagem= $"Execução do caso 2: {valor1} - {valor2} = {valor1 - valor2}"};
        case 3:
            return new { mensagem= $"Execução do caso 3: {valor1} * {valor2} = {valor1 * valor2}"};
        case 4:
            if (valor2 == 0) {

            return new { mensagem = "Erro: Divisão por zero não é permitida."};


            }
               return new { mensagem= $"Execusão do caso 4: {valor1} / {valor2} = {valor1 / valor2}"};

                default:
                    return new {mensagem = "Opção inválida: " + opcao};
    }
    
});
*/

app.MapGet("/calcula/soma/{a}/{b}",(int a, int b) => {


            return new { mensagem= $"Execução do caso 1: {a} + {b} = {a + b}"};

            return new { mensagem = "Erro: Divisão por zero não é permitida."};


});

app.MapGet("/calcula/subtracao/{a}/{b}",(int opcao, int a, int b) => {

            return new { mensagem= $"Execução do caso 1: {a} - {b} = {a - b}"};

            return new { mensagem = "Erro: Subtração por zero não é permitida."};


});
app.MapGet("/calcula/multiplicacao/{a}/{b}",(int a, int b) => {

             return new { mensagem= $"Execução do caso 1: {a} * {b} = {a * b}"};

             return new { mensagem = "Erro: Subtração por zero não é permitida."};


});
app.MapGet("/calcula/divisao/{a}/{b}",(int a, int b) => {

            return new { mensagem= $"Execução do caso 1: {a} / {b} = {a / b}"};

            return new { mensagem = "Erro: Divisão por zero não é permitida."};

});

app.MapGet("/saudacao", () => new {mensagem="Olá, mundo!" });

app.Run();