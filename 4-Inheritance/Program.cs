
using _4_Inheritance;
using _4_Inheritance.Observer;
using _4_Inheritance.Services;
using _4_Inheritance.Strategy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder();
builder.Services.AddSingleton<ICaseService, CaseService>();

IHost host = builder.Build();


var serviceChoice = host.Services.GetRequiredService<ICaseService>();

serviceChoice.Report("Case");

Console.Read();

SubjectLearning learning = new SubjectLearning();

Console.WriteLine("Choose strategy:");
string choice = Console.ReadLine();

learning.SetStrategy(choice);

List<string> result = learning.ElaborateLearning(["Childhood", "Maturity", "Age"]);

foreach (var item in result)
{
    Console.WriteLine(item);
}

Console.Read();

MatchScore score = new MatchScore();
Display client = new Display();

score.Subscribe(client);

score.Subscribe(new Display());
score.Subscribe(new Display());

score.SendScore("VLT–Gränges BK 2–0");

Console.Read();


string productChoice = "motorcycle";

IProduct newProduct = productChoice switch
{
    "car" => new Car(),
    "motorcycle" => new Motorcycle(),
    "boat" => new Boat()
};

IProduct product = ProductStore.CreateProduct(productChoice);
ITransport shipping = new Shipping();
shipping.SendingOrder(newProduct);

Console.WriteLine(product.GetType());

Console.Read();

IProduct bike = new Motorcycle();




Profile.ProfileBuilder newBuilder = Profile
    .CreateBuilder(new Person());
newBuilder.UseEducations();
newBuilder.UseExperience();
newBuilder.UseSummary("The documentation identifies any feature first");
Profile profile = newBuilder.Build();

Profile profile2 = Profile
    .CreateBuilder(new Person())
    .UseEducations()
    .UseExperience()
    .UseEndorsements("Greta is brilliant!")
    .UseSummary("The documentation identifies any feature first")
    .Build();





Console.WriteLine(profile2.Endorsements[0]);

Console.Read();


string extensionCheck = "To be changed";

string converted = extensionCheck
    .FullConversion()
    .SomeConversion()
    .HumbleConversion();

Console.WriteLine(extensionCheck.PadLeft(2));

Console.Read();



string textSnippet = "null";

textSnippet ??= "Empty";

Console.WriteLine(textSnippet);

Console.Read();

try
{
    LifeInsurance newInsurance = new LifeInsurance();
    newInsurance.SignUp();
}
catch
{
    Console.WriteLine("Wrong age");
}




bool valueOkay = false;
while (valueOkay == false)
{
    string userValue = Console.ReadLine() ?? "";
    try
    {
        valueOkay = true;
        int theNumber = Int16.Parse(userValue);
    }
    catch (FormatException ex)
    {
        Console.WriteLine("You have to enter a number");
        valueOkay = false;
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
        Console.WriteLine(ex.StackTrace);
        valueOkay = false;
    }
    finally
    {

    }
    
}



List<Address> addresses = new List<Address>()
{
    new Address(1, "Hornsgatan", "Flen"),
    new Address(2, "Grevegatan", "Alingsås"),
    new Address(3, "Alpvägen", "Hög"),
    new Address(3, "Alpvägen", "Hög"),
    new Address(4, "Lindblomsgatan", "Gråbo")
};

bool? tested = null;

string? city = addresses?[2]?.City;

List<Address> newAddresses = addresses
    .Where(a => a.Id > 1)
    .OrderBy(a => a.City)
    .DistinctBy(a => a.Id)
    .ToList();

foreach (var address in newAddresses)
{
    Console.WriteLine($"{address.Id}, {address.Street}, {address.City}" );
}

Console.Read();



List<Location> locations = addresses
    .Select(a => new Location(a.Id, a.Street, a.City))
    .ToList();


List<string> addressesTransformed = addresses
    .Select(a => a.Street + "12")
    .ToList();

foreach (var address in addressesTransformed)
{
    Console.WriteLine(address);
}


Console.Read();


int[] numbers = [45, 33, 93, 557, 210, 834];

double yetMoreNumbers = numbers
    .Max();

Console.WriteLine(yetMoreNumbers);

List<string> newNumbers = numbers
    .Where(item => item > 50 && item < 700)
    .Select(item => "12:" + item)
    .Order()
    .ToList();



foreach (string num in newNumbers)
{
    Console.WriteLine(num);
}

Console.Read();


LifeInsurance altInsurance = new LifeInsurance();
IInsurance insurance = new LifeInsurance();
altInsurance.ChangeData(89);
insurance.ChangeData(89);


Console.WriteLine(insurance.GetType());
Console.WriteLine(insurance is LifeInsurance);

Console.Read();

Subscription subscriptionG = new ProSubscription();

Console.WriteLine((subscriptionG as ProSubscription).SupportHours);


ProSubscription subscriptionA = new ProSubscription();
ProSubscription subscriptionB = new ProSubscription();
ProSubscription subscriptionC = new ProSubscription();
Subscription subscriptionD = new BasicSubscription();
Subscription subscriptionE = new BasicSubscription();
Subscription subscriptionF = new BasicSubscription();

subscriptionB.SupportHours = 20;

Subscription[] alt = new Subscription[6];
alt[4] = subscriptionA;
alt[2] = subscriptionB;


List<Subscription> subscriptions = new List<Subscription>();
subscriptions.Add(subscriptionA);
subscriptions.Add(subscriptionB);
subscriptions.Add(subscriptionC);
subscriptions.Add(subscriptionD);
subscriptions.Add(subscriptionE);
subscriptions.Add(subscriptionF);
subscriptions.Add(subscriptionG);



if (subscriptionC is Subscription)
{
    Console.WriteLine("Both ways");
}

foreach (Subscription item in subscriptions)
{
    if (item is ProSubscription)
    {
        Console.WriteLine("ProSubscription");
    }
    else
    {
        Console.WriteLine("Subscription");
    }
}

foreach (Subscription item in subscriptions)
{
    if (item is ProSubscription)
    {
        Console.WriteLine((item as ProSubscription).SupportHours);
    }
    else
    {
        Console.WriteLine((item as ProSubscription).SupportHours);
    }
}
