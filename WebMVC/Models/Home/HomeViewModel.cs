namespace WebMVC.Models.Home;

public class HomeViewModel
{
    public CarouselViewModel BestSellerBooks { get; set; }
    public BookSimpleViewModel OurRecommendationBook { get; set; }
    public List<CarouselViewModel> CarouselSets { get; set; }
}
