namespace Stayholm.Dtos.CategoryDtos
{
    public class CreateCategoryDto
    {
        public string CategoryName { get; set; }

        public string CategoryDescription { get; set; }

        public string CategoryIcon { get; set; }

        public bool IsActive { get; set; }
    }
}
