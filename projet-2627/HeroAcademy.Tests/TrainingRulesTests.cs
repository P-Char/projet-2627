using HeroAcademy.Models;

namespace HeroAcademy.Tests;

/// <summary>R1 à R7 et R10 : les règles des entraînements.</summary>
public class TrainingRulesTests : AcademyTestBase
{
    // Données partagées par tous les tests de cette classe (recréées avant CHAQUE test)
    private readonly Mentor _aldric;
    private readonly Mentor _morgane;
    private readonly Discipline _runes;     // demande une Bibliothèque, 10 apprentis, 20 h par semaine
    private readonly Venue _library;        // Bibliothèque, 30 places
    private readonly Venue _tower;          // Bibliothèque, 30 places

    /// <summary>Crée deux mentors, une discipline et deux lieux compatibles avant chaque test.</summary>
    public TrainingRulesTests()
    {
        _aldric = AddMentor("Aldric");
        _morgane = AddMentor("Morgane");
        _runes = AddDiscipline("Ancient runes");
        _library = AddVenue("Arcane Library");
        _tower = AddVenue("Star Tower");
    }

    // ---------- R2 : le lieu ----------

    /// <summary>Deux entraînements qui se suivent dans le même lieu sont acceptés.</summary>
    [Fact]
    public void TwoSessionsThatFollowEachOther_SameVenue_AreAccepted()
    {
        Plan(_runes, _aldric, _library, 10, 0, 12, 0);
        Plan(_runes, _morgane, _library, 12, 0, 14, 0);   // commence pile quand le premier finit

        Assert.Equal(2, Academy.Trainings.GetAll(true).Count);
    }

    /// <summary>R2 : un entraînement entièrement compris dans un autre, même lieu, est refusé.</summary>
    [Fact]
    public void SessionInsideAnother_SameVenue_IsRejectedR2()
    {
        Plan(_runes, _aldric, _library, 10, 0, 14, 0);

        AssertRule("R2", () => Plan(_runes, _morgane, _library, 11, 0, 12, 0));
    }

    /// <summary>Un entraînement plus tôt le même jour, avec un trou entre les deux, est accepté.</summary>
    [Fact]
    public void SessionBeforeAnotherWithAGap_SameVenue_IsAccepted()
    {
        Plan(_runes, _aldric, _library, 10, 0, 11, 0);
        Plan(_runes, _morgane, _library, 8, 0, 9, 0);   // plus tôt le même jour, avec une heure libre entre les deux

        Assert.Equal(2, Academy.Trainings.GetAll(true).Count);
    }

    // ---------- R3 : le mentor ----------

    /// <summary>R3 : le même mentor dans deux lieux sur des créneaux qui se chevauchent est refusé.</summary>
    [Fact]
    public void SameMentor_TwoVenues_OverlappingSlots_IsRejectedR3()
    {
        Plan(_runes, _aldric, _library, 10, 0, 12, 0);

        AssertRule("R3", () => Plan(_runes, _aldric, _tower, 11, 0, 13, 0));
    }

    // ---------- R4 et R5 : le lieu convient à la discipline ----------

    /// <summary>R4 : un lieu trop petit pour les apprentis est refusé.</summary>
    [Fact]
    public void VenueTooSmall_IsRejectedR4()
    {
        var closet = AddVenue("Broom Closet", VenueType.Library, 5);   // 5 places pour 10 apprentis

        AssertRule("R4", () => Plan(_runes, _aldric, closet, 10, 0, 12, 0));
    }

    /// <summary>R5 : un lieu du mauvais type est refusé.</summary>
    [Fact]
    public void WrongVenueType_IsRejectedR5()
    {
        var arena = AddVenue("Arena of the Brave", VenueType.Arena, 30);   // les runes demandent une Bibliothèque

        AssertRule("R5", () => Plan(_runes, _aldric, arena, 10, 0, 12, 0));
    }

    // ---------- R1 : le créneau ----------

    /// <summary>R1 : quatre créneaux invalides, un par ligne [InlineData] (le test est lancé 4 fois).</summary>
    [Theory]
    [InlineData(7, 0, 9, 0)]      // commence avant 08:00
    [InlineData(17, 0, 18, 30)]   // finit après 18:00
    [InlineData(12, 0, 10, 0)]    // finit avant de commencer
    [InlineData(10, 15, 11, 0)]   // 10:15 n'est pas sur une demi-heure
    public void InvalidSlot_IsRejectedR1(int startHour, int startMinute, int endHour, int endMinute)
    {
        AssertRule("R1", () => Plan(_runes, _aldric, _library, startHour, startMinute, endHour, endMinute));
    }

    // ---------- R6 : l'endurance du mentor ----------

    /// <summary>R6 : atteindre l'endurance pile est permis.</summary>
    [Fact]
    public void EnduranceReachedExactly_IsAccepted()
    {
        var tired = AddMentor("Brunhilde", 4);
        Plan(_runes, tired, _library, 8, 0, 10, 0);
        Plan(_runes, tired, _library, 10, 0, 12, 0);   // 2 h + 2 h = 4 h pour une endurance de 4 h

        Assert.Equal(4, Academy.Mentors.PlannedHours(tired.Id));
    }

    /// <summary>R6 : dépasser l'endurance est refusé.</summary>
    [Fact]
    public void EnduranceExceeded_IsRejectedR6()
    {
        var tired = AddMentor("Brunhilde", 4);
        Plan(_runes, tired, _library, 8, 0, 10, 0);

        AssertRule("R6", () => Plan(_runes, tired, _library, 10, 0, 12, 30));   // 2 h + 2,5 h = 4,5 h
    }

    // ---------- R7 : les heures de la discipline ----------

    /// <summary>R7 : dépasser les heures par semaine de la discipline est refusé.</summary>
    [Fact]
    public void DisciplineHoursExceeded_IsRejectedR7()
    {
        var blessings = AddDiscipline("Blessings", 10, VenueType.Library, 2);   // seulement 2 h par semaine
        Plan(blessings, _aldric, _library, 8, 0, 10, 0);

        AssertRule("R7", () => Plan(blessings, _aldric, _library, 10, 0, 11, 0));
    }

    // ---------- Entraînements annulés et comparaison avec soi-même ----------

    /// <summary>Un entraînement annulé ne bloque pas le créneau.</summary>
    [Fact]
    public void OverlapWithCancelledSession_IsAccepted()
    {
        var first = Plan(_runes, _aldric, _library, 10, 0, 12, 0);
        Academy.Trainings.Cancel(first.Id, "Dragon attack");

        Plan(_runes, _aldric, _library, 10, 0, 12, 0);   // même lieu, même mentor, même créneau

        Assert.Equal(2, Academy.Trainings.GetAll(true).Count);
    }

    /// <summary>Modifier un entraînement sans changer son créneau est accepté : il ne se compare pas à lui-même.</summary>
    [Fact]
    public void UpdateWithoutChangingTheSlot_IsAccepted()
    {
        var training = Plan(_runes, _aldric, _library, 10, 0, 12, 0);

        Academy.Trainings.Update(training);   // ne doit pas entrer en conflit avec lui-même (R2, R3, R6, R7)

        Assert.Single(Academy.Trainings.GetAll(true));
    }

    // ---------- R10 : le cycle de vie ----------

    /// <summary>R10 + R2 : réactiver un entraînement dont le lieu a été repris entre-temps est refusé.</summary>
    [Fact]
    public void ReactivateWhenTheSlotWasTaken_IsRejectedR2()
    {
        var first = Plan(_runes, _aldric, _library, 10, 0, 12, 0);
        Academy.Trainings.Cancel(first.Id, "Flu");
        Plan(_runes, _morgane, _library, 10, 0, 12, 0);   // quelqu'un d'autre prend le lieu

        AssertRule("R2", () => Academy.Trainings.Reactivate(first.Id));
    }

    /// <summary>R10 : annuler sans motif (que des espaces) est refusé.</summary>
    [Fact]
    public void CancelWithoutReason_IsRejectedR10()
    {
        var training = Plan(_runes, _aldric, _library, 10, 0, 12, 0);

        AssertRule("R10", () => Academy.Trainings.Cancel(training.Id, "   "));
    }

    /// <summary>R10 : supprimer un entraînement encore planifié est refusé.</summary>
    [Fact]
    public void DeletePlannedSession_IsRejectedR10()
    {
        var training = Plan(_runes, _aldric, _library, 10, 0, 12, 0);

        AssertRule("R10", () => Academy.Trainings.Delete(training.Id));
    }
}
