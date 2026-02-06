using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

//Canva.com  coolors.com
// Simple Order record
delegate ProcessingResult  OrderProcessingStep(Order order);

internal static class Program
{
    internal static void Main()
    {
        var pipeline = new ProcessingPipeline();
        pipeline.RegisterStep(ValidateOrder);
        pipeline.RegisterStep(ApplyDiscountIfEligible);
        pipeline.RegisterStep(SendConfirmation);
        pipeline.RegisterStep(LogOrderDetails);
        var order = new Order(Id: Guid.NewGuid().ToString(),amount: -2,isPaid: true);
        pipeline.Execute(order);
    }


    private static ProcessingResult ValidateOrder(Order order)
    {
        // Simulate validation logic
        if (order.Amount <= 0)
        {
            return ProcessingResult.Failure("Invalid order amount.");
        }
        if (!order.IsPaid)
        {
            return  ProcessingResult.Failure("Order is not paid.");
        }
        return ProcessingResult.Success("Order validated successfully.");
    }


    static ProcessingResult ApplyDiscountIfEligible(Order order)
    {
        // Simulate discount logic
        if (order.Amount > 100)
        {
            order.DiscountApplied = 10; // Apply a flat discount
            return new ProcessingResult(true, "Discount applied.");
        }
        return new ProcessingResult(true, "No discount applied.");
    }
    static ProcessingResult SendConfirmation(Order order)
    {
        // Simulate sending confirmation
        Console.WriteLine($"Confirmation sent for order {order.Id}.");
        return new ProcessingResult(true, "Confirmation sent.");
    }
    static ProcessingResult LogOrderDetails(Order order)
    {
        // Simulate logging logic
        Console.WriteLine($"Order {order.Id} logged with amount {order.Amount}.");
        return new ProcessingResult(true, "Order details logged.");
    }
}

internal sealed class Order
{
    public string Id { get; }
    public decimal Amount { get; set; }
    public bool IsPaid { get;  }
    public decimal DiscountApplied { get; set; }
    public Order(string Id,decimal amount,bool isPaid)
    {
        Id=Id;Amount=amount;IsPaid=isPaid;
        this.Id = Id;
    }
}



internal sealed class ProcessingPipeline
{
    private readonly List<OrderProcessingStep> _processingSteps = new List<OrderProcessingStep>();
    public void RegisterStep(OrderProcessingStep step)
    {
        _processingSteps.Add(step);
    }
    public void Execute(Order order)
    {
        Console.WriteLine($"Starting processing for order {order.Id}.");
            foreach (var step in _processingSteps)
        {
            var result = step(order);
            if (!result.IsSuccess)
            {
                Console.WriteLine($"Processing failed at step: {result.Message}");
               // Stop processing if any step fails
            }
        }
        Console.WriteLine( "Order processed successfully.");
    }
}


internal sealed class ProcessingResult
{
    public bool IsSuccess { get; }
    public string Message { get; }
    public ProcessingResult(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }
    public static ProcessingResult Success(string message ) => new ProcessingResult(true, message);
    public static ProcessingResult Failure(string message) => new ProcessingResult(false, message);
}


