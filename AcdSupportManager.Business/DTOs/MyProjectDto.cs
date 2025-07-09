namespace AcdSupportManager.Business.DTOs
{
    public class MyProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<DeployFileDto> Files { get; set; }
    }
}