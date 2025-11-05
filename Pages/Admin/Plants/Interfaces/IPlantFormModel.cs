using Microsoft.AspNetCore.Mvc.Rendering;
using PlantInfo.Models;
namespace PlantInfo.Pages.Admin.Plants
{
    public interface IPlantFormModel
    {
        PinfoPlant Plant { get; }
        List<string> SelectedCategoryIds { get; }
        List<string> SelectedTagIds { get; }
        List<string> SelectedDiseaseIds { get; }

        SelectList GrowthTypeOptions { get; }
        MultiSelectList CategoryOptions { get; }
        MultiSelectList TagOptions { get; }
        MultiSelectList DiseaseOptions { get; }

        List<IFormFile> UploadImages { get; }
        List<string> ImageUrls { get; }
        List<PinfoCareInstruction> CareInstructions { get; }
    }

}
