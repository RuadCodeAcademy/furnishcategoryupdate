using NewProject.Models;

namespace NewProject.ViewModels
{
    public class HomeVM
    {
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Slider> Sliders { get; set; } = new List<Slider>();

    }
}
