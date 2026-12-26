using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces.MessageQueue;

namespace TaskTracker.Infrastructure.External
{
    public class ProjectAssignedConsumer(
       ServiceBusClient client,
       IEmailService email,
       ILogger<ProjectAssignedConsumer> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await using var processor = client.CreateProcessor(
                ServiceBusPublisher.QueueName,
                new ServiceBusProcessorOptions { AutoCompleteMessages = false });

            processor.ProcessMessageAsync += async args =>
            {
                var data = args.Message.Body.ToObjectFromJson<ProjectAssignedMessage>();

                try
                {
                    await email.SendAsync(
                        data!.Email,
                        $"Project assigned: {data.ProjectName}",
                        $"Hi {data.Username}, you have been assigned to {data.ProjectName}.",
                        args.CancellationToken);

                    // Success: remove from the queue
                    await args.CompleteMessageAsync(args.Message);
                }
                catch (Exception ex)
                {
                    // Failure: return to the queue to retry
                    logger.LogError(ex, "Failed to email for message {Id}", args.Message.MessageId);
                    await args.AbandonMessageAsync(args.Message);
                }
            };

            processor.ProcessErrorAsync += args =>
            {
                logger.LogError(args.Exception, "Service Bus error");
                return Task.CompletedTask;
            };

            await processor.StartProcessingAsync(stoppingToken);

            try { await Task.Delay(Timeout.Infinite, stoppingToken); }
            catch (OperationCanceledException) { }

            await processor.StopProcessingAsync();
        }
    }
}
