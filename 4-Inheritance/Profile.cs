namespace _4_Inheritance;

public class Profile
{
    public int Id { get; set; }
    public Person Person { get; set; }
    public string Summary { get; set; }
    public List<string> Experiences { get; set; }
    public List<string> Educations { get; set; }
    public List<string> Skills { get; set; }
    public List<string> Endorsements { get; set; }
    
    private Profile(Person person, string summary, List<string> experiences, List<string> educations, List<string> skills, List<string> endorsements)
    {
        Person = person;
        Summary = summary;
        Experiences = experiences;
        Educations = educations;
        Skills = skills;
        Endorsements = endorsements;
    }

    private Profile()
    {
        
    }

    public static ProfileBuilder CreateBuilder(Person person)
    {
        return new ProfileBuilder(person);
    }
    
    public class ProfileBuilder
    {
        public ProfileBuilder(Person person)
        {
            this.person = person;
        }
        
        private string summary;
        private List<string> experiences;
        private List<string> educations;
        private List<string> skills;
        private List<string> endorsements;
        private Person person;
        
        public ProfileBuilder UseSummary(string summary)
        {
            this.summary = summary;
            return this;
        }
        
        public ProfileBuilder UseEducations()
        {
            educations = new List<string>();
            return this;
        }
        
        public ProfileBuilder UseExperience()
        {
            experiences = new List<string>();
            return this;
        }
        
        public ProfileBuilder UseSkills()
        {
            skills = new List<string>();
            return this;
        }
        
        public ProfileBuilder UseEndorsements(string endorsement)
        {
            endorsements = new List<string>();
            endorsements.Add(endorsement);
            return this;
        }
        
        public Profile Build()
        {
            return new Profile(person, summary, experiences,educations, skills, endorsements );
        }
    }

}