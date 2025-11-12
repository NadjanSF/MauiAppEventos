# 🚀 Cadastro de Eventos - Agenda 15

Este é um projeto de estudo desenvolvido para a Agenda 15 do curso de Programação Mobile I, focado em consolidar os conceitos de .NET MAUI, XAML e C#.

O projeto consiste numa aplicação de duas páginas para o cadastro e resumo de eventos, aplicando conceitos-chave de Orientação a Objetos e `BindingContext`.

## ✨ Personalização "Tema"

Para além dos requisitos da atividade, o design da aplicação foi totalmente personalizado para um tema "Chique":
* **Fundo Gradiente:** Todas as páginas utilizam um fundo `LinearGradientBrush` que vai do preto (`#FF000000`) a um cinza-carvão escuro (`#FF212121`).
* **Título Neon Dourado:** Os títulos das páginas (como "Novo Evento") usam uma cor Dourada (`#FFD700`) com um efeito de sombra (`<Shadow>`) Dourado Claro (`#FFFFE0`) para criar um brilho "neon".
* **Paleta de Cores:** Toda a paleta de cores foi ajustada para ser legível e elegante sobre o fundo escuro (texto branco, botões dourados).

## ✅ Requisitos da Atividade Cumpridos

### 1. Model e BindingContext (Requisito 1)

* Foi criada a classe `Models/Evento.cs` para representar o evento.
* Esta `Model` é preenchida na `CadastroEventoPage.xaml.cs` e enviada para a `ResumoEventoPage` através da propriedade `BindingContext`.
* **Propriedades Calculadas:** A `Model` contém a lógica de negócio para calcular:
    * `CustoTotal`: `(CustoPorParticipante * NumeroParticipantes)`
    * `Duracao`: `(DataTermino - DataInicio)`

### 2. Cálculo de Duração com DateTime e TimeSpan (Requisito 2)

* A propriedade `Duracao` na `Model` é do tipo `TimeSpan` e é calculada subtraindo dois objectos `DateTime`.
* Na tela de resumo, o resultado é exibido em dias usando a formatação de `Binding`: `{Binding Evento.Duracao.Days}`.

### 3. Apresentação em Nova Página (Requisito 3)

* Ao clicar em "Cadastrar Evento", o objeto `Evento` preenchido é passado via `BindingContext` para a