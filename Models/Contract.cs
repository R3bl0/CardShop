using MAS_32_Laskowski_Micha³_s27642;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

public class Contract
{
    [Key]
    public int Id { get; set; }
    public DateTime ContractSigningDate { get; set; }
    public DateTime? ContractEndDate { get; set; }
    public float HourlyRate { get; set; }
    public string AccountNumber { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public Contract() { }
    private Contract(DateTime signingDate, float hourlyRate, string accountNumber)
    {
        this.ContractEndDate = signingDate;
        this.HourlyRate = hourlyRate;
        this.AccountNumber = accountNumber;
    }
    public static Contract NewContract(User employee, DateTime signingDate, float hourlyRate, string accountNumber) 
    {
        if (employee.GetContracts().Any(c => !c.ContractEndDate.HasValue))
        {
            throw new InvalidOperationException("Istnieje juz aktywna umowa");
        }
        Contract contract = new Contract(signingDate, hourlyRate, accountNumber);
        contract.User = employee;
        employee.AddContract(contract);
        return contract;
    }
    public static void EndContract(User employee)
    {
        var activeContract = employee.GetContracts()
            .FirstOrDefault(c => c.ContractEndDate == null);

        if (activeContract != null)
        {
            activeContract.ContractEndDate = DateTime.Now;
        }
    }

    public void DeleteEmployee(AppDbContext dbContext)
    {
        User = null;
        DeleteContract(dbContext);
    }

    public void DeleteContract(AppDbContext dbContext)
    {
        dbContext.Contracts.Remove(this);
    }
}