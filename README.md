# Projeto: Contratos de Nulidade com Atributos em C#

Este projeto demonstra o uso de **atributos de nulidade** em C#, com base no material do professor Everton Foz.

## Conceitos Demonstrados
- Tipos nuláveis (`T?`) e não nuláveis (`T`)
- Atributos:
  - `[NotNull]`
  - `[NotNullWhen(true)]`
  - `[MemberNotNull]`
  - `[DisallowNull]`
  - `[AllowNull]`
- Associações 0..1 e 1..1
- Guards e exceções
- Contratos executáveis

## Estrutura

```
ProjetoNulidade/
├── Models/
│   ├── Person.cs
│   ├── Passport.cs
├── Services/
│   ├── Guard.cs
│   ├── UserService.cs
└── Program.cs
```

## Execução

Compile e rode com o .NET CLI:

```bash
dotnet new console -n ProjetoNulidade
dotnet run
```

---

**Autor:** Nicolas Gabriel Brunismann  
**Professor:** Everton Foz  
**Matéria:** Programação Orientada a Objetos - UTFPR
