using System;
using System.Collections.Generic;

namespace Data;

public interface ICustomerRepository
{
    string CreateCustomer(Guid userId, string email);
    
    Customer GetCustomer(Guid userId);
    Customer GetCustomer(string stripeCustomerId);
    
    void DeleteCustomer(Guid userId);
    void DeleteCustomer(string stripeCustomerId);
    
    IEnumerable<Subscription> GetSubscriptions(Guid userId);
    IEnumerable<Subscription> GetSubscriptions(string stripeCustomerId);
}