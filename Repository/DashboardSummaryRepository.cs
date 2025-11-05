
using System.Formats.Asn1;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.DTOs;

namespace PlantInfo.Repositories
{
    public class DashboardSummaryRepository : IDashboardSummaryRepository
    {
        private readonly MyDbContext _ctx;

        public DashboardSummaryRepository(MyDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<PlantSummaryDto>> GetActivePlantsAsync()
        {
            return await _ctx.PinfoPlants.Where(p => p.IsActive)
                .Select(p => new PlantSummaryDto
                {
                    CommonName = p.CommonName,
                    ScientificName = p.ScientificName,
                    CreatedAt = p.CreatedAt
                }).ToListAsync();
        }

        public async Task<List<AuditLogSummaryDto>> GetAllAuditLogsAsync()
        {
            return await _ctx.AuditLogs
                .Include(a => a.ChangedByNavigation)
                .Select(a => new AuditLogSummaryDto
                {
                    Action = a.Action,
                    UserName = a.ChangedByNavigation != null ? a.ChangedByNavigation.UserName : "",
                    CreatedAt = a.ChangedAt
                })
                .ToListAsync();
        }

        public async Task<List<CommentSummaryDto>> GetAllCommentsAsync()
        {
            return await _ctx.PinfoComments
              .Include(c => c.Plant)
              .Include(c => c.Enduser)
              .Select(c => new CommentSummaryDto
              {
                  PlantName = c.Plant != null ? c.Plant.CommonName : "",
                  UserName = c.Enduser != null ? c.Enduser.UserName : "",
                  Content = c.Content,
                  CreatedAt = c.CreatedAt
              })
              .ToListAsync();
        }

        public async Task<List<FavoriteSummaryDto>> GetAllFavoritesAsync()
        {
            return await _ctx.PinfoFavorites.Include(f => f.Plant)
                .Include(f => f.Enduser)
                .Select(f => new FavoriteSummaryDto
                {
                    PlantName = f.Plant != null ? f.Plant.CommonName : "",
                    UserName = f.Enduser != null ? f.Enduser.UserName : "",
                    CreatedAt = f.CreatedAt
                }).ToListAsync();
        }

        public async Task<List<PlantImageSummaryDto>> GetAllPlantImagesAsync()
        {
            return await _ctx.PinfoPlantImages
                .Include(img => img.Plant)
                .Select(img => new PlantImageSummaryDto
                {
                    PlantName = img.Plant != null ? img.Plant.CommonName : "",
                    ImageUrl = img.FilePath,
                    UploadedAt = img.UploadedAt
                })
                .ToListAsync();
        }

        public async Task<List<PlantSummaryDto>> GetAllPlantsAsync()
        {
            return await _ctx.PinfoPlants.Select(p => new PlantSummaryDto
            {
                CommonName = p.CommonName,
                ScientificName = p.ScientificName,
                CreatedAt = p.CreatedAt
            }).ToListAsync();
        }

        public async Task<List<ReportConfigSummaryDto>> GetAllReportConfigsAsync()
        {
            return await _ctx.PinfoReportConfigs
                .Select(rc => new ReportConfigSummaryDto
                {
                    Name = rc.Name,
                    CreatedAt = rc.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<List<SearchHistorySummaryDto>> GetAllSearchHistoryAsync()
        {
            return await _ctx.PinfoSearchHistories
                .Include(s => s.Enduser)
                .Select(s => new SearchHistorySummaryDto
                {
                    UserName = s.Enduser != null ? s.Enduser.UserName : "",
                    Keyword = s.Keyword,
                    SearchedAt = s.SearchedAt
                })
                .ToListAsync();
        }

        public async Task<List<CareInstructionSummaryDto>> GetCareInstructionsAsync()
        {
            return await _ctx.PinfoCareInstructions.Select(c => new CareInstructionSummaryDto
            {
                Content = c.Content,
                CreatedAt = c.CreatedAt
            }).ToListAsync();
        }

        public async Task<List<CategorySummaryDto>> GetCategoriesAsync()
        {
            return await _ctx.PinfoCategories.Select(c => new CategorySummaryDto
            {
                Name = c.Name,
                Description = c.Description
            }).ToListAsync();
        }

        public async Task<List<DiseaseSummaryDto>> GetDiseasesAsync()
        {
            return await _ctx.PinfoDiseases.Select(d => new DiseaseSummaryDto
            {
                Name = d.Name,
                Description = d.Description
            }).ToListAsync();
        }

        public async Task<List<GrowthTypeSummaryDto>> GetGrowthTypesAsync()
        {
            return await _ctx.PinfoGrowthTypes.Select(g => new GrowthTypeSummaryDto
            {
                Name = g.Name,
                Description = g.Description
            }).ToListAsync();
        }

        public async Task<List<TagSummaryDto>> GetTagsAsync()
        {
            return await _ctx.PinfoTags.Select(t => new TagSummaryDto
            {
                Name = t.Name,
                CreateAt = t.CreatedAt
            }).ToListAsync();
        }

        public async Task<List<UserSummaryDTO>> GetUsersAsync()
        {
            return await _ctx.PinfoUsers.Select(u => new UserSummaryDTO
            {
                UserName = u.UserName,
                Email = u.Email,
                CreateAt = u.CreatedAt
            }).ToListAsync();
        }
    }
}