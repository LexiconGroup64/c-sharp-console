namespace _4_Inheritance;

public class ProductStore
{
    public static IProduct CreateProduct(string product)
    {
        return product switch
        {
            "car" => new Car(),
            "motorcycle" => new Motorcycle(),
            "boat" => new Boat()
        };
    }
}