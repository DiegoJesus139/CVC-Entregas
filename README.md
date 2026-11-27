# CVC Entregas — Areieiro CVC

## Desenvolvimento
Projeto desenvolvido com apoio de Inteligência Artificial (IA) como ferramenta de produtividade na estruturação de código, consultas e documentação, com validação, testes e integração realizados no ambiente local.

Sistema completo para gestão de pedidos e acompanhamento de entregas diárias da **Areieiro CVC**, composto por aplicativo mobile em **.NET MAUI**, **API REST em ASP.NET Core** e banco de dados **SQL Server**.

## Funcionalidades
- **Login de Operador**: Acesso restrito ao controle de entregas.
- **Menu Principal (`InicioPage`)**: Identidade visual da empresa, botão **+ Nova Entrega** e listagem das entregas pendentes do dia.
- **Ações Rápidas por Entrega**:
  - Abertura direta do endereço no **Google Maps** para rota.
  - Marcação de pedido como **Entregue** com atualização imediata no SQL Server.
- **Cadastro de Pedido (`NovaEntregaPage`)**:
  - Seleção de cliente/depósito com preenchimento automático de endereço.
  - Adição dinâmica de materiais (areia, pedra, pedrisco, tijolo) com quantidade e unidade de medida.
  - Atribuição dinâmica de **Motorista** e **Veículo** cadastrados no banco de dados.

## Demonstração do Aplicativo

### 1. Tela de Login
![Tela de Login](Prints/01-login.jpeg)

### 2. Menu Principal e Entregas Pendentes do Dia
![Menu Principal](Prints/02-menu-principal.jpeg)

### 3. Cadastro de Nova Entrega
![Nova Entrega](Prints/03-nova-entrega.jpeg)

### 4. Adição de Produtos e Atribuição de Motorista/Veículo
![Produtos e Motorista](Prints/04-produtos-motorista.jpeg)

## Tecnologias Utilizadas
- **.NET MAUI** (C# / XAML)
- **ASP.NET Core Web API**
- **Entity Framework Core & SQL Server**