using System;
using System.Collections.Generic;
using System.Globalization;
using Common.DTOs;
using Data.Entities;
using Data.interfaces;
using Data.Interfaces;
using Stripe;

namespace Data.Services;

public class CustomerService : ICustomerService {
    
    private readonly ICustomerRepository _customerRepository;
    private readonly global::Stripe.CustomerService _stripeCustomerService;

    public CustomerService(ICustomerRepository customerRepository, global::Stripe.CustomerService stripeCustomerService) {
        _customerRepository = customerRepository;
        _stripeCustomerService = stripeCustomerService;
    }

    /// <inheritdoc />
    public Entities.Customer CreateCustomer(Guid userId, string email, string currency = "DKK") {
        //Create customer in Stripe
        var stripeCustomerOptions = new CustomerCreateOptions {
            Email = email,
            Metadata = new Dictionary<string, string>
            {
                { "userId", userId.ToString() }
            },
        };

        var stripeCustomer = _stripeCustomerService.Create(stripeCustomerOptions);

        //Create customer in database
        var customer = new Entities.Customer {
            Id = stripeCustomer.Id,
            UserId = userId,
            Currency = currency
        };
        _customerRepository.CreateCustomer(customer);
        return customer;
    }
    
    /// <inheritdoc />
    public Entities.Customer? GetCustomer(Guid userId) {
        return _customerRepository.GetCustomer(userId);
    }
    
    /// <inheritdoc />
    public Entities.Customer? GetCustomer(string customerId){
        return _customerRepository.GetCustomer(customerId);
    }

    /// <inheritdoc />
    public void DeleteCustomer(Guid userId) {
        var customer = _customerRepository.GetCustomer(userId);
        if (customer == null)
            throw new KeyNotFoundException("Customer not found");
        
        _customerRepository.DeleteCustomer(customer);
    }

    /// <inheritdoc />
    public void DeleteCustomer(string customerId) {
        var customer = _customerRepository.GetCustomer(customerId);
        if(customer == null)
            throw new KeyNotFoundException("Customer not found");
        
        _customerRepository.DeleteCustomer(customer);
    }

    /// <inheritdoc />
    public Entities.Subscription? GetSubscription(Guid userId) {
        return _customerRepository.GetSubscriptions(userId);
    }

    /// <inheritdoc />
    public Entities.Subscription? GetSubscription(string customerId) {
        return _customerRepository.GetSubscriptions(customerId);
    }
}