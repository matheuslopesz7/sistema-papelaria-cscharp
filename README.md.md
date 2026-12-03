# Sistema Gerenciador de Papelaria

Projeto desenvolvido em C# (Windows Forms) integrado ao banco de dados MySQL, utilizando arquitetura dividida em camadas (`Connection`, `Model`, `DAO` e `View`).

## Integrantes
- Matheus Correa Lopes - RA:924110939

## Tecnologias
- C# (.NET Framework / Windows Forms)
- MySQL Server (conector `MySql.Data`)

## O que o sistema faz
- Tela de login com validação no banco
- Tela inicial com resumo de vendas, estoque e produtos abaixo do mínimo
- Cadastro, edição, busca e exclusão de Produtos, Categorias, Clientes, Fornecedores e Usuários
- Frente de caixa (PDV) para registrar vendas e dar baixa automática no estoque
- Histórico de movimentações de estoque (entradas e saídas)
- Consulta de vendas realizadas por período

## Arquivos do projeto
- `SistemaPapelaria/` - Código-fonte da aplicação
- `SistemaPapelaria.slnx` - Solução do Visual Studio
- `banco_papelaria.sql` - Script para criar o banco de dados e as tabelas
- `DER_Papelaria.pdf` - Diagrama Entidade-Relacionamento do banco

## Como rodar na sua máquina
1. Abra o MySQL Workbench, importe e execute o arquivo `banco_papelaria.sql` para criar o banco `papelaria_db`.
2. Abra o arquivo `SistemaPapelaria.slnx` no Visual Studio.
3. Confira se o usuário e senha no arquivo `Connection/Conexao.cs` batem com os do seu MySQL local.
4. Execute o projeto (`Ctrl + F5`).
5. Entre no sistema usando:
   - **Usuário:** `admin`
   - **Senha:** `1234`