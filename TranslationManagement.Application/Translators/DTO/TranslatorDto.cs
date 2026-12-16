using System;
using TranslationManagement.Domain.Model.Translator;

namespace TranslationManagement.Application.Translators.DTO;

public sealed record TranslatorDto(
int Id,
string Name,
decimal HourlyRate,
TranslatorStatus Status); //TODO: status
