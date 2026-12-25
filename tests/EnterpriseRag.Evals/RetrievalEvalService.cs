namespace EnterpriseRag.Evals;

public class RetrievalEvalService
{
    public double CalculateContextPrecision(List<string> retrievedChunkIds, List<string> expectedRelevantChunkIds)
    {
        if (!retrievedChunkIds.Any()) return 0.0;

        int relevantFound = retrievedChunkIds.Count(id => expectedRelevantChunkIds.Contains(id));
        return (double)relevantFound / retrievedChunkIds.Count;
    }
}