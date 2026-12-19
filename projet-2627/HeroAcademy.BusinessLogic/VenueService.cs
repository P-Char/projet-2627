using HeroAcademy.DataAccess;
using HeroAcademy.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace HeroAcademy.BusinessLogic;

public class VenueService
{
    private readonly DataStore _store;

    public VenueService(DataStore store)
    {
        _store = store;
    }

    public List<Venue> GetAll()
    {
        return _store.Venues.GetAll();
    }

    public List<Venue> GetAll(VenueType type)
    {
        var list = new List<Venue>();
        foreach (var venue in GetAll())
        {
            if (venue.Type == type)
                list.Add(venue);
        }
        return list;
    }

    public void Add(Venue venue)
    {
        Check(venue);
        _store.Venues.Add(venue);
    }

    public void Update(Venue venue)
    {
        Check(venue);
        _store.Venues.Update(venue);
    }

    public void Delete(int id)
    {
        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.VenueId == id)
                throw new BusinessRuleException("R9: This venue can not be deleted, its still part of the training sessions.");
        }

        _store.Venues.Delete(id);
    }

    public decimal BookedHours(int venueId)
    {
        decimal total = 0;

        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.VenueId == venueId && !training.IsCancelled)
            {
                total += training.DurationHours;
            }
        }
        return total;
    }

    public void Check(Venue venue)
    {
        venue.Name = venue.Name.Trim();
        var errors = new List<string>();

        if (venue.Name == "")
            errors.Add("");

        foreach (var other in GetAll())
        {
            if (venue.Id != other.Id && other.Name.ToLower() == venue.Name.ToLower())
                errors.Add("R8: "+ venue.Name +" is already taken.");
        }

        if (venue.Capacity < 1)
            errors.Add("The capacity of apprentices must be superiour to 1");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }
}