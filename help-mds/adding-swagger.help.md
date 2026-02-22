# Documentação Básica com Swagger

O Swagger na versão <PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />
que é a que estamos usando infere muita coisa automaticamente pelo código

Sendo assim o básico está quase tudo documentado, o que é necessário adicionar para uma
versão básica de documentação aceitável é os Status Codes produzidos (ex: 200, 400, 404...)

Sendo mais específico o Swagger ja irá inferir os códigos de sucesso padrão (2**), portanto,
teremos que informar os outros códigos de resposta, como (3**, 4** e 5**), que pode produzir

O exemplo abaixo mostra o cabeçalho de um Post, com erros 400 e 500, vale lembrar que o 
201 (created) já é automaticamente inferido, se por algum motivo quiser mudar tem que fazer manual

```bash
...

[HttpPost]
// 201 Auto Inferido
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public async Metodo()

...
```
