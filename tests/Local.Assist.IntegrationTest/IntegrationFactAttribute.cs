namespace Local.Assist.IntegrationTest;

[AttributeUsage(AttributeTargets.Method)]
public sealed class IntegrationFactAttribute : FactAttribute
{
    public IntegrationFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("LOCAL_ASSIST_INTEGRATION") != "1")
        {
            Skip = "Real dependencies are required; see docs/testing.md.";
        }
    }
}
