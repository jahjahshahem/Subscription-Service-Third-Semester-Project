using System;
using System.Collections.Generic;
using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class CustomerRepository : ICustomerRepository
{
    private readonly SubscriptionContext _context;
    
    /// <summary>
    /// Initializes a new instance of the CustomerRepository class
    /// </summary>
    public CustomerRepository(SubscriptionContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Creates a new customer in the database with a generated temporary 'fake' Stripe customer ID.
    /// </summary>
    public string CreateCustomer(Guid userId, string email)
    {

        var customer = new Customer
        {
            Id = userId.ToString(), //Internal UserId
            StripeCustomerId = string.Empty, //will be set when stripe customer is created
            
            Currency = "DKK" //Can be changed later
        };
        _context.Customers.Add(customer);
        _context.SaveChanges();
        
        return customer.Id;
    }
    
    /// <summary>
    /// Retrieves a customer by the userId and below by stripeCustomerId.
    /// </summary>
    public Customer GetCustomer(Guid userId)
    {
        return _context.Customers
            .Include(c => c.Subscription)
            .Include(c => c.Invoices)
            .FirstOrDefault(c => c.Id == userId.ToString());

    }
    
    public Customer GetCustomer(string stripeCustomerId)
    {
        return _context.Customers
            .Include(c => c.Subscription)
            .Include(c => c.Invoices)
            .FirstOrDefault(c => c.StripeCustomerId == stripeCustomerId);
    }
    
    /// <summary>
    /// Deletes a customer from the database by userId and below by the stripeCustomerID
    /// </summary>
    public void DeleteCustomer(Guid userId)
    {
        var customer = GetCustomer(userId);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
            _context.SaveChanges();
        }
    }
    
    public void DeleteCustomer(string stripeCustomerId)
    {
        var customer = GetCustomer(stripeCustomerId);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
            _context.SaveChanges();
        }
    }
    /// <summary>
    /// Gets the subscription of a customer by userId and below by stripeCustomerId.
    /// </summary>
    public Subscription? GetSubscriptions(Guid userId)
    { 
        return GetCustomer(userId)?.Subscription;
    }
    public Subscription GetSubscriptions(string stripeCustomerId)
    {
        return GetCustomer(stripeCustomerId)?.Subscription;
    }

    /// <summary>
    /// Method to update the stripe ID later
    /// </summary>
    public void UpdateStripeCustomerId(string userId, string stripeCustomerId)
    {
        
    }
}