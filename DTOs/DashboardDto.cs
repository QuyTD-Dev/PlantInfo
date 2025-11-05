using System;
using System.Collections.Generic;

namespace PlantInfo.DTOs;
public class DashboardDto
{
    public List<string> TopFavoritePlantLabels { get; set; } = new();
    public List<int> TopFavoritePlantValues { get; set; } = new();

    public List<string> TopCommentedPlantLabels { get; set; } = new();
    public List<int> TopCommentedPlantValues { get; set; } = new();

    public List<string> TopSearchKeywords { get; set; } = new();
    public List<int> TopSearchCounts { get; set; } = new();

    public List<string> CreatedDates { get; set; } = new();
    public List<int> CreatedCounts { get; set; } = new();

    public List<string> AvgRatingPlantLabels { get; set; } = new();
    public List<double> AvgRatingValues { get; set; } = new();

    // Thông số tổng quan
    public int TotalPlants { get; set; }
    public int TotalActivePlants { get; set; }
    public int TotalGrowthTypes { get; set; }
    public int TotalCategories { get; set; }
    public int TotalTags { get; set; }
    public int TotalDiseases { get; set; }
    public int TotalCareInstructions { get; set; }
    public int TotalUsers { get; set; }
    public int TotalFavorites { get; set; }
    public int TotalComments { get; set; }
    public int TotalPlantImages { get; set; }
    public int TotalReportConfigs { get; set; }
    public int TotalAuditLogs { get; set; }
    public int TotalSearchHistory { get; set; }
}