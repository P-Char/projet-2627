using HeroAcademy.DataAccess;
using HeroAcademy.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.BusinessLogic;


public class DisciplineService
{
    private readonly DataStore _store;

    public DisciplineService(DataStore store)
    {
        _store = store;
    }

    public List<Discipline> GetAll()
    {
        return _store.Disciplines.GetAll();
    }

    public List<Discipline> GetAll(VenueType requiredVenue)
    {
        var result = new List<Discipline>(); 
        foreach (var discipline in GetAll())
        {
            if (discipline.RequiredVenue == requiredVenue)
            {
                result.Add(discipline);
            }
        }
        return result;
    }

    public void Add(Discipline discipline)
    {
        Check(discipline);
        _store.Disciplines.Add(discipline);
    }

    public void Update(Discipline discipline)
    {
        Check(discipline);
        _store.Disciplines.Update(discipline);
    }

    public void Delete(int id)
    {
        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.DisciplineId == id)
                throw new BusinessRuleException("R9: This disciplinecan not be deleted, its still part of the training sessions.");
        }

        _store.Disciplines.Delete(id);
    }

    public decimal PlannedHours(int disciplineId)
    {
        decimal total = 0;

        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.DisciplineId == disciplineId && !training.IsCancelled)
                total += training.DurationHours;
        }
        return total;
    }

    public void Check(Discipline discipline)
    {
        discipline.Name = discipline.Name.Trim();
        var errors = new List<string>();

        if (discipline.Name == "")
            errors.Add("The name is required.");

        foreach (var other in GetAll())
        {
            if (other.Id != discipline.Id && other.Name.ToLower() == discipline.Name.ToLower())
                errors.Add("R8: This name "+ discipline.Name +" is already taken.");
        }

        if (discipline.Apprentices < 1)
            errors.Add("The minimum number of apprentices is 1");

        var stepHours = Timetable.StepMinutes / 60m;

        if (!(discipline.HoursPerWeek > 0) || discipline.HoursPerWeek % stepHours != 0)
            errors.Add("The hours per week must be greater than 0, in steps of 0.5 h (e.g. 0.5, 1, 1.5).");
        
        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }
}