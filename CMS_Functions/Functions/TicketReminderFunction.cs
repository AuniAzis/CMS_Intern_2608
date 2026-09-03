using CMS_Business.Repository.IRepository;
using CMS_Models;
using CMSWeb_Server.Service.IService;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs.Extensions.Http;
using System.Collections.Generic;
using System.Diagnostics;

namespace CMS_Functions.Functions
{
    public class TicketReminderFunction
    {
        private readonly ITktTicketRepository _ticketRepository;
        private readonly IExtendedEmailSender _emailSender;
        private readonly IPublicHolidayRepository _publicHolidayRepository;
        private readonly IUserRepository _userRepository;

        public TicketReminderFunction(
            ITktTicketRepository ticketRepository,
            IExtendedEmailSender emailSender,
            IPublicHolidayRepository publicHolidayRepository,
            IUserRepository userRepository)
        {
            _ticketRepository = ticketRepository ?? throw new ArgumentNullException(nameof(ticketRepository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _publicHolidayRepository = publicHolidayRepository ?? throw new ArgumentNullException(nameof(publicHolidayRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        [FunctionName("GetOpenTickets")]
        public async Task<IActionResult> GetOpenTicket(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _ticketRepository.GetAll_OpenTickets();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting open tickets.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Runs twice daily at 9:00 AM and 3:00 PM, Monday through Friday.
        /// Determines reminder level: >1 day = Lv1 , >3 days = Lv2 , >4 days = Lv3
        /// Calls ExecuteAsync, for execution
        /// Calls tktRepo.GetAll_OpenTickets()
        /// Calls publicHolidayRepo, to calculate working days
        /// Calls userRepo to retrieve email
        /// Finally, Calls SendTicketReminderEmailAsync in EmailSender.cs
        /// Logs Trigger Execution Summary
        /// </summary>
        [FunctionName("TicketReminderFunction")]
        //public async Task Run([TimerTrigger("0,30 * * * * *")] TimerInfo myTimer, ILogger log) // For test
        public async Task Run([TimerTrigger("0 0 9,15 * * 1-5")] TimerInfo myTimer, ILogger log)
        {
            log.LogInformation($"Ticket Reminder Function executed at: {DateTime.Now}");

            try
            {
                await ExecuteAsync(log);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while executing TicketReminderFunction");
                throw;
            }
        }

        // TicketReminderFunction.cs
        private async Task ExecuteAsync(ILogger log)
        {
            // Lists to store ticket reference numbers
            List<string> TicketReminderSent_Admin = new List<string>();
            List<string> TicketAlertSent_Manager = new List<string>();

            // Stopwatch to measure execution time
            Stopwatch stopwatch = Stopwatch.StartNew();

            // Retrieve all open tickets, > 1 working day
            var overdueTickets = await _ticketRepository.GetAll_OpenTickets();
            int totalOverdueTickets = overdueTickets.Count();
            int remindersSent_Count = 0;

            foreach (var ticket in overdueTickets)
            {
                try
                {
                    // Calculate the number of "open" working days
                    var currentDate = DateTime.UtcNow.AddHours(8);
                    var daysOpen = await _publicHolidayRepository.CalculateWorkingDaysOpen(ticket.CreatedDate.Value, currentDate);

                    // Determine reminder level 
                    int requiredReminderLevel = 0;

                    if (daysOpen > 4)
                    {
                        requiredReminderLevel = 3;
                    }
                    else if (daysOpen > 3)
                    {
                        requiredReminderLevel = 2;
                    }
                    else if (daysOpen > 1)
                    {
                        requiredReminderLevel = 1;
                    }

                    // Handle nullable LatestReminderLevel by treating null as 0
                    int currentReminderLevel = ticket.LatestReminderLevel ?? 0;

                    // Check if the Required Reminder Level > currentlevel
                    if (requiredReminderLevel > currentReminderLevel)
                    {
                        // Send the reminder email, check if manager was alerted
                        bool managerAlert_isSent = await _emailSender.SendTicketReminderEmailAsync(ticket, requiredReminderLevel);

                        // Update Latest reminder level in db 
                        await _ticketRepository.UpdateTicketReminderLevel(ticket.Id, requiredReminderLevel);

                        remindersSent_Count++;
                        TicketReminderSent_Admin.Add(ticket.TktRefNum);

                        if (managerAlert_isSent)
                        {
                            TicketAlertSent_Manager.Add(ticket.TktRefNum);
                        }
                    }
                    else
                    {
                        log.LogInformation($"Reminder Skipped: Ticket #{ticket.TktRefNum} already has a reminder level of {currentReminderLevel} or higher.");
                    }
                }
                catch (Exception ex)
                {
                    log.LogError(ex, $"Failed to send reminder for ticket #{ticket.TktRefNum}: {ex.Message}");
                }
            }

            // Stop stopwatch, Calc execution time
            stopwatch.Stop();
            var elapsedTime = stopwatch.Elapsed;

            // Loggings for summary of reminders sent
            log.LogInformation($"Sent reminders for {remindersSent_Count} out of {totalOverdueTickets} overdue tickets.");
            log.LogInformation($"Reminders sent to Admins: {TicketReminderSent_Admin.Count}");
            if (TicketReminderSent_Admin.Any())
            {
                log.LogInformation($"Tickets sent to Admins: {string.Join(", ", TicketReminderSent_Admin)}");
            }
            log.LogInformation($"Reminders sent to Managers: {TicketAlertSent_Manager.Count}");
            if (TicketAlertSent_Manager.Any())
            {
                log.LogInformation($"Tickets sent to Managers: {string.Join(", ", TicketAlertSent_Manager)}");
            }
            log.LogInformation($"Total execution time: {elapsedTime.TotalSeconds} seconds.");
        }
    }
}
