using System;
using System.Collections.Generic;
using Data.Entities;

namespace Data.Interfaces;

public interface ICustomerRepository
{
    /// <summary>
    /// Creates a new customer in the database
    /// </summary>
    void CreateCustomer(Customer customer);
    
    /// <summary>
    /// Retrieves a customer by the userId and below by stripeCustomerId.
    /// </summary>
    Customer? GetCustomer(Guid userId);
    Customer? GetCustomer(string customerId);
    
    /// <summary>
    /// Deletes a customer from the database
    /// </summary>
    void DeleteCustomer(Customer customer);
    
    /// <summary>
    /// Gets the subscription of a customer by userId and below by stripeCustomerId.
    /// </summary>
    Subscription? GetSubscriptions(Guid userId);
    Subscription? GetSubscriptions(string customerId);
    
}