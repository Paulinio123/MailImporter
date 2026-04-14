namespace Glyder.RobotAPIConnector.Enums
{
    public enum JobStatus
    {
        All = -1,
        Created = 0,
        Started = 1,
        Processed = 2,
        TemplateRequested = 3,
        Failed = 4,
        Completed = 5,
        RetrievedByClient = 10,
        Archived = 99
    }
}
