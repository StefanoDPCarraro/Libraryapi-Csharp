# Migrations com Entity Framework

Primeiro passo: Entity Framework baixado, valide usando

```bash
dotnet ef
```

Se aparecer uma resposta com o unicórnio assim pode prosseguir, senão problemas com o path do .net:

```bash

                     _/\__
               ---==/    \\
         ___  ___   |.    \|\
        | __|| __|  |  )   \\\
        | _| | _|   \_/ |  //|\\
        |___||_|       /   \\\/\\

```

# Primeira Migration

Antes de prosseguir para a primeira migration certifique-se de que seu projeto esta buildando,
a migration não ira rodar até o projeto não buildar sem erros (warnings não tem problema).
Certifique-se também de estar na raiz do .net e não na raiz do projeto, nesse caso seria a
pat
Tendo uma tabela do Entity Framework em AppDbContext, rode o comando para fazer as migrations:

```bash
dotnet ef migrations add InitialCreate
```

Se der tudo certo virá a resposta assim:

```bash
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

Se for assim, perceberá que 3 arquivos foram criados:

- timestamp_InitialCreate.cs
- timestamp_InitialCreate.Designer.cs
- AppDbContextModelSnapshot.cs

Os primeiros 2 serão criados sempre que houver uma migration, já o último por sua vez é criado apenas
na primeira migration e apenas atualizado nas outras, ela sempre guarda o estado atual do banco pos migration

Caso esteja conforme o esperado, pode continuar para fazer o update do banco de dados
conforme a nova migration, utilizando o seguinte comando:

```bash
dotnet ef database update
```

Este comando faz os seguintes passos:

1 - Procura se existe uma tabela chamada "__EFMigrationsHistory", caso não existir cria
2 - Procura na tabela "__EFMigrationsHistory" por itens já executados
3 - Procura na pasta Migrations por migrações
4 - Executa as Migrations que simultaneamente estiverem na pasta Migrations e não estiverem na "__EFMigrationsHistory"
5 - Adiciona as Migrations que acabou de executar na "__EFMigrationsHistory"

Final do comando (de exemplo):

```bash
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (9ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE books (
          "Id" uuid NOT NULL,
          "Title" text NOT NULL,
          "Author" text NOT NULL,
          "IsAvailiable" boolean NOT NULL,
          CONSTRAINT "PK_books" PRIMARY KEY ("Id")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20260211215411_InitialCreate', '8.0.24');
```