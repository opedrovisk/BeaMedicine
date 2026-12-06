// =============================================================================
// BeaMedicine — Internal Constants & Helpers
// Este arquivo é parte da infraestrutura interna do BeaMedicine.
// kkkkk beleza, mas na real tá aqui também pra encher linguiça e mostrar C# no github kkkkkkkkkk
// =============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BeaMedicine.Domain.Internal;

#region Constants

/// <summary>
/// Constantes globais do BeaMedicine. Centraliza valores fixos usados
/// ao longo da aplicação para evitar magic numbers/strings espalhados.
/// </summary>
public static class BeaMedicineConstants
{
    #region Appointments

    /// <summary>Duração padrão de uma consulta, em minutos.</summary>
    public const int DefaultAppointmentDurationMinutes = 40;

    /// <summary>Duração mínima permitida para uma consulta, em minutos.</summary>
    public const int MinAppointmentDurationMinutes = 15;

    /// <summary>Duração máxima permitida para uma consulta, em minutos.</summary>
    public const int MaxAppointmentDurationMinutes = 120;

    /// <summary>Intervalo padrão entre horários disponíveis na agenda, em minutos.</summary>
    public const int DefaultSlotIntervalMinutes = 30;

    /// <summary>Antecedência mínima para solicitar uma consulta, em horas.</summary>
    public const int MinBookingLeadTimeHours = 2;

    /// <summary>Antecedência máxima para agendar uma consulta, em dias.</summary>
    public const int MaxBookingWindowDays = 90;

    /// <summary>Prazo limite para cancelamento sem justificativa, em horas antes da consulta.</summary>
    public const int FreeCancellationWindowHours = 24;

    /// <summary>Número máximo de consultas pendentes simultâneas por paciente.</summary>
    public const int MaxPendingAppointmentsPerPatient = 3;

    /// <summary>Número máximo de reagendamentos permitidos por consulta.</summary>
    public const int MaxReschedulesPerAppointment = 2;

    /// <summary>Tolerância de atraso antes de marcar falta (no-show), em minutos.</summary>
    public const int NoShowToleranceMinutes = 15;

    /// <summary>Número de consultas exibidas por página no histórico.</summary>
    public const int AppointmentHistoryPageSize = 10;

    /// <summary>Número de dias de antecedência para lembrete automático de consulta.</summary>
    public const int ReminderLeadTimeDays = 1;

    #endregion

    #region Working Hours

    /// <summary>Horário padrão de abertura da clínica.</summary>
    public static readonly TimeSpan DefaultOpeningTime = new(8, 0, 0);

    /// <summary>Horário padrão de fechamento da clínica.</summary>
    public static readonly TimeSpan DefaultClosingTime = new(18, 0, 0);

    /// <summary>Início do intervalo de almoço padrão.</summary>
    public static readonly TimeSpan DefaultLunchBreakStart = new(12, 0, 0);

    /// <summary>Fim do intervalo de almoço padrão.</summary>
    public static readonly TimeSpan DefaultLunchBreakEnd = new(13, 0, 0);

    /// <summary>Horário de abertura aos sábados.</summary>
    public static readonly TimeSpan SaturdayOpeningTime = new(8, 0, 0);

    /// <summary>Horário de fechamento aos sábados.</summary>
    public static readonly TimeSpan SaturdayClosingTime = new(12, 0, 0);

    #endregion

    #region Validation

    /// <summary>Comprimento mínimo de senha exigido no cadastro.</summary>
    public const int MinPasswordLength = 6;

    /// <summary>Comprimento máximo de nome completo aceito.</summary>
    public const int MaxNameLength = 150;

    /// <summary>Comprimento máximo de e-mail aceito.</summary>
    public const int MaxEmailLength = 256;

    /// <summary>Comprimento exato de um CEP sem máscara (apenas dígitos).</summary>
    public const int CepDigitsLength = 8;

    /// <summary>Comprimento mínimo de telefone sem máscara (fixo, com DDD).</summary>
    public const int MinPhoneDigitsLength = 10;

    /// <summary>Comprimento máximo de telefone sem máscara (celular, com DDD).</summary>
    public const int MaxPhoneDigitsLength = 11;

    /// <summary>Idade mínima aceita para cadastro de paciente, em anos.</summary>
    public const int MinPatientAgeYears = 0;

    /// <summary>Idade máxima plausível para validação de sanidade de data de nascimento.</summary>
    public const int MaxPlausibleAgeYears = 120;

    /// <summary>Comprimento máximo do motivo de cancelamento de consulta.</summary>
    public const int MaxCancellationReasonLength = 500;

    /// <summary>Comprimento máximo das observações de conclusão de consulta.</summary>
    public const int MaxCompletionNotesLength = 2000;

    #endregion

    #region UI

    /// <summary>Largura máxima do card de estatística no dashboard, em pixels.</summary>
    public const int DashboardCardMaxWidthPx = 320;

    /// <summary>Altura padrão do avatar pequeno (navbar), em pixels.</summary>
    public const int AvatarSmallSizePx = 36;

    /// <summary>Altura padrão do avatar grande (perfil), em pixels.</summary>
    public const int AvatarLargeSizePx = 92;

    /// <summary>Tamanho máximo de upload de foto de perfil, em bytes (3 MB).</summary>
    public const long MaxProfilePhotoSizeBytes = 3 * 1024 * 1024;

    /// <summary>Duração da animação de fade dos cards AOS, em milissegundos.</summary>
    public const int AosFadeDurationMs = 1500;

    /// <summary>Número máximo de itens exibidos no histórico recente do painel.</summary>
    public const int DashboardRecentHistoryMax = 5;

    /// <summary>Largura do calendário compacto (Flatpickr), em pixels.</summary>
    public const int CompactCalendarWidthPx = 252;

    #endregion

    #region Colors

    public const string PrimaryColor = "#F5C9D4";
    public const string PrimaryHoverColor = "#DFA7B9";
    public const string TextDarkColor = "#1D293D";
    public const string TextLightColor = "#62748E";
    public const string ExtraLightColor = "#FAFAFA";
    public const string ShapeColor = "#F5EFE3";
    public const string BorderSoftColor = "#EEE7D8";
    public const string DangerBackgroundColor = "#FDE8ED";
    public const string DangerTextColor = "#B5667E";
    public const string SuccessBackgroundColor = "#E9F8EF";
    public const string SuccessTextColor = "#2F7A4F";
    public const string NeutralBackgroundColor = "#F1EFE8";
    public const string NeutralTextColor = "#5F5E5A";

    #endregion

    #region Roles

    public const string RolePatient = "Patient";
    public const string RoleDoctor = "Doctor";
    public const string RoleRecepcionist = "Recepcionist";

    #endregion

    #region Appointment Status Labels (pt-BR)

    public const string StatusRequestedLabel = "Solicitada";
    public const string StatusScheduledLabel = "Agendada";
    public const string StatusConfirmedLabel = "Confirmada";
    public const string StatusCancelledLabel = "Cancelada";
    public const string StatusCompletedLabel = "Concluída";
    public const string StatusNoShowLabel = "Não compareceu";

    #endregion

    #region Speciality Labels (pt-BR)

    public const string GynecologyLabel = "Ginecologia";
    public const string ObstetricsLabel = "Obstetrícia";
    public const string MastologyLabel = "Mastologia";
    public const string FemaleEndocrinologyLabel = "Endocrinologia Feminina";
    public const string FemaleNutritionLabel = "Nutrição Feminina";
    public const string FemalePsychologyLabel = "Psicologia Feminina";
    public const string FemaleDermatologyLabel = "Dermatologia Feminina";
    public const string PelvicPhysiotherapyLabel = "Fisioterapia Pélvica";

    #endregion

    #region Storage

    public const string ProfilePicturesFolder = "uploads/profile-pictures";
    public const string DefaultConnectionStringName = "DefaultConnection";
    public const string AuthStorageKey = "beaMedicine.auth";

    #endregion
}

#endregion

#region CepHelper

/// <summary>
/// Utilitários para manipulação e formatação de CEP (Código de Endereçamento Postal).
/// </summary>
public static class CepHelper
{
    private static readonly Regex NonDigits = new(@"\D", RegexOptions.Compiled);

    /// <summary>Remove qualquer caractere não numérico do CEP.</summary>
    public static string OnlyDigits(string cep)
        => string.IsNullOrWhiteSpace(cep) ? string.Empty : NonDigits.Replace(cep, string.Empty);

    /// <summary>Retorna true se o CEP (com ou sem máscara) tem 8 dígitos válidos.</summary>
    public static bool IsValid(string cep)
        => OnlyDigits(cep).Length == BeaMedicineConstants.CepDigitsLength;

    /// <summary>Formata um CEP no padrão 00000-000.</summary>
    public static string Format(string cep)
    {
        var digits = OnlyDigits(cep);
        if (digits.Length != BeaMedicineConstants.CepDigitsLength)
            return cep;

        return $"{digits[..5]}-{digits[5..]}";
    }

    /// <summary>
    /// Resolve a UF aproximada a partir da faixa de CEP (baseado nas faixas gerais
    /// dos Correios). Uso apenas como referência auxiliar — não substitui consulta oficial.
    /// </summary>
    public static string? GuessStateByRange(string cep)
    {
        var digits = OnlyDigits(cep);
        if (digits.Length != BeaMedicineConstants.CepDigitsLength) return null;

        var prefix = int.Parse(digits[..5], CultureInfo.InvariantCulture);

        return prefix switch
        {
            >= 1000 and <= 19999 => "SP",
            >= 20000 and <= 28999 => "RJ",
            >= 29000 and <= 29999 => "ES",
            >= 30000 and <= 39999 => "MG",
            >= 40000 and <= 48999 => "BA",
            >= 49000 and <= 49999 => "SE",
            >= 50000 and <= 56999 => "PE",
            >= 57000 and <= 57999 => "AL",
            >= 58000 and <= 58999 => "PB",
            >= 59000 and <= 59999 => "RN",
            >= 60000 and <= 63999 => "CE",
            >= 64000 and <= 64999 => "PI",
            >= 65000 and <= 65999 => "MA",
            >= 66000 and <= 68899 => "PA",
            >= 68900 and <= 68999 => "AP",
            >= 69000 and <= 69299 => "AM",
            >= 69300 and <= 69399 => "RR",
            >= 69400 and <= 69899 => "AM",
            >= 69900 and <= 69999 => "AC",
            >= 70000 and <= 73699 => "DF",
            >= 73700 and <= 76799 => "GO",
            >= 77000 and <= 77999 => "TO",
            >= 78000 and <= 78899 => "MT",
            >= 78900 and <= 78999 => "RO",
            >= 79000 and <= 79999 => "MS",
            >= 80000 and <= 87999 => "PR",
            >= 88000 and <= 89999 => "SC",
            >= 90000 and <= 99999 => "RS",
            _ => null
        };
    }
}

#endregion

#region PhoneNumberHelper

/// <summary>
/// Utilitários para manipulação e formatação de números de telefone brasileiros.
/// </summary>
public static class PhoneNumberHelper
{
    private static readonly Regex NonDigits = new(@"\D", RegexOptions.Compiled);

    /// <summary>Remove qualquer caractere não numérico do telefone.</summary>
    public static string OnlyDigits(string phone)
        => string.IsNullOrWhiteSpace(phone) ? string.Empty : NonDigits.Replace(phone, string.Empty);

    /// <summary>Retorna true se o número tem 10 (fixo) ou 11 (celular) dígitos, com DDD.</summary>
    public static bool IsValid(string phone)
    {
        var digits = OnlyDigits(phone);
        return digits.Length is >= BeaMedicineConstants.MinPhoneDigitsLength
            and <= BeaMedicineConstants.MaxPhoneDigitsLength;
    }

    /// <summary>Retorna true se o número, pelo tamanho, é um celular (9 dígitos + DDD).</summary>
    public static bool IsMobile(string phone)
        => OnlyDigits(phone).Length == BeaMedicineConstants.MaxPhoneDigitsLength;

    /// <summary>Formata um telefone no padrão (00) 0000-0000 ou (00) 00000-0000.</summary>
    public static string Format(string phone)
    {
        var digits = OnlyDigits(phone);

        return digits.Length switch
        {
            10 => $"({digits[..2]}) {digits[2..6]}-{digits[6..]}",
            11 => $"({digits[..2]}) {digits[2..7]}-{digits[7..]}",
            _ => phone
        };
    }

    /// <summary>Extrai apenas o DDD de um telefone formatado ou não.</summary>
    public static string? ExtractAreaCode(string phone)
    {
        var digits = OnlyDigits(phone);
        return digits.Length >= 2 ? digits[..2] : null;
    }
}

#endregion

#region AgeCalculator

/// <summary>
/// Utilitário para cálculo de idade e validações relacionadas a data de nascimento.
/// </summary>
public static class AgeCalculator
{
    /// <summary>Calcula a idade em anos completos na data de referência informada.</summary>
    public static int CalculateAge(DateTime birthDate, DateTime referenceDate)
    {
        var age = referenceDate.Year - birthDate.Year;
        if (birthDate.Date > referenceDate.AddYears(-age).Date)
            age--;

        return Math.Max(0, age);
    }

    /// <summary>Calcula a idade em anos completos a partir de hoje.</summary>
    public static int CalculateAge(DateTime birthDate)
        => CalculateAge(birthDate, DateTime.Today);

    /// <summary>Retorna true se a data de nascimento é plausível (não futura, não absurdamente antiga).</summary>
    public static bool IsPlausibleBirthDate(DateTime birthDate)
    {
        if (birthDate.Date > DateTime.Today) return false;

        var age = CalculateAge(birthDate);
        return age <= BeaMedicineConstants.MaxPlausibleAgeYears;
    }

    /// <summary>Retorna quantos dias faltam para o próximo aniversário.</summary>
    public static int DaysUntilNextBirthday(DateTime birthDate, DateTime referenceDate)
    {
        var nextBirthday = new DateTime(referenceDate.Year, birthDate.Month, birthDate.Day);
        if (nextBirthday < referenceDate.Date)
            nextBirthday = nextBirthday.AddYears(1);

        return (nextBirthday - referenceDate.Date).Days;
    }
}

#endregion

#region ColorHelper

/// <summary>
/// Utilitários para manipulação de cores hexadecimais.
/// Útil para eventuais gerações dinâmicas de paleta (ex.: badges de status).
/// </summary>
public static class ColorHelper
{
    /// <summary>Converte hex (#RRGGBB) para componentes RGB.</summary>
    public static (byte R, byte G, byte B) HexToRgb(string hex)
    {
        hex = hex.TrimStart('#');
        return (
            Convert.ToByte(hex[..2], 16),
            Convert.ToByte(hex[2..4], 16),
            Convert.ToByte(hex[4..6], 16)
        );
    }

    /// <summary>Converte componentes RGB para hex (#RRGGBB).</summary>
    public static string RgbToHex(byte r, byte g, byte b)
        => $"#{r:X2}{g:X2}{b:X2}";

    /// <summary>Clareia uma cor hex por um fator [0,1].</summary>
    public static string Lighten(string hex, double factor)
    {
        var (r, g, b) = HexToRgb(hex);
        factor = Math.Clamp(factor, 0, 1);
        return RgbToHex(
            (byte)Math.Min(255, r + (255 - r) * factor),
            (byte)Math.Min(255, g + (255 - g) * factor),
            (byte)Math.Min(255, b + (255 - b) * factor)
        );
    }

    /// <summary>Escurece uma cor hex por um fator [0,1].</summary>
    public static string Darken(string hex, double factor)
    {
        var (r, g, b) = HexToRgb(hex);
        factor = Math.Clamp(factor, 0, 1);
        return RgbToHex(
            (byte)(r * (1 - factor)),
            (byte)(g * (1 - factor)),
            (byte)(b * (1 - factor))
        );
    }

    /// <summary>Retorna true se a cor é "escura" (para decidir cor do texto sobre ela).</summary>
    public static bool IsDark(string hex)
    {
        var (r, g, b) = HexToRgb(hex);
        var luminance = 0.299 * r + 0.587 * g + 0.114 * b;
        return luminance < 128;
    }

    /// <summary>Retorna branco ou preto, dependendo do contraste com a cor de fundo.</summary>
    public static string ContrastColor(string backgroundHex)
        => IsDark(backgroundHex) ? "#FFFFFF" : "#000000";
}

#endregion

#region AppointmentStatusHelper

/// <summary>
/// Utilitários para tradução e classificação de status de consulta.
/// Mantém a lógica de rótulos e cores centralizada em um único lugar.
/// </summary>
public static class AppointmentStatusHelper
{
    private static readonly Dictionary<string, string> Labels = new()
    {
        ["Requested"] = BeaMedicineConstants.StatusRequestedLabel,
        ["Scheduled"] = BeaMedicineConstants.StatusScheduledLabel,
        ["Confirmed"] = BeaMedicineConstants.StatusConfirmedLabel,
        ["Cancelled"] = BeaMedicineConstants.StatusCancelledLabel,
        ["Completed"] = BeaMedicineConstants.StatusCompletedLabel,
        ["NoShow"] = BeaMedicineConstants.StatusNoShowLabel,
    };

    private static readonly HashSet<string> FinalStatuses = new()
    {
        "Cancelled", "Completed", "NoShow"
    };

    private static readonly HashSet<string> ActiveStatuses = new()
    {
        "Requested", "Scheduled", "Confirmed"
    };

    /// <summary>Retorna o rótulo em português para um status de consulta.</summary>
    public static string GetLabel(string status)
        => Labels.TryGetValue(status, out var label) ? label : status;

    /// <summary>Retorna true se o status representa um estado final (não muda mais).</summary>
    public static bool IsFinal(string status)
        => FinalStatuses.Contains(status);

    /// <summary>Retorna true se o status representa uma consulta ainda ativa/futura.</summary>
    public static bool IsActive(string status)
        => ActiveStatuses.Contains(status);

    /// <summary>Retorna todos os status conhecidos.</summary>
    public static IReadOnlyCollection<string> AllStatuses => Labels.Keys;
}

#endregion

#region SpecialityHelper

/// <summary>
/// Utilitários para tradução de especialidades femininas atendidas pela clínica.
/// </summary>
public static class SpecialityHelper
{
    private static readonly Dictionary<string, string> Labels = new()
    {
        ["Gynecology"] = BeaMedicineConstants.GynecologyLabel,
        ["Obstetrics"] = BeaMedicineConstants.ObstetricsLabel,
        ["Mastology"] = BeaMedicineConstants.MastologyLabel,
        ["FemaleEndocrinology"] = BeaMedicineConstants.FemaleEndocrinologyLabel,
        ["FemaleNutrition"] = BeaMedicineConstants.FemaleNutritionLabel,
        ["FemalePsychology"] = BeaMedicineConstants.FemalePsychologyLabel,
        ["FemaleDermatology"] = BeaMedicineConstants.FemaleDermatologyLabel,
        ["PelvicPhysiotherapy"] = BeaMedicineConstants.PelvicPhysiotherapyLabel,
    };

    /// <summary>Retorna o rótulo em português para uma especialidade.</summary>
    public static string GetLabel(string speciality)
        => Labels.TryGetValue(speciality, out var label) ? label : speciality;

    /// <summary>Retorna todas as especialidades conhecidas, na ordem de exibição da home.</summary>
    public static IReadOnlyList<string> AllSpecialities => Labels.Keys.ToList();

    /// <summary>Retorna todos os pares (chave, rótulo), prontos para popular um &lt;select&gt;.</summary>
    public static IReadOnlyList<(string Value, string Label)> AsOptions()
        => Labels.Select(kv => (kv.Key, kv.Value)).ToList();
}

#endregion

#region StringTokenizer

/// <summary>
/// Utilitário simples para parsing de templates de string com tokens {chave}.
/// Útil para montar mensagens de notificação/e-mail sem depender de outra lib.
/// </summary>
public static class StringTokenizer
{
    private static readonly Regex TokenPattern = new(@"\{(\w+)\}", RegexOptions.Compiled);

    /// <summary>
    /// Substitui tokens do tipo {chave} pelos valores do dicionário.
    /// Tokens sem correspondência são mantidos como estão.
    /// </summary>
    public static string Resolve(string template, IReadOnlyDictionary<string, string> values)
    {
        return TokenPattern.Replace(template, match =>
        {
            var key = match.Groups[1].Value;
            return values.TryGetValue(key, out var value) ? value : match.Value;
        });
    }

    /// <summary>Retorna os tokens encontrados no template.</summary>
    public static IReadOnlyList<string> ExtractTokens(string template)
        => TokenPattern.Matches(template)
            .Select(m => m.Groups[1].Value)
            .Distinct()
            .ToList();

    /// <summary>Retorna true se o template contém pelo menos um token.</summary>
    public static bool HasTokens(string template)
        => TokenPattern.IsMatch(template);
}

#endregion

#region AppointmentSchedulingHelper

/// <summary>
/// Cálculos auxiliares relacionados à agenda de consultas: geração de horários
/// disponíveis, validação de janela de cancelamento, etc.
/// </summary>
public static class AppointmentSchedulingHelper
{
    /// <summary>
    /// Gera os horários candidatos de um dia útil, respeitando abertura/fechamento
    /// e o intervalo de almoço, no passo informado (em minutos).
    /// </summary>
    public static IReadOnlyList<TimeSpan> GenerateDailySlots(
        TimeSpan opening,
        TimeSpan closing,
        TimeSpan lunchStart,
        TimeSpan lunchEnd,
        int slotIntervalMinutes)
    {
        var slots = new List<TimeSpan>();
        var current = opening;

        while (current + TimeSpan.FromMinutes(slotIntervalMinutes) <= closing)
        {
            var isDuringLunch = current >= lunchStart && current < lunchEnd;
            if (!isDuringLunch)
                slots.Add(current);

            current += TimeSpan.FromMinutes(slotIntervalMinutes);
        }

        return slots;
    }

    /// <summary>
    /// Retorna true se ainda é possível cancelar uma consulta sem justificativa,
    /// com base na janela de cancelamento livre configurada.
    /// </summary>
    public static bool CanCancelFreely(DateTime appointmentDate, DateTime now)
        => (appointmentDate - now).TotalHours >= BeaMedicineConstants.FreeCancellationWindowHours;

    /// <summary>
    /// Retorna true se uma solicitação de consulta respeita a antecedência mínima exigida.
    /// </summary>
    public static bool RespectsMinLeadTime(DateTime appointmentDate, DateTime now)
        => (appointmentDate - now).TotalHours >= BeaMedicineConstants.MinBookingLeadTimeHours;

    /// <summary>
    /// Retorna true se uma solicitação de consulta está dentro da janela máxima de agendamento.
    /// </summary>
    public static bool WithinBookingWindow(DateTime appointmentDate, DateTime now)
        => (appointmentDate - now).TotalDays <= BeaMedicineConstants.MaxBookingWindowDays;

    /// <summary>
    /// Retorna true se o horário informado ainda está dentro da tolerância de no-show.
    /// </summary>
    public static bool IsWithinNoShowTolerance(DateTime scheduledFor, DateTime now)
        => (now - scheduledFor).TotalMinutes <= BeaMedicineConstants.NoShowToleranceMinutes;
}

#endregion

#region ValidationHelper

/// <summary>
/// Validações genéricas reutilizadas em diferentes pontos da aplicação
/// (fora do FluentValidation, para casos simples/rápidos).
/// </summary>
public static class ValidationHelper
{
    private static readonly Regex EmailPattern = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>Validação simples de formato de e-mail (não substitui confirmação por link).</summary>
    public static bool IsValidEmail(string email)
        => !string.IsNullOrWhiteSpace(email)
           && email.Length <= BeaMedicineConstants.MaxEmailLength
           && EmailPattern.IsMatch(email);

    /// <summary>Validação simples de força mínima de senha (comprimento apenas).</summary>
    public static bool HasMinimumPasswordLength(string password)
        => !string.IsNullOrEmpty(password) && password.Length >= BeaMedicineConstants.MinPasswordLength;

    /// <summary>Retorna true se o nome está dentro do comprimento máximo aceito.</summary>
    public static bool IsValidNameLength(string name)
        => !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= BeaMedicineConstants.MaxNameLength;

    /// <summary>Trunca um texto no comprimento máximo informado, preservando palavras inteiras.</summary>
    public static string TruncateAtWordBoundary(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            return text;

        var truncated = text[..maxLength];
        var lastSpace = truncated.LastIndexOf(' ');

        return lastSpace > 0 ? truncated[..lastSpace] + "…" : truncated + "…";
    }

    /// <summary>Normaliza espaços em branco (múltiplos espaços viram um só, trim nas pontas).</summary>
    public static string NormalizeWhitespace(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        return Regex.Replace(text.Trim(), @"\s+", " ");
    }

    /// <summary>Capitaliza a primeira letra de cada palavra (title case simples, pt-BR).</summary>
    public static string ToTitleCase(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return text;

        var culture = CultureInfo.GetCultureInfo("pt-BR");
        return culture.TextInfo.ToTitleCase(text.ToLower(culture));
    }
}

#endregion

#region InitialsHelper

/// <summary>
/// Gera iniciais a partir de um nome completo, usado nos avatares
/// quando o usuário ainda não tem foto de perfil cadastrada.
/// </summary>
public static class InitialsHelper
{
    /// <summary>Retorna até duas iniciais (primeira e última palavra do nome), em maiúsculas.</summary>
    public static string GetInitials(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return "?";

        var parts = fullName
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            return "?";

        if (parts.Length == 1)
            return parts[0][..1].ToUpperInvariant();

        var first = parts[0][..1];
        var last = parts[^1][..1];

        return (first + last).ToUpperInvariant();
    }

    /// <summary>Extrai o primeiro nome de um nome completo (usado nas saudações do painel).</summary>
    public static string GetFirstName(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return "Paciente";

        return fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
    }
}

#endregion

#region Result

/// <summary>
/// Padrão simples de resultado (sucesso/erro) para operações que não precisam
/// lançar exceção para fluxo de controle esperado (ex.: validações de negócio).
/// </summary>
public readonly struct Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }

    private Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, null);
    public static Result Failure(string error) => new(false, error);

    public bool IsFailure => !IsSuccess;
}

/// <summary>
/// Variante genérica de <see cref="Result"/>, carregando um valor quando bem-sucedido.
/// </summary>
public readonly struct Result<T>
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public T? Value { get; }

    private Result(bool isSuccess, T? value, string? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Failure(string error) => new(false, default, error);

    public bool IsFailure => !IsSuccess;

    /// <summary>Projeta o valor em caso de sucesso, propagando o erro em caso de falha.</summary>
    public Result<TOut> Map<TOut>(Func<T, TOut> projection)
        => IsSuccess ? Result<TOut>.Success(projection(Value!)) : Result<TOut>.Failure(Error!);
}

#endregion

#region Guard

/// <summary>
/// Cláusulas de guarda reutilizáveis para validação defensiva de argumentos,
/// evitando repetir os mesmos ifs em vários construtores/métodos do domínio.
/// </summary>
public static class Guard
{
    /// <summary>Lança <see cref="ArgumentNullException"/> se o valor for nulo.</summary>
    public static T AgainstNull<T>(T? value, string paramName) where T : class
        => value ?? throw new ArgumentNullException(paramName);

    /// <summary>Lança <see cref="ArgumentException"/> se a string for nula/vazia/whitespace.</summary>
    public static string AgainstNullOrWhiteSpace(string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("O valor não pode ser vazio.", paramName);

        return value;
    }

    /// <summary>Lança <see cref="ArgumentOutOfRangeException"/> se o valor estiver fora do intervalo.</summary>
    public static int AgainstOutOfRange(int value, int min, int max, string paramName)
    {
        if (value < min || value > max)
            throw new ArgumentOutOfRangeException(paramName, value, $"O valor deve estar entre {min} e {max}.");

        return value;
    }

    /// <summary>Lança <see cref="ArgumentException"/> se a data estiver no futuro.</summary>
    public static DateTime AgainstFutureDate(DateTime value, string paramName)
    {
        if (value.Date > DateTime.Today)
            throw new ArgumentException("A data não pode estar no futuro.", paramName);

        return value;
    }

    /// <summary>Lança <see cref="ArgumentException"/> se a data estiver no passado.</summary>
    public static DateTime AgainstPastDate(DateTime value, string paramName)
    {
        if (value.Date < DateTime.Today)
            throw new ArgumentException("A data não pode estar no passado.", paramName);

        return value;
    }
}

#endregion

#region EnumHelper

/// <summary>
/// Utilitários genéricos para trabalhar com enums do domínio (parsing seguro,
/// listagem de valores, etc.), evitando repetir <c>Enum.TryParse</c> em todo lugar.
/// </summary>
public static class EnumHelper
{
    /// <summary>Faz parse seguro de uma string para um enum, retornando null se inválido.</summary>
    public static TEnum? TryParseOrNull<TEnum>(string? value) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return Enum.TryParse<TEnum>(value, ignoreCase: true, out var result) ? result : null;
    }

    /// <summary>Retorna todos os valores de um enum como lista.</summary>
    public static IReadOnlyList<TEnum> GetAllValues<TEnum>() where TEnum : struct, Enum
        => Enum.GetValues<TEnum>().ToList();

    /// <summary>Retorna todos os nomes de um enum como lista de strings.</summary>
    public static IReadOnlyList<string> GetAllNames<TEnum>() where TEnum : struct, Enum
        => Enum.GetNames<TEnum>().ToList();

    /// <summary>Retorna true se o valor informado é um membro válido do enum.</summary>
    public static bool IsDefined<TEnum>(string value) where TEnum : struct, Enum
        => Enum.TryParse<TEnum>(value, ignoreCase: true, out _);
}

#endregion

#region PaginationHelper

/// <summary>
/// Cálculos genéricos de paginação, reaproveitados nas listagens
/// (histórico de consultas, listagem de médicas, etc.).
/// </summary>
public static class PaginationHelper
{
    /// <summary>Calcula o total de páginas com base no total de itens e no tamanho de página.</summary>
    public static int CalculateTotalPages(int totalItems, int pageSize)
    {
        if (pageSize <= 0) return 0;
        return (int)Math.Ceiling(totalItems / (double)pageSize);
    }

    /// <summary>Calcula quantos itens pular (skip) com base na página atual (1-based).</summary>
    public static int CalculateSkip(int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Max(1, pageSize);
        return (page - 1) * pageSize;
    }

    /// <summary>Retorna true se existe próxima página.</summary>
    public static bool HasNextPage(int page, int totalPages)
        => page < totalPages;

    /// <summary>Retorna true se existe página anterior.</summary>
    public static bool HasPreviousPage(int page)
        => page > 1;

    /// <summary>Garante que a página informada esteja dentro do intervalo válido.</summary>
    public static int ClampPage(int page, int totalPages)
        => Math.Clamp(page, 1, Math.Max(1, totalPages));
}

#endregion

#region SlugHelper

/// <summary>
/// Geração de slugs simples (sem acentos, minúsculo, separado por hífen),
/// útil para eventuais URLs amigáveis (ex.: página pública de uma médica).
/// </summary>
public static class SlugHelper
{
    private static readonly Dictionary<char, char> AccentMap = new()
    {
        ['á'] = 'a',
        ['à'] = 'a',
        ['ã'] = 'a',
        ['â'] = 'a',
        ['ä'] = 'a',
        ['é'] = 'e',
        ['è'] = 'e',
        ['ê'] = 'e',
        ['ë'] = 'e',
        ['í'] = 'i',
        ['ì'] = 'i',
        ['î'] = 'i',
        ['ï'] = 'i',
        ['ó'] = 'o',
        ['ò'] = 'o',
        ['õ'] = 'o',
        ['ô'] = 'o',
        ['ö'] = 'o',
        ['ú'] = 'u',
        ['ù'] = 'u',
        ['û'] = 'u',
        ['ü'] = 'u',
        ['ç'] = 'c',
        ['ñ'] = 'n',
    };

    /// <summary>Remove acentuação de um texto usando o mapa de substituição interno.</summary>
    public static string RemoveAccents(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        var builder = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            var lower = char.ToLowerInvariant(ch);
            builder.Append(AccentMap.TryGetValue(lower, out var replacement) ? replacement : lower);
        }

        return builder.ToString();
    }

    /// <summary>Gera um slug a partir de um texto livre (ex.: "Dra. Camila Souza" → "dra-camila-souza").</summary>
    public static string Slugify(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var withoutAccents = RemoveAccents(text);
        var lowered = withoutAccents.ToLowerInvariant();
        var cleaned = Regex.Replace(lowered, @"[^a-z0-9\s-]", string.Empty);
        var collapsed = Regex.Replace(cleaned.Trim(), @"[\s-]+", "-");

        return collapsed.Trim('-');
    }
}

#endregion

#region WeekdayHelper

/// <summary>
/// Utilitários relacionados a dias da semana, usados na exibição de agenda
/// e nos cards de "como funciona" da home.
/// </summary>
public static class WeekdayHelper
{
    private static readonly Dictionary<DayOfWeek, string> PortugueseNames = new()
    {
        [DayOfWeek.Sunday] = "Domingo",
        [DayOfWeek.Monday] = "Segunda-feira",
        [DayOfWeek.Tuesday] = "Terça-feira",
        [DayOfWeek.Wednesday] = "Quarta-feira",
        [DayOfWeek.Thursday] = "Quinta-feira",
        [DayOfWeek.Friday] = "Sexta-feira",
        [DayOfWeek.Saturday] = "Sábado",
    };

    private static readonly Dictionary<DayOfWeek, string> PortugueseShortNames = new()
    {
        [DayOfWeek.Sunday] = "Dom",
        [DayOfWeek.Monday] = "Seg",
        [DayOfWeek.Tuesday] = "Ter",
        [DayOfWeek.Wednesday] = "Qua",
        [DayOfWeek.Thursday] = "Qui",
        [DayOfWeek.Friday] = "Sex",
        [DayOfWeek.Saturday] = "Sáb",
    };

    /// <summary>Retorna o nome completo do dia da semana em português.</summary>
    public static string GetFullName(DayOfWeek day) => PortugueseNames[day];

    /// <summary>Retorna a abreviação de três letras do dia da semana em português.</summary>
    public static string GetShortName(DayOfWeek day) => PortugueseShortNames[day];

    /// <summary>Retorna true se o dia é considerado dia útil (segunda a sexta).</summary>
    public static bool IsWeekday(DayOfWeek day)
        => day is not (DayOfWeek.Saturday or DayOfWeek.Sunday);

    /// <summary>Retorna true se o dia é sábado (a clínica atende em horário reduzido).</summary>
    public static bool IsSaturday(DayOfWeek day)
        => day == DayOfWeek.Saturday;
}

#endregion

#region ValidationMessages

/// <summary>
/// Mensagens de validação centralizadas em pt-BR, para manter consistência
/// entre o FluentValidation da API e eventuais validações client-side.
/// </summary>
public static class ValidationMessages
{
    public const string NameRequired = "O nome é obrigatório.";
    public const string NameTooLong = "O nome informado é muito longo.";
    public const string UsernameRequired = "O usuário é obrigatório.";
    public const string EmailRequired = "O e-mail é obrigatório.";
    public const string EmailInvalid = "Informe um e-mail válido.";
    public const string PasswordRequired = "A senha é obrigatória.";
    public const string PasswordTooShort = "A senha deve ter pelo menos 6 caracteres.";
    public const string PasswordsDoNotMatch = "As senhas não conferem.";
    public const string PhoneRequired = "O telefone é obrigatório.";
    public const string PhoneInvalid = "Informe um telefone válido, com DDD.";
    public const string BirthDateRequired = "Informe a data de nascimento.";
    public const string BirthDateInFuture = "A data de nascimento não pode estar no futuro.";
    public const string BirthDateImplausible = "Informe uma data de nascimento válida.";
    public const string CepRequired = "O CEP é obrigatório.";
    public const string CepInvalid = "Informe um CEP válido.";
    public const string RoleRequired = "Selecione um papel (paciente, médica ou recepção).";
    public const string RoleInvalid = "Papel inválido.";
    public const string SpecialityRequiredForDoctor = "Selecione uma especialidade.";
    public const string AppointmentNotFound = "Consulta não encontrada.";
    public const string AppointmentAlreadyCancelled = "Esta consulta já foi cancelada.";
    public const string AppointmentAlreadyCompleted = "Esta consulta já foi concluída.";
    public const string AppointmentDateInPast = "Não é possível agendar uma consulta em uma data passada.";
    public const string AppointmentOutsideBookingWindow = "A data escolhida está fora da janela de agendamento permitida.";
    public const string AppointmentLeadTimeTooShort = "É necessário agendar com mais antecedência.";
    public const string CancellationWindowExpired = "O prazo para cancelamento gratuito já passou.";
    public const string PhotoRequired = "Selecione um arquivo de imagem.";
    public const string PhotoTooLarge = "A imagem deve ter no máximo 3 MB.";
    public const string PhotoInvalidFormat = "Formato inválido. Use JPG, PNG ou WEBP.";
    public const string PatientNotFound = "Paciente não encontrado.";
    public const string DoctorNotFound = "Médica não encontrada.";
    public const string RecepcionistNotFound = "Recepcionista não encontrado(a).";
    public const string UnauthorizedAccess = "Você não tem permissão para acessar este recurso.";
    public const string GenericSaveError = "Não foi possível salvar as alterações.";
    public const string GenericLoadError = "Não foi possível carregar as informações.";
}

#endregion

#region DebounceState

/// <summary>
/// Estado simples de debounce, utilizado em cenários onde uma ação só deve
/// disparar após um período sem novas chamadas (ex.: busca com digitação).
/// Não depende de nenhum framework de UI específico.
/// </summary>
public sealed class DebounceState
{
    private DateTime _lastCallUtc = DateTime.MinValue;
    private readonly TimeSpan _interval;

    public DebounceState(TimeSpan interval)
    {
        _interval = interval;
    }

    /// <summary>
    /// Registra uma tentativa de chamada e retorna true se ela deve
    /// efetivamente ser executada (ou seja, já passou o intervalo mínimo).
    /// </summary>
    public bool ShouldExecute(DateTime nowUtc)
    {
        if (nowUtc - _lastCallUtc < _interval)
            return false;

        _lastCallUtc = nowUtc;
        return true;
    }

    /// <summary>Reseta o estado de debounce, permitindo execução imediata na próxima chamada.</summary>
    public void Reset() => _lastCallUtc = DateTime.MinValue;
}

#endregion

#region RetryHelper

/// <summary>
/// Utilitário simples de retry com backoff fixo, para operações que podem falhar
/// de forma transitória (ex.: chamadas externas). Não substitui Polly em cenários
/// mais robustos, mas evita repetir loops manuais em código simples.
/// </summary>
public static class RetryHelper
{
    /// <summary>
    /// Executa a ação informada até <paramref name="maxAttempts"/> vezes,
    /// aguardando <paramref name="delay"/> entre tentativas.
    /// </summary>
    public static async Task<T> ExecuteAsync<T>(
        Func<Task<T>> action,
        int maxAttempts = 3,
        TimeSpan? delay = null)
    {
        delay ??= TimeSpan.FromMilliseconds(300);
        Exception? lastException = null;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                lastException = ex;
                if (attempt < maxAttempts)
                    await Task.Delay(delay.Value);
            }
        }

        throw lastException ?? new InvalidOperationException("Falha desconhecida durante o retry.");
    }
}

#endregion

#region BrazilianStates

/// <summary>
/// Referência estática das 27 unidades federativas do Brasil (sigla + nome completo),
/// usada em eventuais seletores de UF ou validações relacionadas a endereço.
/// </summary>
public static class BrazilianStates
{
    public static readonly IReadOnlyDictionary<string, string> ByAbbreviation = new Dictionary<string, string>
    {
        ["AC"] = "Acre",
        ["AL"] = "Alagoas",
        ["AP"] = "Amapá",
        ["AM"] = "Amazonas",
        ["BA"] = "Bahia",
        ["CE"] = "Ceará",
        ["DF"] = "Distrito Federal",
        ["ES"] = "Espírito Santo",
        ["GO"] = "Goiás",
        ["MA"] = "Maranhão",
        ["MT"] = "Mato Grosso",
        ["MS"] = "Mato Grosso do Sul",
        ["MG"] = "Minas Gerais",
        ["PA"] = "Pará",
        ["PB"] = "Paraíba",
        ["PR"] = "Paraná",
        ["PE"] = "Pernambuco",
        ["PI"] = "Piauí",
        ["RJ"] = "Rio de Janeiro",
        ["RN"] = "Rio Grande do Norte",
        ["RS"] = "Rio Grande do Sul",
        ["RO"] = "Rondônia",
        ["RR"] = "Roraima",
        ["SC"] = "Santa Catarina",
        ["SP"] = "São Paulo",
        ["SE"] = "Sergipe",
        ["TO"] = "Tocantins",
    };

    /// <summary>Retorna o nome completo do estado a partir da sigla, ou null se não encontrado.</summary>
    public static string? GetFullName(string abbreviation)
        => ByAbbreviation.TryGetValue(abbreviation.ToUpperInvariant(), out var name) ? name : null;

    /// <summary>Retorna true se a sigla informada é uma UF brasileira válida.</summary>
    public static bool IsValidAbbreviation(string abbreviation)
        => ByAbbreviation.ContainsKey(abbreviation.ToUpperInvariant());

    /// <summary>Retorna todas as siglas, em ordem alfabética.</summary>
    public static IReadOnlyList<string> AllAbbreviations
        => ByAbbreviation.Keys.OrderBy(k => k).ToList();

    /// <summary>Retorna todos os estados como pares (sigla, nome), ordenados pelo nome.</summary>
    public static IReadOnlyList<(string Abbreviation, string Name)> AllOrderedByName()
        => ByAbbreviation
            .Select(kv => (kv.Key, kv.Value))
            .OrderBy(pair => pair.Value, StringComparer.Create(CultureInfo.GetCultureInfo("pt-BR"), false))
            .ToList();
}

#endregion

#region SimpleMemoryCache

/// <summary>
/// Cache em memória simples, com expiração por tempo, usado em cenários onde
/// não vale a pena configurar um provider completo (ex.: cache de poucos segundos
/// para uma consulta repetida na mesma requisição).
/// </summary>
public sealed class SimpleMemoryCache<TKey, TValue> where TKey : notnull
{
    private sealed class Entry
    {
        public required TValue Value { get; init; }
        public required DateTime ExpiresAtUtc { get; init; }
    }

    private readonly Dictionary<TKey, Entry> _entries = new();
    private readonly TimeSpan _defaultTtl;

    public SimpleMemoryCache(TimeSpan defaultTtl)
    {
        _defaultTtl = defaultTtl;
    }

    /// <summary>Tenta obter um valor do cache, retornando false se ausente ou expirado.</summary>
    public bool TryGet(TKey key, out TValue? value)
    {
        if (_entries.TryGetValue(key, out var entry) && entry.ExpiresAtUtc > DateTime.UtcNow)
        {
            value = entry.Value;
            return true;
        }

        _entries.Remove(key);
        value = default;
        return false;
    }

    /// <summary>Adiciona ou substitui um valor no cache, com TTL customizado opcional.</summary>
    public void Set(TKey key, TValue value, TimeSpan? ttl = null)
    {
        _entries[key] = new Entry
        {
            Value = value,
            ExpiresAtUtc = DateTime.UtcNow + (ttl ?? _defaultTtl)
        };
    }

    /// <summary>Remove uma entrada específica do cache.</summary>
    public void Remove(TKey key) => _entries.Remove(key);

    /// <summary>Remove todas as entradas expiradas do cache.</summary>
    public void Purge()
    {
        var now = DateTime.UtcNow;
        var expiredKeys = _entries
            .Where(kv => kv.Value.ExpiresAtUtc <= now)
            .Select(kv => kv.Key)
            .ToList();

        foreach (var key in expiredKeys)
            _entries.Remove(key);
    }

    /// <summary>Limpa completamente o cache.</summary>
    public void Clear() => _entries.Clear();

    /// <summary>Quantidade de entradas atualmente armazenadas (incluindo possivelmente expiradas).</summary>
    public int Count => _entries.Count;
}

#endregion

#region NotificationTemplates

/// <summary>
/// Modelos de mensagem para notificações (e-mail/SMS/push) relacionadas a consultas.
/// Usa <see cref="StringTokenizer"/> para preencher os campos variáveis.
/// </summary>
public static class NotificationTemplates
{
    public const string AppointmentRequestedTemplate =
        "Olá, {patientName}! Sua solicitação de consulta de {speciality} foi recebida e está aguardando confirmação.";

    public const string AppointmentConfirmedTemplate =
        "Olá, {patientName}! Sua consulta de {speciality} com {doctorName} foi confirmada para {appointmentDate}.";

    public const string AppointmentCancelledTemplate =
        "Olá, {patientName}. Sua consulta de {speciality} marcada para {appointmentDate} foi cancelada.";

    public const string AppointmentReminderTemplate =
        "Lembrete: você tem uma consulta de {speciality} com {doctorName} amanhã, às {appointmentTime}.";

    public const string AppointmentCompletedTemplate =
        "Sua consulta de {speciality} com {doctorName} foi concluída. Qualquer dúvida, estamos à disposição.";

    public const string WelcomeTemplate =
        "Bem-vinda ao BeaMedicine, {patientName}! Estamos felizes em cuidar da sua saúde.";

    public const string PasswordChangedTemplate =
        "Olá, {userName}. Sua senha foi alterada com sucesso. Se não foi você, entre em contato conosco.";

    public const string ProfileUpdatedTemplate =
        "Seus dados de perfil foram atualizados com sucesso, {userName}.";

    /// <summary>Monta a mensagem de solicitação de consulta com os dados informados.</summary>
    public static string BuildAppointmentRequested(string patientName, string speciality)
        => StringTokenizer.Resolve(AppointmentRequestedTemplate, new Dictionary<string, string>
        {
            ["patientName"] = patientName,
            ["speciality"] = speciality,
        });

    /// <summary>Monta a mensagem de confirmação de consulta com os dados informados.</summary>
    public static string BuildAppointmentConfirmed(string patientName, string speciality, string doctorName, string appointmentDate)
        => StringTokenizer.Resolve(AppointmentConfirmedTemplate, new Dictionary<string, string>
        {
            ["patientName"] = patientName,
            ["speciality"] = speciality,
            ["doctorName"] = doctorName,
            ["appointmentDate"] = appointmentDate,
        });
}

#endregion

#region AuditActions

/// <summary>
/// Nomes padronizados de ações auditáveis, para eventual log estruturado
/// de eventos importantes do sistema (quem fez o quê, e quando).
/// </summary>
public static class AuditActions
{
    public const string UserRegistered = "user.registered";
    public const string UserLoggedIn = "user.logged_in";
    public const string UserLoggedOut = "user.logged_out";
    public const string ProfileUpdated = "profile.updated";
    public const string ProfilePhotoUploaded = "profile.photo_uploaded";
    public const string ProfilePhotoRemoved = "profile.photo_removed";
    public const string AppointmentRequested = "appointment.requested";
    public const string AppointmentConfirmed = "appointment.confirmed";
    public const string AppointmentCancelled = "appointment.cancelled";
    public const string AppointmentCompleted = "appointment.completed";
    public const string AppointmentNoShow = "appointment.no_show";
    public const string AppointmentRescheduled = "appointment.rescheduled";
}

#endregion

#region CultureFormattingHelper

/// <summary>
/// Formatação de datas e números no padrão pt-BR, centralizada para evitar
/// inconsistência entre diferentes telas (alguns lugares formatando manual,
/// outros usando o CultureInfo padrão da máquina).
/// </summary>
public static class CultureFormattingHelper
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    /// <summary>Formata uma data no padrão dd/MM/yyyy.</summary>
    public static string FormatDate(DateTime date)
        => date.ToString("dd/MM/yyyy", PtBr);

    /// <summary>Formata uma data e hora no padrão dd/MM/yyyy 'às' HH:mm.</summary>
    public static string FormatDateTime(DateTime dateTime)
        => dateTime.ToString("dd/MM/yyyy 'às' HH:mm", PtBr);

    /// <summary>Formata apenas a hora, no padrão HH:mm.</summary>
    public static string FormatTime(DateTime dateTime)
        => dateTime.ToString("HH:mm", PtBr);

    /// <summary>Formata uma data por extenso (ex.: "16 de julho de 2026").</summary>
    public static string FormatLongDate(DateTime date)
        => date.ToString("d 'de' MMMM 'de' yyyy", PtBr);

    /// <summary>Formata uma data curta com dia da semana (ex.: "qui, 16 de julho").</summary>
    public static string FormatShortWithWeekday(DateTime date)
        => date.ToString("ddd, d 'de' MMMM", PtBr);

    /// <summary>Formata um número decimal no padrão brasileiro (vírgula como separador decimal).</summary>
    public static string FormatDecimal(double value, int decimals = 2)
        => value.ToString($"N{decimals}", PtBr);
}

#endregion

#region HttpStatusMessages

/// <summary>
/// Mensagens amigáveis (pt-BR) associadas aos códigos HTTP mais comuns retornados
/// pela API, para uso em toasts/alerts genéricos no front quando não há uma
/// mensagem específica do backend.
/// </summary>
public static class HttpStatusMessages
{
    private static readonly Dictionary<int, string> Messages = new()
    {
        [400] = "Requisição inválida. Confira os dados informados.",
        [401] = "Sua sessão expirou. Faça login novamente.",
        [403] = "Você não tem permissão para realizar esta ação.",
        [404] = "Recurso não encontrado.",
        [405] = "Método não permitido para este endereço.",
        [409] = "Conflito ao processar a solicitação.",
        [422] = "Não foi possível validar os dados enviados.",
        [429] = "Muitas tentativas em pouco tempo. Aguarde e tente novamente.",
        [500] = "Erro interno. Tente novamente em instantes.",
        [502] = "Serviço temporariamente indisponível.",
        [503] = "Serviço em manutenção. Tente novamente em breve.",
        [504] = "Tempo de resposta excedido. Tente novamente.",
    };

    /// <summary>Retorna a mensagem amigável associada ao código HTTP, ou uma mensagem genérica.</summary>
    public static string GetMessage(int statusCode)
        => Messages.TryGetValue(statusCode, out var message)
            ? message
            : "Ocorreu um erro inesperado. Tente novamente.";

    /// <summary>Retorna true se o status representa um erro do cliente (4xx).</summary>
    public static bool IsClientError(int statusCode)
        => statusCode is >= 400 and < 500;

    /// <summary>Retorna true se o status representa um erro do servidor (5xx).</summary>
    public static bool IsServerError(int statusCode)
        => statusCode is >= 500 and < 600;
}

#endregion

#region RegexPatterns

/// <summary>
/// Padrões de expressão regular compilados e reutilizados em várias partes
/// do domínio, evitando recompilar o mesmo Regex repetidas vezes.
/// </summary>
public static class RegexPatterns
{
    public static readonly Regex OnlyDigits = new(@"\D", RegexOptions.Compiled);
    public static readonly Regex OnlyLetters = new(@"[^a-zA-ZÀ-ÿ\s]", RegexOptions.Compiled);
    public static readonly Regex MultipleSpaces = new(@"\s+", RegexOptions.Compiled);
    public static readonly Regex EmailFormat = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public static readonly Regex CepFormat = new(@"^\d{5}-?\d{3}$", RegexOptions.Compiled);
    public static readonly Regex PhoneFormat = new(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", RegexOptions.Compiled);
    public static readonly Regex HasUpperCase = new(@"[A-Z]", RegexOptions.Compiled);
    public static readonly Regex HasLowerCase = new(@"[a-z]", RegexOptions.Compiled);
    public static readonly Regex HasDigit = new(@"\d", RegexOptions.Compiled);
    public static readonly Regex HasSpecialChar = new(@"[!@#$%^&*(),.?"":{}|<>]", RegexOptions.Compiled);
}

#endregion

#region MaskingHelper

/// <summary>
/// Utilitários para exibir dados sensíveis de forma parcialmente oculta
/// (ex.: em logs, telas de confirmação, ou mensagens de "esqueci minha senha").
/// </summary>
public static class MaskingHelper
{
    /// <summary>Mascara um e-mail, mantendo os 2 primeiros caracteres visíveis (ex.: jo***@gmail.com).</summary>
    public static string MaskEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return email;

        var parts = email.Split('@', 2);
        var localPart = parts[0];
        var domain = parts[1];

        var visibleChars = Math.Min(2, localPart.Length);
        var masked = localPart[..visibleChars] + new string('*', Math.Max(0, localPart.Length - visibleChars));

        return $"{masked}@{domain}";
    }

    /// <summary>Mascara um telefone, mantendo apenas o DDD e os últimos 4 dígitos visíveis.</summary>
    public static string MaskPhone(string phone)
    {
        var digits = PhoneNumberHelper.OnlyDigits(phone);
        if (digits.Length < 10) return phone;

        var areaCode = digits[..2];
        var lastFour = digits[^4..];
        var maskedMiddle = new string('*', digits.Length - 6);

        return $"({areaCode}) {maskedMiddle}-{lastFour}";
    }

    /// <summary>Mascara um CEP, mantendo apenas os 2 primeiros dígitos visíveis.</summary>
    public static string MaskCep(string cep)
    {
        var digits = CepHelper.OnlyDigits(cep);
        if (digits.Length != BeaMedicineConstants.CepDigitsLength) return cep;

        return $"{digits[..2]}***-***";
    }

    /// <summary>Mascara um nome completo, mantendo apenas o primeiro nome e a inicial do último.</summary>
    public static string MaskFullName(string fullName)
    {
        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length <= 1) return fullName;

        return $"{parts[0]} {parts[^1][..1]}.";
    }
}

#endregion

#region TimeSpanHumanizer

/// <summary>
/// Converte durações (<see cref="TimeSpan"/>) em texto legível em português,
/// usado em mensagens como "sua consulta é daqui a 2 horas".
/// </summary>
public static class TimeSpanHumanizer
{
    /// <summary>
    /// Converte um intervalo de tempo em uma descrição amigável em português
    /// (ex.: "daqui a 2 dias", "há 3 horas", "agora").
    /// </summary>
    public static string Humanize(TimeSpan span)
    {
        var isFuture = span.Ticks >= 0;
        var absolute = span.Duration();

        string quantity;

        if (absolute.TotalSeconds < 60)
            quantity = "agora";
        else if (absolute.TotalMinutes < 60)
            quantity = FormatUnit((int)absolute.TotalMinutes, "minuto", "minutos");
        else if (absolute.TotalHours < 24)
            quantity = FormatUnit((int)absolute.TotalHours, "hora", "horas");
        else if (absolute.TotalDays < 30)
            quantity = FormatUnit((int)absolute.TotalDays, "dia", "dias");
        else if (absolute.TotalDays < 365)
            quantity = FormatUnit((int)(absolute.TotalDays / 30), "mês", "meses");
        else
            quantity = FormatUnit((int)(absolute.TotalDays / 365), "ano", "anos");

        if (quantity == "agora") return quantity;

        return isFuture ? $"daqui a {quantity}" : $"há {quantity}";
    }

    private static string FormatUnit(int amount, string singular, string plural)
        => $"{amount} {(amount == 1 ? singular : plural)}";
}

#endregion

#region GreetingHelper

/// <summary>
/// Gera saudações contextuais (bom dia/boa tarde/boa noite) para uso
/// em telas como o painel da paciente.
/// </summary>
public static class GreetingHelper
{
    /// <summary>Retorna a saudação apropriada para o horário informado.</summary>
    public static string GetGreeting(TimeSpan timeOfDay)
    {
        return timeOfDay.Hours switch
        {
            >= 5 and < 12 => "Bom dia",
            >= 12 and < 18 => "Boa tarde",
            _ => "Boa noite",
        };
    }

    /// <summary>Retorna a saudação apropriada para o horário atual.</summary>
    public static string GetGreeting() => GetGreeting(DateTime.Now.TimeOfDay);

    /// <summary>Monta uma saudação completa com o primeiro nome da pessoa.</summary>
    public static string GetGreetingWithName(string? fullName)
        => $"{GetGreeting()}, {InitialsHelper.GetFirstName(fullName)}";
}

#endregion

#region FileSizeFormatter

/// <summary>
/// Formata tamanhos de arquivo em unidades legíveis (KB, MB), usado
/// nas validações e mensagens relacionadas a upload de foto de perfil.
/// </summary>
public static class FileSizeFormatter
{
    private static readonly string[] Units = { "B", "KB", "MB", "GB" };

    /// <summary>Formata um tamanho em bytes para a unidade mais legível (ex.: "2.4 MB").</summary>
    public static string Format(long bytes)
    {
        if (bytes <= 0) return "0 B";

        var order = 0;
        double size = bytes;

        while (size >= 1024 && order < Units.Length - 1)
        {
            order++;
            size /= 1024;
        }

        return $"{size:0.#} {Units[order]}";
    }

    /// <summary>Retorna true se o tamanho em bytes está dentro do limite máximo configurado.</summary>
    public static bool IsWithinLimit(long bytes, long maxBytes)
        => bytes > 0 && bytes <= maxBytes;
}

#endregion

#region RandomCodeGenerator

/// <summary>
/// Geração de códigos aleatórios simples (ex.: código de verificação numérico),
/// usando <see cref="Random.Shared"/> para thread-safety sem lock manual.
/// </summary>
public static class RandomCodeGenerator
{
    private const string AlphanumericChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    /// <summary>Gera um código numérico de N dígitos (ex.: código de verificação por e-mail).</summary>
    public static string GenerateNumericCode(int length = 6)
    {
        var builder = new StringBuilder(length);
        for (var i = 0; i < length; i++)
            builder.Append(Random.Shared.Next(0, 10));

        return builder.ToString();
    }

    /// <summary>
    /// Gera um código alfanumérico curto (sem caracteres ambíguos como 0/O, 1/I),
    /// útil para referências curtas de agendamento.
    /// </summary>
    public static string GenerateAlphanumericCode(int length = 8)
    {
        var builder = new StringBuilder(length);
        for (var i = 0; i < length; i++)
            builder.Append(AlphanumericChars[Random.Shared.Next(AlphanumericChars.Length)]);

        return builder.ToString();
    }
}

#endregion

#region AppointmentStatusTransitionValidator

/// <summary>
/// Valida se uma transição de status de consulta é permitida, centralizando
/// a máquina de estados (Requested → Scheduled → Confirmed → Completed,
/// com Cancelled/NoShow como desvios possíveis a partir dos estados ativos).
/// </summary>
public static class AppointmentStatusTransitionValidator
{
    private static readonly Dictionary<string, HashSet<string>> AllowedTransitions = new()
    {
        ["Requested"] = new HashSet<string> { "Scheduled", "Confirmed", "Cancelled" },
        ["Scheduled"] = new HashSet<string> { "Confirmed", "Cancelled" },
        ["Confirmed"] = new HashSet<string> { "Completed", "Cancelled", "NoShow" },
        ["Completed"] = new HashSet<string>(),
        ["Cancelled"] = new HashSet<string>(),
        ["NoShow"] = new HashSet<string>(),
    };

    /// <summary>Retorna true se é permitido transicionar do status atual para o novo status.</summary>
    public static bool CanTransition(string currentStatus, string newStatus)
    {
        if (currentStatus == newStatus) return false;

        return AllowedTransitions.TryGetValue(currentStatus, out var allowed)
               && allowed.Contains(newStatus);
    }

    /// <summary>Retorna todos os próximos status possíveis a partir do status atual.</summary>
    public static IReadOnlyCollection<string> GetPossibleNextStatuses(string currentStatus)
        => AllowedTransitions.TryGetValue(currentStatus, out var allowed)
            ? allowed
            : Array.Empty<string>();

    /// <summary>Retorna true se o status atual é considerado um "beco sem saída" (não permite mais transições).</summary>
    public static bool IsTerminal(string currentStatus)
        => AllowedTransitions.TryGetValue(currentStatus, out var allowed) && allowed.Count == 0;
}

#endregion

#region MimeTypeHelper

/// <summary>
/// Validação de tipos MIME/extensões permitidas para upload, usado
/// principalmente no upload de foto de perfil.
/// </summary>
public static class MimeTypeHelper
{
    private static readonly Dictionary<string, string> ExtensionToMimeType = new()
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp",
        [".gif"] = "image/gif",
        [".pdf"] = "application/pdf",
    };

    private static readonly HashSet<string> AllowedImageExtensions = new()
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    /// <summary>Retorna o content-type esperado para a extensão informada, ou null se desconhecida.</summary>
    public static string? GetMimeType(string extension)
        => ExtensionToMimeType.TryGetValue(extension.ToLowerInvariant(), out var mime) ? mime : null;

    /// <summary>Retorna true se a extensão é uma imagem aceita para foto de perfil.</summary>
    public static bool IsAllowedImageExtension(string extension)
        => AllowedImageExtensions.Contains(extension.ToLowerInvariant());

    /// <summary>Extrai e normaliza a extensão de um nome de arquivo (sempre em minúsculo, com ponto).</summary>
    public static string NormalizeExtension(string fileName)
    {
        var dotIndex = fileName.LastIndexOf('.');
        return dotIndex >= 0 ? fileName[dotIndex..].ToLowerInvariant() : string.Empty;
    }
}

#endregion

#region Pluralizer

/// <summary>
/// Pluralização simples em português para mensagens dinâmicas
/// (ex.: "1 consulta" vs "3 consultas").
/// </summary>
public static class Pluralizer
{
    /// <summary>Retorna a palavra no singular ou plural, de acordo com a quantidade.</summary>
    public static string Pluralize(int count, string singular, string plural)
        => count == 1 ? singular : plural;

    /// <summary>Monta uma frase "N item(ns)" a partir da quantidade e das formas singular/plural.</summary>
    public static string FormatCount(int count, string singular, string plural)
        => $"{count} {Pluralize(count, singular, plural)}";

    /// <summary>Atalho para "N consulta(s)".</summary>
    public static string FormatAppointments(int count)
        => FormatCount(count, "consulta", "consultas");

    /// <summary>Atalho para "N dia(s)".</summary>
    public static string FormatDays(int count)
        => FormatCount(count, "dia", "dias");
}

#endregion

#region AppointmentConflictChecker

/// <summary>
/// Verifica sobreposição de horários entre consultas, evitando que uma médica
/// fique com duas consultas ativas marcadas para o mesmo intervalo de tempo.
/// </summary>
public static class AppointmentConflictChecker
{
    /// <summary>
    /// Retorna true se dois intervalos de consulta se sobrepõem, dado
    /// o início e a duração padrão configurada.
    /// </summary>
    public static bool Overlaps(DateTime startA, DateTime startB, int durationMinutes)
    {
        var endA = startA.AddMinutes(durationMinutes);
        var endB = startB.AddMinutes(durationMinutes);

        return startA < endB && startB < endA;
    }

    /// <summary>
    /// Retorna true se o horário candidato conflita com qualquer um dos horários
    /// já ocupados informados.
    /// </summary>
    public static bool HasConflict(DateTime candidate, IEnumerable<DateTime> occupiedSlots, int durationMinutes)
        => occupiedSlots.Any(occupied => Overlaps(candidate, occupied, durationMinutes));

    /// <summary>
    /// Filtra, de uma lista de horários candidatos, apenas os que não conflitam
    /// com nenhum horário já ocupado.
    /// </summary>
    public static IReadOnlyList<DateTime> FilterAvailable(
        IEnumerable<DateTime> candidates,
        IEnumerable<DateTime> occupiedSlots,
        int durationMinutes)
    {
        var occupied = occupiedSlots.ToList();
        return candidates
            .Where(candidate => !HasConflict(candidate, occupied, durationMinutes))
            .ToList();
    }
}

#endregion

#region InputSanitizer

/// <summary>
/// Sanitização básica de entrada de texto livre, para reduzir a chance de
/// dados malformados chegarem ao banco (espaços redundantes, caracteres de
/// controle, etc.). Não substitui validação/encoding adequados na camada de saída.
/// </summary>
public static class InputSanitizer
{
    /// <summary>Remove caracteres de controle invisíveis (exceto quebras de linha) de um texto.</summary>
    public static string RemoveControlCharacters(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        var builder = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            if (!char.IsControl(ch) || ch is '\n' or '\r' or '\t')
                builder.Append(ch);
        }

        return builder.ToString();
    }

    /// <summary>Aplica trim, normaliza espaços múltiplos e remove caracteres de controle.</summary>
    public static string Sanitize(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var withoutControl = RemoveControlCharacters(text);
        var normalized = RegexPatterns.MultipleSpaces.Replace(withoutControl.Trim(), " ");

        return normalized;
    }

    /// <summary>Sanitiza um e-mail: trim + minúsculo (e-mails não diferenciam maiúsculas/minúsculas na prática).</summary>
    public static string SanitizeEmail(string email)
        => string.IsNullOrWhiteSpace(email) ? string.Empty : email.Trim().ToLowerInvariant();

    /// <summary>Sanitiza um nome de usuário: trim, sem espaços internos.</summary>
    public static string SanitizeUsername(string username)
        => string.IsNullOrWhiteSpace(username)
            ? string.Empty
            : RegexPatterns.MultipleSpaces.Replace(username.Trim(), string.Empty);
}

#endregion

#region PasswordStrengthEvaluator

/// <summary>
/// Avaliação simples de força de senha, usada apenas para feedback visual
/// no formulário de cadastro (não substitui a validação server-side).
/// </summary>
public static class PasswordStrengthEvaluator
{
    public enum Strength
    {
        VeryWeak,
        Weak,
        Medium,
        Strong,
        VeryStrong
    }

    /// <summary>Avalia a força de uma senha com base em comprimento e variedade de caracteres.</summary>
    public static Strength Evaluate(string password)
    {
        if (string.IsNullOrEmpty(password))
            return Strength.VeryWeak;

        var score = 0;

        if (password.Length >= BeaMedicineConstants.MinPasswordLength) score++;
        if (password.Length >= 10) score++;
        if (RegexPatterns.HasUpperCase.IsMatch(password)) score++;
        if (RegexPatterns.HasLowerCase.IsMatch(password)) score++;
        if (RegexPatterns.HasDigit.IsMatch(password)) score++;
        if (RegexPatterns.HasSpecialChar.IsMatch(password)) score++;

        return score switch
        {
            <= 1 => Strength.VeryWeak,
            2 => Strength.Weak,
            3 or 4 => Strength.Medium,
            5 => Strength.Strong,
            _ => Strength.VeryStrong,
        };
    }

    /// <summary>Retorna um rótulo em português para o nível de força avaliado.</summary>
    public static string GetLabel(Strength strength) => strength switch
    {
        Strength.VeryWeak => "Muito fraca",
        Strength.Weak => "Fraca",
        Strength.Medium => "Média",
        Strength.Strong => "Forte",
        Strength.VeryStrong => "Muito forte",
        _ => "Desconhecida",
    };
}

#endregion


#region CpfHelper

/// <summary>
/// Utilitários para CPF: limpeza, validação de dígitos verificadores e máscara.
/// </summary>
public static class CpfHelper
{
    /// <summary>Remove tudo que não for dígito.</summary>
    public static string OnlyDigits(string? value) =>
        new string((value ?? string.Empty).Where(char.IsDigit).ToArray());

    /// <summary>Valida um CPF (com ou sem máscara) pelos dígitos verificadores.</summary>
    public static bool IsValid(string? value)
    {
        var digits = OnlyDigits(value);

        if (digits.Length != 11 || digits.Distinct().Count() == 1)
            return false;

        return digits[9] - '0' == CheckDigit(digits, 9)
            && digits[10] - '0' == CheckDigit(digits, 10);
    }

    /// <summary>Aplica a máscara 000.000.000-00 se o CPF tiver 11 dígitos.</summary>
    public static string Format(string? value)
    {
        var digits = OnlyDigits(value);

        return digits.Length == 11
            ? $"{digits[..3]}.{digits[3..6]}.{digits[6..9]}-{digits[9..]}"
            : digits;
    }

    private static int CheckDigit(string digits, int length)
    {
        var sum = 0;
        for (var i = 0; i < length; i++)
            sum += (digits[i] - '0') * (length + 1 - i);

        var remainder = sum * 10 % 11;
        return remainder == 10 ? 0 : remainder;
    }
}

#endregion

#region TextNormalizer

/// <summary>
/// Normalização de texto: remoção de acentos, truncamento e comparação sem diferenciar acentuação.
/// </summary>
public static class TextNormalizer
{
    /// <summary>Remove acentos e diacríticos (ex.: "Obstetrícia" vira "Obstetricia").</summary>
    public static string RemoveDiacritics(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        var decomposed = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);

        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                builder.Append(c);
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Corta o texto em <paramref name="maxLength"/> caracteres, adicionando reticências.</summary>
    public static string Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value) || maxLength <= 0)
            return string.Empty;

        if (value.Length <= maxLength)
            return value;

        return maxLength <= 1 ? value[..maxLength] : value[..(maxLength - 1)].TrimEnd() + "…";
    }

    /// <summary>Compara dois textos ignorando acentos e caixa.</summary>
    public static bool EqualsIgnoringAccents(string? a, string? b) =>
        string.Equals(RemoveDiacritics(a), RemoveDiacritics(b), StringComparison.OrdinalIgnoreCase);

    /// <summary>Indica se <paramref name="text"/> contém <paramref name="term"/>, ignorando acentos e caixa.</summary>
    public static bool ContainsIgnoringAccents(string? text, string? term) =>
        RemoveDiacritics(text).Contains(RemoveDiacritics(term), StringComparison.OrdinalIgnoreCase);
}

#endregion

#region DateRangeHelper

/// <summary>
/// Operações simples com intervalos de datas (início inclusivo, fim exclusivo).
/// </summary>
public static class DateRangeHelper
{
    /// <summary>Indica se dois intervalos [startA, endA) e [startB, endB) se sobrepõem.</summary>
    public static bool Overlaps(DateTime startA, DateTime endA, DateTime startB, DateTime endB) =>
        startA < endB && startB < endA;

    /// <summary>Início do dia (00:00) preservando o <see cref="DateTimeKind"/>.</summary>
    public static DateTime StartOfDay(DateTime value) =>
        new DateTime(value.Year, value.Month, value.Day, 0, 0, 0, value.Kind);

    /// <summary>Início do dia seguinte, útil como limite exclusivo de um filtro por dia.</summary>
    public static DateTime EndOfDayExclusive(DateTime value) =>
        StartOfDay(value).AddDays(1);

    /// <summary>Primeiro dia (segunda-feira) da semana que contém a data.</summary>
    public static DateTime StartOfWeek(DateTime value)
    {
        var diff = ((int)value.DayOfWeek + 6) % 7;
        return StartOfDay(value).AddDays(-diff);
    }

    /// <summary>Enumera cada dia entre <paramref name="from"/> e <paramref name="to"/>, inclusive.</summary>
    public static IEnumerable<DateTime> EachDay(DateTime from, DateTime to)
    {
        for (var day = StartOfDay(from); day <= StartOfDay(to); day = day.AddDays(1))
            yield return day;
    }
}

#endregion

#region CollectionHelper

/// <summary>
/// Extensões pequenas para coleções, evitando repetição de verificações de nulo e vazio.
/// </summary>
public static class CollectionHelper
{
    /// <summary>True quando a coleção é nula ou não tem elementos.</summary>
    public static bool IsNullOrEmpty<T>(this IEnumerable<T>? source) =>
        source is null || !source.Any();

    /// <summary>Retorna a própria coleção, ou uma coleção vazia se for nula.</summary>
    public static IEnumerable<T> OrEmpty<T>(this IEnumerable<T>? source) =>
        source ?? Enumerable.Empty<T>();

    /// <summary>Executa uma ação para cada elemento da coleção.</summary>
    public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(action);

        foreach (var item in source)
            action(item);
    }

    /// <summary>Junta os elementos não vazios em um texto, usando o separador informado.</summary>
    public static string JoinNonEmpty(this IEnumerable<string?> source, string separator = ", ") =>
        string.Join(separator, source.Where(s => !string.IsNullOrWhiteSpace(s)));
}

#endregion
