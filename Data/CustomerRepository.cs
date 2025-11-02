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
    public CustomerRepository(SubscriptionContext context) {
        _context = context;
    }
    
    /// <inheritdoc />
    public void CreateCustomer(Customer customer) {
        _context.Customers.Add(customer);
        _context.SaveChanges();
    }
    
    /// <inheritdoc />
    public Customer? GetCustomer(Guid UserId) {
        return _context.Customers
            .Include(c => c.Subscription)
            .Include(c => c.Invoices)
            .FirstOrDefault(c => c.Id == UserId.ToString());
    }
    
    public Customer? GetCustomer(string Id) {
        var customer = _context.Customers.Find(Id);

        if (customer != null) {
            _context.Entry(customer).Collection(c => c.Invoices).Load(); //Loads relevant data for customer to see
            _context.Entry(customer).Reference(c => c.Subscription).Load();
        }
        return customer;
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
    public Subscription? GetSubscriptions(string Id) {
        return GetCustomer(Id)?.Subscription;
    }
}