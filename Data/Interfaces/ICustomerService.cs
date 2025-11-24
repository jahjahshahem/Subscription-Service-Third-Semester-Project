using System;
using System.Collections.Generic;
using Common.DTOs;
using Data.Entities;

namespace Data.interfaces;

public interface ICustomerService {
    /// <summary>
    /// Creates a new customer on stripe and our internal database
    /// </summary>
    Customer CreateCustomer(Guid userId, string email, string currency = "DKK");
    
    /// <summary>
    /// Retrieves a customer by their user ID
    /// </summary>
    Customer? GetCustomer(Guid userId);
    
    /// <summary>
    /// Retrieves a customer by their external ID
    /// </summary>
    Customer? GetCustomer(string customerId);
    
    /// <summary>
    /// Deletes a customer by their user ID
    /// </summary>
    void DeleteCustomer(Guid userId);

    /// <summary>
    /// Deletes a customer by their external ID
    /// </summary>
    void DeleteCustomer(string customerId);
    
    /// <summary>
    /// Retrieves a customers subscription by the user ID
    /// </summary>
    Subscription? GetSubscription(Guid userId);
    
    /// <summary>
    /// Retrieves a customers subscription by the external ID
    /// </summary>
    Subscription? GetSubscription(string customerId);
}