
# Arquitectura do Study Organizer

## Organização geral

O projecto está dividido em quatro camadas principais:

### Domain
Contém as entidades e enumerações fundamentais do sistema.

### Application
Contém os serviços responsáveis pela lógica da aplicação.

### Infrastructure
Responsável pela ligação à base de dados SQLite, repositórios e leitura de metadados dos documentos.

### Presentation
Contém a interface gráfica Windows Forms, os formulários, os controlos visuais e o tema da aplicação.

## Estrutura de directórios

```text
StudyOrganizer/
├── Application/
│   └── Services/
├── Domain/
│   ├── Enums/
│   └── Entities/
├── Infrastructure/
│   ├── Database/
│   ├── Repositories/
│   └── FileManagement/
├── Presentation/
│   ├── Controls/
│   ├── Forms/
│   │   └── Dialogs/
│   └── Theme/
├── docs/
├── .gitignore
├── README.md
├── StudyOrganizer.csproj
└── build.sh
```
