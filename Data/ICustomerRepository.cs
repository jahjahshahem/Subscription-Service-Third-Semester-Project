using System;
using System.Collections.Generic;
using Data.Entities;

namespace Data;

public interface ICustomerRepository
{
    string CreateCustomer(Guid userId, string email);
    
    Customer GetCustomer(Guid userId);
    Customer GetCustomer(string stripeCustomerId);
    
    void DeleteCustomer(Guid userId);
    void DeleteCustomer(string stripeCustomerId);
    
    Subscription GetSubscriptions(Guid userId);
    Subscription GetSubscriptions(string stripeCustomerId);
    
}