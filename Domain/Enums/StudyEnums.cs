// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

namespace StudyOrganizer.Domain.Enums
{
    public enum EstadoLeitura
    {
        PorLer = 0,
        EmLeitura = 1,
        Concluido = 2
    }

    public enum EstadoTarefa
    {
        Pendente = 0,
        EmAndamento = 1,
        Concluida = 2
    }

    public enum PrioridadeTarefa
    {
        Baixa = 0,
        Media = 1,
        Alta = 2
    }

    public enum TipoEvento
    {
        Teste = 0,
        Exame = 1,
        Trabalho = 2,
        Apresentacao = 3,
        Outro = 4
    }
}
