# iShopping

Este projeto foi realizado por três alunos da unidade corricular de `Desenvolvimento de Aplicações`.

### Elementos do Grupo:
| Nome | Número |
|------|--------|
| Mika Pranger | 2025191133 |
| Rafael Rego | 2025187613 |
| Tiago Rodrigues | 2025187094 |

# Inicialização do projeto

## Configuração da base de dados

Para configurar a base de dados é necessário iniciar a comand prompt dentro da diretoria do projeto, por exemplo:

```ps
"C:/Users/OMeuUserName/Documents/Github/iShopping"
# ou
"C:/Github/iShopping"
```

O utilizador deve correr os seguintes comandos:

```ps
# Primeiro Comando:
dotnet tool install --global dotnet-ef
# Ou caso já esteja instalado
dotnet tool update --global dotnet-ef

# Segundo Comando:
dotnet ef database update
```
Após estes comandos, a base de dados está pronta para utilização (Apenas se teve sucesso ao correr estes comandos).

## Iniciar o projeto

Caso ainda esteja na `linha de comandos` ou `powershell` pode correr agora:
```ps
dotnet run
```

Ou caso prefira iniciar o projeto através do Visual Studio, pode iniciar o projeto e correr

# Processo de instação

Abaixo estão indicados os vários componentes e softwares obrigatórios para a utilização/desenvolvimento do projeto que é iShopping.

## .NET Desktop Runtime 10

O utilizador deve instalar o runtime do .NET 10 através [deste link](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) para poder aceder à aplicação. Sem este componente, a aplicação irá recusar a iniciar devido à natureza do seu desenvolvimento.

## SQL Server Express 2022

A base de dados utilizada por este projeto consiste no SQL Server Express 2022 sem restrições, para a instalação desta base de dados, o utilizador deve instalar este software através [deste link](https://www.microsoft.com/en-us/download/details.aspx?id=104781&lc=1033&msockid=2312f76447ce629411ede00546e463e4).

Durante a instalação o utilizador deve aceitar todos os valores "default", ou seja, o nome do servidor terá de ser `SQLEXPRESS` e não devem ser atribuidas configurações de utilizadores, pois este projeto assume que a base de dados está no mesmo Computador e no mesmo utilizador.

### SQL Server Management Studio (Opcional)

Esta ferramenta não é obrigatória mas ajuda bastante para perceber a estrutura da base de dados.

## Visual Studio 2026 (Opcional)

Para o desenvolvimento, sendo que o projeto consiste em Windows Forms, a única ferramenta que permite desenvolver este tipo de projeto é o Visual Studio, não tem de ser a versão de 2026 mas é o mais recomendado.

Pode instalar o IDE através [deste link](https://visualstudio.microsoft.com/downloads/).

### Componentes VS 2026

Apenas será preciso do componente `.NET Desktop Development` para poder compilar projetos WinForms.

---

### Versões do Readme
O `readme` do projeto é feito em duas versões exatamente iguais, uma dentro do projeto, que pode ser vista no GitHub [aqui](https://github.com/devcacti/iShopping) e outra que faz parte dos requisitos da entrega do projeto. Apenas diferem no nome do ficheiro, a versão do projeto é `README.md` e a versão da entrega do projeto é `readme.txt`.
