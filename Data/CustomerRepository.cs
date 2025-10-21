using System;
using System.Collections.Generic;

namespace Data;

public class CustomerRepository : ICustomerRepository
{
    public string CreateCustomer(Guid userId, string email)
    {
        throw new NotImplementedException();
    }
    
    public Customer GetCustomer(Guid userId);
    { 
        throw new NotImplementedException();
    }
    
    public Customer GetCustomer(string stripeCustomerId);
    {
        throw new NotImplementedException();
    }
    
    public void DeleteCustomer(Guid userId);
    {
        throw new NotImplementedException();
    }
    
    public void DeleteCustomer(string stripeCustomerId);
    {
        throw new NotImplementedException();
    }
    
    public IEnumerable<Subscription> GetSubscriptions(Guid userId);
    {
        throw new NotImplementedException();
    }
    public IEnumerable<Subscription> GetSubscriptions(string stripeCustomerId);
    {
        throw new NotImplementedException();
    }
}