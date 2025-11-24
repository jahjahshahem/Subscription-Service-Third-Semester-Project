using System;
using System.Collections.Generic;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class CustomerRepository : ICustomerRepository 
{
    private readonly SubscriptionContext _context;
    
    /// <summary>
    /// Initializes a new instance of the CustomerRepository class
    /// </summary>
    public CustomerRepository(SubscriptionContext context) {
        _context = context;
    }
    
    /// <inheritdoc />
    public void CreateCustomer(Customer customer) {
        _context.Customers.Add(customer);
        _context.SaveChanges();
    }
    
    /// <inheritdoc />
    public Customer? GetCustomer(Guid userId) {
        return _context.Customers
            .Include(c => c.Subscription)
            .Include(c => c.Invoices)
            .FirstOrDefault(c => c.Id == userId.ToString());
    }
    
    public Customer? GetCustomer(string customerId) {
       return _context.Customers
           .Include(c => c.Subscription)
           .Include(c => c.Invoices)
           .FirstOrDefault(c => c.Id == customerId);
    }
    
    /// <inheritdoc />
    public void DeleteCustomer(Customer customer) {
            _context.Customers.Remove(customer);
            _context.SaveChanges();
    }
    
    /// <inheritdoc />
    public Subscription? GetSubscriptions(Guid userId) { 
        return GetCustomer(userId)?.Subscription;
    }
    public Subscription? GetSubscriptions(string customerId) {
        return GetCustomer(customerId)?.Subscription;
    }
}