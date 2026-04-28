using System;
using System.Collections.Generic;

namespace EmfuleniMunicipality
{
    public class UtilitiesManager
    {
        public double CalculateUrgencyScore(ServiceRequest request)
        {
            return request.PriorityLevel * request.SeverityLevel;
        }

        public int CalculateAdjustedResolution(ServiceRequest request)
        {
            return request.EstimatedResolutionHours + request.PriorityLevel;
        }

        public double CalculateHouseholdImpact(ServiceRequest request)
        {
            return request.AssignedResident.MonthlyUtilityUsage * request.SeverityLevel;
        }

        public void GenerateReport(ServiceRequest request)
        {
            Console.WriteLine();
            Console.WriteLine("==== Service Report ====");
            Console.WriteLine($"Resident: {request.AssignedResident.Name}");
            Console.WriteLine($"Service Type: {request.RequestType}");
            Console.WriteLine($"Urgency Score: {CalculateUrgencyScore(request)}");
            Console.WriteLine($"Adjusted Resolution: {CalculateAdjustedResolution(request)} hours");
            Console.WriteLine($"Household Impact Score: {CalculateHouseholdImpact(request):F2}");
        }

        public void GenerateFinalSummary(List<ServiceRequest> processedRequests)
        {
            Console.WriteLine();
            Console.WriteLine("==== FINAL MUNICIPAL SUMMARY ====");

            ServiceRequest highest = null;
            double highestScore = -1;

            foreach (var req in processedRequests)
            {
                double score = CalculateUrgencyScore(req);
                if (score > highestScore)
                {
                    highestScore = score;
                    highest = req;
                }
            }

            if (highest != null)
            {
                Console.WriteLine("==== Highest priority issue:");
                Console.WriteLine($"Resident: {highest.AssignedResident.Name}");
                Console.WriteLine($"Service Type: {highest.RequestType}");
                Console.WriteLine($"Urgency Score: {highestScore}");
                Console.WriteLine($"Adjusted Resolution: {CalculateAdjustedResolution(highest)} hours");
                Console.WriteLine($"Household Impact Score: {CalculateHouseholdImpact(highest):F2}");
            }

            Console.WriteLine();
            Console.WriteLine("Thank you for using the Emfuleni Municipality Service Desk.");
        }
    }
}