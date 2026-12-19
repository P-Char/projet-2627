using HeroAcademy.DataAccess;
using HeroAcademy.Models;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace HeroAcademy.BusinessLogic;

public class TrainingService
{
    private readonly DataStore _store;

    public TrainingService(DataStore store)
    {
        _store = store;
    }

    public List<Training> GetAll()
    {
        return _store.Trainings.GetAll();
    }


    public List<TrainingView> GetAll(bool includeCancelled)
    {
        var disciplines = _store.Disciplines.GetAll();
        var mentors = _store.Mentors.GetAll();
        var venues = _store.Venues.GetAll();
        var views = new List<TrainingView>();

        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.IsCancelled && !includeCancelled)
                continue;

            var view = new TrainingView { Training = training };
            foreach (var discipline in disciplines)
            {
                if (discipline.Id == training.DisciplineId)
                {
                    view.DisciplineName = discipline.Name;
                    view.HeroClass = discipline.HeroClass;
                }
            }

            foreach (var mentor in mentors)
            {
                if (mentor.Id == training.MentorId)
                    view.MentorName = mentor.Name;
            }

            foreach (var venue in venues)
            {
                if (venue.Id == training.VenueId)
                    view.VenueName = venue.Name;
            }

            var position = 0;

            while (position < views.Count && ComesBefore(views[position].Training, training))
                position++;
            views.Insert(position, view);
        }
        return views;
    }

    private static bool ComesBefore(Training a, Training b)
    {
        if (a.WeekDay != b.WeekDay)
            return a.WeekDay < b.WeekDay;
        return a.StartTime <= b.StartTime;
    }
    
    public void Schedule(Training elem)
    {
        Check(elem);
        elem.Status = TrainingStatus.Planned;
        elem.CancellationReason = "";

        _store.Trainings.Add(elem);
    }

    public void Update(Training elem)
    {
        var exist = Find(elem.Id);
        if (exist.IsCancelled)
            throw new BusinessRuleException("R10: A cancelled training session cannot be modified. Reactivate it first.");

        elem.Status = exist.Status;
        elem.CancellationReason = exist.CancellationReason;
        Check(elem);
        _store.Trainings.Update(elem);
    }

    public void Cancel(int id, string reason)
    {
        var elem = Find(id);
        reason = (reason ?? "").Trim();

        if (elem.IsCancelled)
            throw new BusinessRuleException("R10: This training session is already cancelled.");
        if (reason == "")
            throw new BusinessRuleException("R10: A reason is required to cancel a training session.");

        elem.Status = TrainingStatus.Cancelled;
        elem.CancellationReason = reason;
        _store.Trainings.Update(elem);

    }

    public void Reactivate(int id)
    {
        var elem = Find(id);
        if (!elem.IsCancelled)
            throw new BusinessRuleException("R10: Only a cancelled training session can be reactived.");

        elem.Status = TrainingStatus.Planned;
        elem.CancellationReason = "";
        Check(elem);
        _store.Trainings.Update(elem);
    }

    public void Delete(int id)
    {
        var elem = Find(id);
        if (!elem.IsCancelled)
            throw new BusinessRuleException("R10: Only a cancelled training session can be deleted. Cancel it first.");

        _store.Trainings.Delete(elem.Id);
    }
    
    private Training Find(int id)
    {
        var elem = _store.Trainings.GetById(id);
        if (elem == null)
            throw new BusinessRuleException("This training session no longer exists");
        return elem;
    }

    private void Check(Training elem)
    {
        var errors = new List<string>();

        var mentor = _store.Mentors.GetById(elem.MentorId);
        var venue = _store.Venues.GetById(elem.VenueId);
        var discipline = _store.Disciplines.GetById(elem.DisciplineId);


        if (mentor == null)
            errors.Add("The mentor does not exist.");
        if (venue == null)
            errors.Add("The venue does not exist.");
        if (discipline == null)
            errors.Add("The discipline does not exist.");
        
        if (errors.Count > 0)
            throw new BusinessRuleException(errors);

        //R1
        if (elem.StartTime > elem.EndTime)
            errors.Add("R1: The start of the training session must be before the end.");
        
        if (elem.StartTime < Timetable.Opening && elem.EndTime > Timetable.Closing)
            errors.Add("R1: The training session must be between the "+ Timetable.Opening + " and "+ Timetable.Closing +".");
        
        if (elem.StartTime.Minute % Timetable.StepMinutes != 0 || elem.EndTime.Minute % Timetable.StepMinutes != 0)
            errors.Add("R1: The hours must be on a half hour (e.g. 8:00, 8:30, 9:00).");

        //R4
        if (venue.Capacity < discipline.Apprentices)
            errors.Add("R4: " + venue.Name + " (" + venue.Capacity + "seats) is too small for " + discipline.Apprentices + " apprentices.");

        //R5
        if (venue.Type != discipline.RequiredVenue)
            errors.Add("R5: The type of venue must be the same as its required " + DisplayNames.Of(discipline.RequiredVenue) + ".");


        decimal timeMentor = 0;
        decimal timeDiscipline = 0;
        foreach (var other in GetAll())
        {
            //R2
            if (elem.VenueId == other.VenueId && elem.WeekDay == other.WeekDay && Timetable.Overlap(elem.StartTime, elem.EndTime, other.StartTime, other.EndTime))
                errors.Add("R2: Two training can not be at the same place, same day and same hour.");

            //R3
            if (elem.MentorId == other.MentorId && elem.WeekDay == other.WeekDay && Timetable.Overlap(elem.StartTime, elem.EndTime, other.StartTime, other.EndTime))
                errors.Add("R3: A mentor can not teach two training session at the same time");

            //R6
            if (other.DurationHours == elem.MentorId)
                timeMentor += other.DurationHours;

            //R7
            if (other.DisciplineId == elem.DisciplineId)
                timeDiscipline += other.DurationHours;
        }

        //R6
        timeMentor += elem.DurationHours;
        if (timeMentor > mentor.MaxEndurance)
            errors.Add("R6: " + mentor.Name + " would be exhausted: " + timeMentor + " h of training for an endurance of " + mentor.MaxEndurance + " h");

        //R7
        timeDiscipline += elem.DurationHours;
        if (timeDiscipline > discipline.HoursPerWeek)
            errors.Add("R7: " + discipline.Name + " would have " + timeDiscipline + " h per week instead of " + discipline.HoursPerWeek + " h.");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }
}