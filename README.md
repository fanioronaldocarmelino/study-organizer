# Study Organizer
![](Assets/Branding/study-organize-logo-claro.png)

**Aplicação desktop para organização de materiais académicos.**

O Study Organizer é um projecto desenvolvido em C# com Windows Forms, destinado a ajudar estudantes a organizar disciplinas, documentos, notas, tarefas e actividades académicas num único ambiente.

## Funcionalidades

- **Visão geral:** acompanhamento de informações e actividades académicas.
- **Biblioteca:** organização de documentos através de disciplinas, pastas e subpastas.
- **Gestão de disciplinas:** criação e organização das disciplinas.
- **Gestão de documentos:** importação, consulta e organização de ficheiros.
- **Notas:** registo de apontamentos associados aos documentos.
- **Tarefas:** acompanhamento de actividades e respectivos estados.
- **Calendário:** organização de eventos académicos.

## Tecnologias utilizadas

- C# 6
- .NET Framework 4.5
- Windows Forms
- Mono
- SQLite

## Capturas de ecrã

### Visão geral
![Dashboard do Study Organizer](docs/images/dashboard.webp)

### Biblioteca
![Biblioteca do Study Organizer](docs/images/biblioteca.webp)

## Arquitectura do projecto

O código está organizado em diferentes camadas:

- `Domain/` — entidades e regras fundamentais do domínio.
- `Application/` — serviços e lógica de aplicação.
- `Infrastructure/` — persistência de dados, repositórios e gestão de ficheiros.
- `Presentation/` — interface gráfica, formulários e componentes visuais.

## Requisitos

- Mono com o compilador `mcs`.
- Windows Forms.
- `Mono.Data.Sqlite`.
- Referências a `System.Windows.Forms`, `System.Drawing` e `System.Data`.

## Compilação e execução no Linux

Na pasta principal do projecto:

```bash
chmod +x build.sh
./build.sh
mono bin/StudyOrganizer.exe
```

O script de compilação utiliza explicitamente a versão C# 6.

## Estado do projecto

**Em desenvolvimento.**

A interface e as funcionalidades continuam a ser aperfeiçoadas. A documentação e os testes serão actualizados à medida que o projecto evoluir.

## Direitos de autor

Copyright (c) 2026 Fânio Carmelino.

Todos os direitos reservados.

Este repositório é disponibilizado publicamente para fins de apresentação e consulta. A publicação do código não concede autorização geral para copiar, modificar, distribuir ou utilizar comercialmente o software.

Para solicitar autorização de utilização, contacte o titular dos direitos de autor.
