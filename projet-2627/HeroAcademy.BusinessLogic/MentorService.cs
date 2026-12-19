using HeroAcademy.DataAccess;
using HeroAcademy.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security;
using System.Text;

namespace HeroAcademy.BusinessLogic;

public class MentorService
{
    private readonly DataStore _store;

    public MentorService(DataStore store)
    {
        _store = store;
    }

    public List<Mentor> GetAll()
    {
        return _store.Mentors.GetAll();
    }


    public List<Mentor> GetAll(string search = "") // return soit les name/nickname compatible ou rien
    {
        search = (search ?? "").Trim().ToLower();
        var result = new List<Mentor>();

        foreach (var mentor in _store.Mentors.GetAll())
        {
            var name = mentor.Name.ToLower();
            var nickname = mentor.NickName.ToLower();

            if (name.Contains(search) || nickname.Contains(search))
            {
                result.Add(mentor);
            }
        }
        return result;
    }
    public void Add(Mentor mentor)
    {
        Check(mentor);
        _store.Mentors.Add(mentor);
    }

    public void Update(Mentor mentor)
    {
        Check(mentor);
        _store.Mentors.Update(mentor);
    }

    public void Delete(int id)
    {
        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.MentorId == id)
                throw new BusinessRuleException("R9: This mentor cannot be deleted, he still part of the training sessions.");
        }

        _store.Mentors.Delete(id);
    }

    public decimal PlannedHours(int mentorId)
    {
        decimal total = 0;

        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.MentorId == mentorId && !training.IsCancelled)
                total += training.DurationHours;
        }
        return total;
    }

    private void Check(Mentor mentor)
    {
        mentor.NickName = mentor.NickName.Trim();
        var errors = new List<string>();

        if (mentor.Name == "")
            errors.Add("A name is mandatory.");

        if (mentor.NickName == "")
            mentor.NickName = "The Brave";
        
        foreach (var other in GetAll())
        {
            if (other.Id != mentor.Id && other.Name.ToLower() == mentor.Name.ToLower())
                errors.Add("R8: This "+ mentor.Name +" is already taken.");
        }
        
        if (mentor.Level < 1 || mentor.Level > 99)
            errors.Add("The level must be between 1 and 99.");
        
        if (mentor.MaxEndurance < 1 || mentor.MaxEndurance > 30)
            errors.Add("The Endurance must be between 1 and 30.");
        
        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }
}